using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VirtoCommerce.TestU.Data.Repositories;

namespace VirtoCommerce.TestU.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestUDbContext>
{
    public TestUDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestUDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestUDbContext(builder.Options);
    }
}
