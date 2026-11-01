using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MoneySaver.Identity.Data;

namespace MoneySaver.Identity.Postgres
{
    // Used by `dotnet ef` only; the running app configures the context through MoneySaver.System.
    public class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
    {
        public IdentityDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? "Host=localhost;Port=9432;Database=moneysaver_identity;Username=moneysaver;Password=postgres";

            var options = new DbContextOptionsBuilder<IdentityDbContext>()
                .UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsAssembly(typeof(IdentityDbContextFactory).Assembly.GetName().Name))
                .Options;

            return new IdentityDbContext(options);
        }
    }
}
