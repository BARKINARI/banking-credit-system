using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Persistence.Contexts;

public class BaseDbContextDesignTimeFactory : IDesignTimeDbContextFactory<BaseDbContext>
{
    public BaseDbContext CreateDbContext(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:BaseDb"] =
                        "Host=localhost;Port=5435;Database=BankingCreditSystemDb;Username=postgres;Password=postgres"
                }
            )
            .Build();

        DbContextOptionsBuilder<BaseDbContext> optionsBuilder = new();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("BaseDb"));

        return new BaseDbContext(optionsBuilder.Options, configuration);
    }
}
