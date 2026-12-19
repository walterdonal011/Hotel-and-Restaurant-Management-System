using HRMS.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.ClientSchema;

public sealed class ClientSetup(ClientSchemaDb db, IPasswordHasher<ClientStaffUsers> passwords)
{
    public async Task Prepare()
    {
        await db.Database.MigrateAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (!await db.Set<ClientProperties>().AnyAsync())
        {
            db.Set<ClientProperties>().Add(new ClientProperties
            {
                PropertyId = Guid.NewGuid().ToString(),
                Code = "CASA-AMIHAN",
                Name = "Casa Amihan Hotel & Restaurant",
                Timezone = "Asia/Manila",
                CurrencyCode = "PHP",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        }
        if (!await db.Set<ClientRoles>().AnyAsync(x => x.Code == "SUPER_ADMIN"))
        {
            var role = new ClientRoles
            {
                RoleId = Guid.NewGuid().ToString(),
                Code = "SUPER_ADMIN",
                Name = "Super Administrator",
                Scope = "CORE"
            };
            db.Set<ClientRoles>().Add(role);
            foreach (var code in AccessCatalog.Permissions)
            {
                var permission = await db.Set<ClientPermissions>().SingleOrDefaultAsync(x => x.Code == code);
                if (permission is null)
                {
                    permission = new ClientPermissions
                    {
                        PermissionId = Guid.NewGuid().ToString(),
                        Code = code,
                        Description = code
                    };
                    db.Set<ClientPermissions>().Add(permission);
                }
                db.Set<ClientRolePermissions>().Add(new ClientRolePermissions
                {
                    RoleId = role.RoleId,
                    PermissionId = permission.PermissionId
                });
            }
        }
        foreach (var template in AccessCatalog.Roles.Where(x => x.Key != AccessCatalog.Admin))
        {
            var code = System.Text.RegularExpressions.Regex.Replace(template.Key.ToUpperInvariant(), "[^A-Z0-9]+", "_").Trim('_');
            if (await db.Set<ClientRoles>().AnyAsync(x => x.Code == code)) continue;
            var role = new ClientRoles { RoleId = Guid.NewGuid().ToString(), Code = code,
                Name = template.Key, Scope = "PROPERTY" };
            db.Set<ClientRoles>().Add(role);
            foreach (var permissionCode in template.Value)
            {
                var permission = await db.Set<ClientPermissions>().SingleOrDefaultAsync(x => x.Code == permissionCode)
                    ?? db.Set<ClientPermissions>().Local.Single(x => x.Code == permissionCode);
                db.Set<ClientRolePermissions>().Add(new ClientRolePermissions
                {
                    RoleId = role.RoleId, PermissionId = permission.PermissionId
                });
            }
        }
        if (!await db.Set<ClientBookingChannels>().AnyAsync(x => x.Code == "DIRECT"))
            db.Set<ClientBookingChannels>().Add(new ClientBookingChannels
            {
                ChannelId = Guid.NewGuid().ToString(), Code = "DIRECT", Name = "Direct booking",
                ChannelType = "DIRECT", CommissionPct = 0
            });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task<ClientStaffUsers> CreateAdministrator(string username, string email, string fullName, string password)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var property = await db.Set<ClientProperties>()
            .FromSqlRaw("SELECT * FROM properties ORDER BY created_at LIMIT 1 FOR UPDATE")
            .SingleAsync();
        if (await db.Set<ClientStaffUsers>().AnyAsync())
            throw new InvalidOperationException("Initial administrator setup is already complete.");
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(fullName) || password.Length < 12)
            throw new ArgumentException("Enter a username, email, name, and a password of at least 12 characters.");
        var user = new ClientStaffUsers
        {
            StaffId = Guid.NewGuid().ToString(),
            PropertyId = property.PropertyId,
            Username = username.Trim(),
            Email = email.Trim(),
            FullName = fullName.Trim(),
            Status = "ACTIVE",
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwords.HashPassword(user, password);
        db.Set<ClientStaffUsers>().Add(user);
        var role = await db.Set<ClientRoles>().SingleAsync(x => x.Code == "SUPER_ADMIN");
        db.Set<ClientStaffRoles>().Add(new ClientStaffRoles
        {
            StaffId = user.StaffId,
            RoleId = role.RoleId,
            AssignedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return user;
    }
}
