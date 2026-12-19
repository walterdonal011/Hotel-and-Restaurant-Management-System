using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Claims;
using HRMS.Infrastructure.ClientSchema;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web;

public sealed class ClientAdminForm
{
    [Required, StringLength(80, MinimumLength = 3)]
    public string Username { get; set; } = "";
    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = "";
    [Required, StringLength(150)]
    public string FullName { get; set; } = "";
    [Required, MinLength(12)]
    public string Password { get; set; } = "";
    [Required, Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = "";
}

[Route("client")]
public class ClientPortalController(ClientSchemaDb db, ClientSetup setup,
    IPasswordHasher<ClientStaffUsers> passwords) : Controller
{
    private bool IsLocalRequest()
    {
        var address = HttpContext.Connection.RemoteIpAddress;
        if (address?.IsIPv4MappedToIPv6 == true)
            address = address.MapToIPv4();
        return address is not null && IPAddress.IsLoopback(address);
    }

    private async Task SignIn(ClientStaffUsers user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.StaffId),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("property_id", user.PropertyId)
        };
        await HttpContext.SignInAsync("ClientCookie",
            new ClaimsPrincipal(new ClaimsIdentity(claims, "ClientCookie")));
    }

    [HttpGet("setup")]
    public async Task<IActionResult> Setup()
    {
        if (!IsLocalRequest()) return StatusCode(403);
        await setup.Prepare();
        if (await db.Set<ClientStaffUsers>().AnyAsync()) return Redirect("/client/login");
        return View(new ClientAdminForm());
    }

    [HttpPost("setup")]
    public async Task<IActionResult> Setup(ClientAdminForm form)
    {
        if (!IsLocalRequest()) return StatusCode(403);
        if (await db.Set<ClientStaffUsers>().AnyAsync()) return Redirect("/client/login");
        if (!ModelState.IsValid) return View(form);
        try
        {
            var user = await setup.CreateAdministrator(form.Username, form.Email, form.FullName, form.Password);
            await SignIn(user);
            return Redirect("/client");
        }
        catch (Exception error) when (error is ArgumentException or DbUpdateException or InvalidOperationException)
        {
            ModelState.AddModelError("", error.Message);
            return View(form);
        }
    }

    [HttpGet("login")]
    public async Task<IActionResult> Login()
    {
        if (!await db.Set<ClientStaffUsers>().AnyAsync()) return Redirect("/client/setup");
        return View();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = await db.Set<ClientStaffUsers>()
            .SingleOrDefaultAsync(x => x.Username == username || x.Email == username);
        if (user is null || user.Status != "ACTIVE" ||
            passwords.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Sign-in failed. Check your account details.");
            return View();
        }
        user.LastLoginAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await SignIn(user);
        return Redirect("/client");
    }

    [Authorize(AuthenticationSchemes = "ClientCookie"), HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("ClientCookie");
        return Redirect("/client/login");
    }

    [HttpGet("denied")]
    public IActionResult Denied()
    {
        Response.StatusCode = 403;
        return View();
    }

    [HttpGet("error")]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }

    [Authorize(AuthenticationSchemes = "ClientCookie"), HttpGet("")]
    public async Task<IActionResult> Dashboard()
    {
        var propertyId = User.FindFirstValue("property_id");
        if (string.IsNullOrEmpty(propertyId)) return Forbid("ClientCookie");
        var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!await db.Set<ClientStaffUsers>().AnyAsync(x => x.StaffId == staffId && x.PropertyId == propertyId && x.Status == "ACTIVE"))
            return Forbid("ClientCookie");
        ViewBag.Property = await db.Set<ClientProperties>().SingleAsync(x => x.PropertyId == propertyId);
        ViewBag.Rooms = await db.Set<ClientRooms>().CountAsync(x => x.PropertyId == propertyId);
        ViewBag.Reservations = await db.Set<ClientReservations>().CountAsync(x => x.PropertyId == propertyId);
        ViewBag.Orders = await db.Set<ClientPosOrders>().CountAsync(x => x.PropertyId == propertyId);
        ViewBag.Staff = await db.Set<ClientStaffUsers>().CountAsync(x => x.PropertyId == propertyId);
        ViewBag.Grants = (await (from sr in db.Set<ClientStaffRoles>()
            join rp in db.Set<ClientRolePermissions>() on sr.RoleId equals rp.RoleId
            join p in db.Set<ClientPermissions>() on rp.PermissionId equals p.PermissionId
            where sr.StaffId == staffId select p.Code).ToListAsync()).ToHashSet();
        return View();
    }
}
