using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestB.Data.Repositories;

namespace AndrewEhloOrg.TestB.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestBDbContext>
{
    public TestBDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestBDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestBDbContext(builder.Options);
    }
}
