using HouseholdBudget.Domain;

namespace HouseholdBudget.Domain.Tests;

[TestClass]
public class MonthlySummaryTests
{
    [TestMethod]
    public void Calculate_WhenBudgetIsNegative_ThenThrows()
    {
        Should.Throw<ArgumentOutOfRangeException>(() =>
            MonthlySummary.Calculate([], 2026, 1, -1m));
    }

    [TestMethod]
    public void Calculate_WhenEntriesHaveDifferentSchedules_ThenTotalsApplicableIncomeAndExpenses()
    {
        var entries = new[]
        {
            new FinancialEntry("Salary", "Income", 5000m, true, new DateOnly(2026, 1, 1), Frequency.Recurring),
            new FinancialEntry("Rent", "Home", 1200m, false, new DateOnly(2026, 1, 1), Frequency.Recurring),
            new FinancialEntry("Computer", "Shopping", 200m, false, new DateOnly(2026, 1, 1), Frequency.Installment, 2),
            new FinancialEntry("Trip", "Travel", 500m, false, new DateOnly(2026, 3, 1), Frequency.OneOff)
        };

        var summary = MonthlySummary.Calculate(entries, 2026, 2, 2000m);

        summary.Income.ShouldBe(5000m);
        summary.Expenses.ShouldBe(1400m);
        summary.Balance.ShouldBe(3600m);
        summary.BudgetRemaining.ShouldBe(600m);
    }
}
