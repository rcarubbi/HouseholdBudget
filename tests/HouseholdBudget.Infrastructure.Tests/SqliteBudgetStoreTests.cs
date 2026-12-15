using HouseholdBudget.Application;
using HouseholdBudget.Domain;
using HouseholdBudget.Infrastructure;

namespace HouseholdBudget.Infrastructure.Tests;

[TestClass]
public class SqliteBudgetStoreTests
{
    [TestMethod]
    public void SaveEntry_WhenSeriesExists_ThenReplacesWithoutDuplicate()
    {
        string path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.db");
        try
        {
            var store = new SqliteBudgetStore(path);
            var id = Guid.NewGuid();
            store.SaveEntry(new SavedEntry(id, new FinancialEntry("Rent", "Home", 10m, false,
                new DateOnly(2026, 1, 1), Frequency.Recurring)));
            store.SaveEntry(new SavedEntry(id, new FinancialEntry("New rent", "Home", 20m, false,
                new DateOnly(2026, 1, 1), Frequency.Recurring)));
            new SqliteBudgetStore(path).LoadEntries().Single().Entry.Amount.ShouldBe(20m);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void SaveBudget_WhenMonthsDiffer_ThenPersistsSeparately()
    {
        string path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.db");
        try
        {
            var store = new SqliteBudgetStore(path);
            store.SaveBudget(2026, 1, 1250.75m);
            store.SaveBudget(2026, 2, 950m);
            var reloaded = new SqliteBudgetStore(path);
            reloaded.LoadBudget(2026, 1).ShouldBe(1250.75m);
            reloaded.LoadBudget(2026, 2).ShouldBe(950m);
            reloaded.LoadBudget(2026, 3).ShouldBe(0m);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void DeleteEntry_WhenSeriesExists_ThenPersistsDeletion()
    {
        string path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.db");
        try
        {
            var store = new SqliteBudgetStore(path);
            var id = Guid.NewGuid();
            store.SaveEntry(new SavedEntry(id, new FinancialEntry("Rent", "Home", 10m, false,
                new DateOnly(2026, 1, 1), Frequency.Recurring)));
            store.DeleteEntry(id);
            new SqliteBudgetStore(path).LoadEntries().ShouldBeEmpty();
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void SaveEntry_WhenInstallmentSeriesIsSaved_ThenReloadsAllFields()
    {
        string path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.db");
        try
        {
            var id = Guid.NewGuid();
            var store = new SqliteBudgetStore(path);
            store.SaveEntry(new SavedEntry(id, new FinancialEntry("Computer", "Shopping",
                199.99m, false, new DateOnly(2026, 12, 31), Frequency.Installment, 3)));

            var reloaded = new SqliteBudgetStore(path).LoadEntries().Single();

            reloaded.Id.ShouldBe(id);
            reloaded.Entry.Amount.ShouldBe(199.99m);
            reloaded.Entry.Description.ShouldBe("Computer");
            reloaded.Entry.Category.ShouldBe("Shopping");
            reloaded.Entry.Frequency.ShouldBe(Frequency.Installment);
            reloaded.Entry.Installments.ShouldBe(3);
            reloaded.Entry.Start.ShouldBe(new DateOnly(2026, 12, 31));
            reloaded.Entry.IsIncome.ShouldBeFalse();
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
