using HouseholdBudget.Application.UseCases;
using HouseholdBudget.Desktop;
using HouseholdBudget.Domain;
using NetArchTest.Rules;

namespace HouseholdBudget.Architecture.Tests;

[TestClass]
public sealed class LayerDependencyTests
{
    [TestMethod]
    public void Domain_WhenDependenciesAreExamined_ThenDoesNotDependOnOuterLayers()
    {
        var result = Types.InAssembly(typeof(FinancialEntry).Assembly).ShouldNot()
            .HaveDependencyOnAny("HouseholdBudget.Application", "HouseholdBudget.Infrastructure", "HouseholdBudget.Desktop")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [TestMethod]
    public void Application_WhenDependenciesAreExamined_ThenDoesNotDependOnInfrastructureOrDesktop()
    {
        var result = Types.InAssembly(typeof(CreateEntryCommand).Assembly).ShouldNot()
            .HaveDependencyOnAny("HouseholdBudget.Infrastructure", "HouseholdBudget.Desktop")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [TestMethod]
    public void MainWindow_WhenDependenciesAreExamined_ThenDoesNotDependOnDomainOrInfrastructure()
    {
        var result = Types.InAssembly(typeof(MainWindow).Assembly).That().HaveName(nameof(MainWindow)).ShouldNot()
            .HaveDependencyOnAny("HouseholdBudget.Domain", "HouseholdBudget.Infrastructure")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [TestMethod]
    public void UseCases_WhenHandlersAreExamined_ThenNamesAndContractsAreConsistent()
    {
        var handlers = typeof(CreateEntryCommand).Assembly.GetTypes()
            .Where(type => type.IsClass && type.IsPublic && type.Namespace == typeof(CreateEntryCommand).Namespace
                && (type.Name.EndsWith("Command", StringComparison.Ordinal)
                    || type.Name.EndsWith("Query", StringComparison.Ordinal)))
            .ToArray();

        handlers.ShouldNotBeEmpty();
        foreach (var handler in handlers)
            handler.GetInterfaces().Any(type => type.IsGenericType
                && type.GetGenericTypeDefinition() == typeof(IUseCase<,>)).ShouldBeTrue(handler.Name);
    }
}
