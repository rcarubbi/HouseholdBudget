using HouseholdBudget.Domain;

namespace HouseholdBudget.Domain.Tests;

[TestClass]
public class FinancialEntryTests
{
    [TestMethod]
    [DataRow("", "Food")]
    [DataRow("Groceries", " ")]
    public void Constructor_WhenDescriptionOrCategoryIsBlank_ThenThrows(string description, string category)
    {
        Should.Throw<ArgumentException>(() => new FinancialEntry(
            description, category, 10m, false, new DateOnly(2026, 1, 1), Frequency.OneOff));
    }
}
