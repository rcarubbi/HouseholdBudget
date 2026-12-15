using HouseholdBudget.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace HouseholdBudget.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<CreateEntryCommand>();
        services.AddTransient<UpdateEntryCommand>();
        services.AddTransient<DeleteEntryCommand>();
        services.AddTransient<SetBudgetCommand>();
        services.AddTransient<GetMonthQuery>();
        return services;
    }
}
