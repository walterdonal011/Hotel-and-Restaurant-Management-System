using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace HRMS.Infrastructure.ClientSchema;

[DbContext(typeof(ClientSchemaDb))]
public sealed class ClientSchemaDbModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => ClientSchemaDb.Configure(modelBuilder);
}
