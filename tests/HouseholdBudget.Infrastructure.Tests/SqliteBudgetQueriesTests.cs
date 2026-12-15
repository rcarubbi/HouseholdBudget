using HouseholdBudget.Application;
using HouseholdBudget.Domain;
using HouseholdBudget.Infrastructure;

namespace HouseholdBudget.Infrastructure.Tests;

[TestClass]
public sealed class SqliteBudgetQueriesTests
{
    [TestMethod]
    public void Read_WhenStoreHasData_ThenReturnsPersistedEntriesAndBudget()
    {
        string path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.db");
        try
        {
            var store = new SqliteBudgetStore(path);
            var id = Guid.NewGuid();
            store.SaveEntry(new SavedEntry(id, new FinancialEntry("Rent", "Home", 400m, false,
                new DateOnly(2026, 1, 1), Frequency.Recurring)));
            store.SaveBudget(2026, 2, 1000m);
            var queries = new SqliteBudgetQueries(path);

            var entries = queries.ReadEntries();
            var budget = queries.ReadBudget(2026, 2);

            entries.Count.ShouldBe(1);
            entries[0].Id.ShouldBe(id);
            budget.ShouldBe(1000m);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }
}
