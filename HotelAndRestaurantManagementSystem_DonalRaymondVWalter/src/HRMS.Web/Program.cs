using HRMS.Infrastructure.ClientSchema;
using HRMS.Web;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var keyDirectory = Path.Combine(builder.Environment.ContentRootPath, ".local", "keys");
Directory.CreateDirectory(keyDirectory);
var dataProtection = builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keyDirectory));
if (OperatingSystem.IsWindows()) dataProtection.ProtectKeysWithDpapi();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);

// The web app has one MariaDB connection and one ERD-backed DbContext.
var connection = builder.Configuration.GetConnectionString("Hotel")
    ?? throw new InvalidOperationException("Set ConnectionStrings__Hotel to the db_hrms MariaDB connection.");
var settings = new MySqlConnector.MySqlConnectionStringBuilder(connection);
if (settings.Database != "db_hrms" && !settings.Database.StartsWith("hrms_test_", StringComparison.Ordinal))
    throw new InvalidOperationException("The HRMS database must be db_hrms (or an isolated hrms_test_ database for tests).");
settings.GuidFormat = MySqlConnector.MySqlGuidFormat.None;
builder.Services.AddDbContext<ClientSchemaDb>(options => options
    .UseMySql(settings.ConnectionString, new MariaDbServerVersion(new Version(10, 4, 32)))
    .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));
builder.Services.AddScoped<ClientSetup>();
builder.Services.AddScoped<IPasswordHasher<ClientStaffUsers>, PasswordHasher<ClientStaffUsers>>();

builder.Services.AddAuthentication("ClientCookie").AddCookie("ClientCookie", options =>
{
    options.LoginPath = "/client/login";
    options.AccessDeniedPath = "/client/denied";
    options.Cookie.Name = "HRMS.Client";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});
builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

var app = builder.Build();
if (args.Contains("--prepare"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<ClientSetup>().Prepare();
    return;
}

app.UseExceptionHandler("/client/error");
if (!app.Environment.IsDevelopment()) app.UseHsts();
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["Referrer-Policy"] = "same-origin";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; connect-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
    ctx.Response.Headers.CacheControl = "no-store";
    await next();
});
if (!(app.Environment.IsDevelopment() && Environment.GetEnvironmentVariable("HRMS_LOCAL_HTTP") == "1"))
    app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/client"));
app.Run();

public partial class Program { }
