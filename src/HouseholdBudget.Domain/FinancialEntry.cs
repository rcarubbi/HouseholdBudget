namespace HouseholdBudget.Domain;

public sealed class FinancialEntry
{
    public string Description { get; }
    public string Category { get; }
    public decimal Amount { get; }
    public bool IsIncome { get; }
    public DateOnly Start { get; }
    public Frequency Frequency { get; }
    public int Installments { get; }
    private readonly Entry schedule;

    public FinancialEntry(string description, string category, decimal amount, bool isIncome,
        DateOnly start, Frequency frequency, int installments = 1)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        Description = description.Trim();
        Category = category.Trim();
        Amount = new Money(amount).Amount;
        IsIncome = isIncome;
        Start = start;
        Frequency = frequency;
        Installments = installments;
        schedule = new Entry(start, frequency, installments);
    }

    public bool OccursIn(int year, int month) => schedule.OccursIn(year, month);
}
