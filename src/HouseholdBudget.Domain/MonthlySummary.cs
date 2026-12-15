namespace HouseholdBudget.Domain;

public sealed record MonthlySummary(decimal Income, decimal Expenses, decimal Balance, decimal BudgetRemaining)
{
    public static MonthlySummary Calculate(IEnumerable<FinancialEntry> entries, int year, int month, decimal budget)
    {
        if (budget < 0 || decimal.Round(budget, 2) != budget)
            throw new ArgumentOutOfRangeException(nameof(budget));
        _ = new DateOnly(year, month, 1);
        var applicable = entries.Where(entry => entry.OccursIn(year, month)).ToArray();
        decimal income = applicable.Where(entry => entry.IsIncome).Sum(entry => entry.Amount);
        decimal expenses = applicable.Where(entry => !entry.IsIncome).Sum(entry => entry.Amount);
        return new(income, expenses, income - expenses, budget - expenses);
    }
}
