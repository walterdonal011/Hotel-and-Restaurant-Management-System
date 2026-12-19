using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HRMS.Infrastructure.ClientSchema;

[DbContext(typeof(ClientSchemaDb))]
[Migration("20261219000000_ClientERD")]
public sealed class ClientSchemaMigration : Migration
{
    private static string Script()
    {
        using var stream = typeof(ClientSchemaMigration).Assembly.GetManifestResourceStream(
            "HRMS.Infrastructure.ClientSchema.client-schema.sql")
            ?? throw new InvalidOperationException("The client schema resource is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var command in Script().Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!string.IsNullOrWhiteSpace(command))
                migrationBuilder.Sql(command.Trim() + ";");
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("SET FOREIGN_KEY_CHECKS=0;");
        var names = Regex.Matches(Script(), @"CREATE TABLE `([a-z_]+)`")
            .Select(match => match.Groups[1].Value)
            .Reverse();
        foreach (var name in names)
            migrationBuilder.Sql($"DROP TABLE IF EXISTS `{name}`;");
        migrationBuilder.Sql("SET FOREIGN_KEY_CHECKS=1;");
    }
}
