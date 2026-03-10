using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestB.Data.Repositories;

namespace AndrewEhloOrg.TestB.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestBDbContext>
{
    public TestBDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestBDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestBDbContext(builder.Options);
    }
}
