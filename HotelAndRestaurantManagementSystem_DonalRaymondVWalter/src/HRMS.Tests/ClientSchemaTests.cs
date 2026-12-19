using HRMS.Infrastructure.ClientSchema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Xunit;

namespace HRMS.Tests;

public class ClientSchemaTests
{
    [Fact]
    public async Task ClientErdMigratesToMariaDb()
    {
        var server = Environment.GetEnvironmentVariable("HRMS_TEST_SERVER")
            ?? throw new InvalidOperationException("Set HRMS_TEST_SERVER to a local test server connection.");
        var connection = new MySqlConnectionStringBuilder(server)
        {
            Database = "hrms_test_erd_" + Guid.NewGuid().ToString("N"),
            GuidFormat = MySqlGuidFormat.None
        };
        Assert.Contains(connection.Server, new[] { "localhost", "127.0.0.1" });
        var options = new DbContextOptionsBuilder<ClientSchemaDb>()
            .UseMySql(connection.ConnectionString, new MariaDbServerVersion(new Version(10, 4, 32)))
            .Options;
        await using var db = new ClientSchemaDb(options);
        try
        {
            var passwordHasher = new PasswordHasher<ClientStaffUsers>();
            var setup = new ClientSetup(db, passwordHasher);
            await setup.Prepare();
            var admin = await setup.CreateAdministrator("admin", "admin@example.test", "Test Admin", "TestPassword2026!Aa");
            Assert.Equal("CASA-AMIHAN", (await db.Set<ClientProperties>().SingleAsync()).Code);
            Assert.Equal(PasswordVerificationResult.Success,
                passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, "TestPassword2026!Aa"));
            Assert.True(await db.Set<ClientStaffRoles>().AnyAsync(x => x.StaffId == admin.StaffId));
            Assert.Equal(23, await db.Set<ClientRoles>().CountAsync());
            Assert.True(await db.Set<ClientRolePermissions>().CountAsync() > 50);
            Assert.True(await db.Set<ClientBookingChannels>().AnyAsync(x => x.Code == "DIRECT"));
            await using var mysql = new MySqlConnection(connection.ConnectionString);
            await mysql.OpenAsync();
            await using var command = mysql.CreateCommand();
            command.CommandText = """
                SELECT
                  (SELECT COUNT(*) FROM information_schema.tables WHERE table_schema=DATABASE() AND table_type='BASE TABLE'),
                  (SELECT COUNT(*) FROM information_schema.referential_constraints WHERE constraint_schema=DATABASE())
                """;
            await using var reader = await command.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal(59L, reader.GetInt64(0)); // 58 client tables plus EF migration history
            Assert.Equal(116L, reader.GetInt64(1));
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
