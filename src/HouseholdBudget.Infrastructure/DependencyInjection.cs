using HouseholdBudget.Application;
using HouseholdBudget.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace HouseholdBudget.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string databasePath)
    {
        services.AddSingleton(_ => new SqliteBudgetStore(databasePath));
        services.AddSingleton<IBudgetStore>(provider => provider.GetRequiredService<SqliteBudgetStore>());
        services.AddSingleton<IBudgetQueries>(provider =>
        {
            _ = provider.GetRequiredService<SqliteBudgetStore>();
            return new SqliteBudgetQueries(databasePath);
        });
        return services;
    }
}
