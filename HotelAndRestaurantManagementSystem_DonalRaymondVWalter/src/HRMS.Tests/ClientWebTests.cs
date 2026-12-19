using System.Net;
using HRMS.Infrastructure.ClientSchema;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using Xunit;

namespace HRMS.Tests;

public class ClientWebTests
{
    [Fact]
    public async Task WebAppUsesOnlyTheErdDatabaseAndRoutes()
    {
        var server = Environment.GetEnvironmentVariable("HRMS_TEST_SERVER")
            ?? throw new InvalidOperationException("Set HRMS_TEST_SERVER to a local MariaDB test server.");
        var connection = new MySqlConnectionStringBuilder(server)
        {
            Database = "hrms_test_web_" + Guid.NewGuid().ToString("N")
        };
        Assert.Contains(connection.Server, new[] { "localhost", "127.0.0.1" });
        var previous = Environment.GetEnvironmentVariable("ConnectionStrings__Hotel");
        Environment.SetEnvironmentVariable("ConnectionStrings__Hotel", connection.ConnectionString);
        try
        {
            await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(web => web.UseEnvironment("Development"));
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ClientSchemaDb>();
            Assert.Equal(connection.Database, db.Database.GetDbConnection().Database);
            await scope.ServiceProvider.GetRequiredService<ClientSetup>().Prepare();
            try
            {
                using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
                {
                    BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false
                });
                var root = await client.GetAsync("/");
                Assert.Equal(HttpStatusCode.Redirect, root.StatusCode);
                Assert.Equal("/client", root.Headers.Location?.OriginalString);
                Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/work/overview")).StatusCode);
                var login = await client.GetAsync("/client/login");
                Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
                Assert.Equal("/client/setup", login.Headers.Location?.OriginalString);
            }
            finally
            {
                await db.Database.EnsureDeletedAsync();
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__Hotel", previous);
        }
    }
}
