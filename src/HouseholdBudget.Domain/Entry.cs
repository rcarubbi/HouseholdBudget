namespace HouseholdBudget.Domain;

public enum Frequency { OneOff, Recurring, Installment }

public sealed class Entry
{
    private readonly DateOnly start;
    private readonly Frequency frequency;
    private readonly int installments;

    public Entry(DateOnly start, Frequency frequency, int installments = 1)
    {
        if (frequency == Frequency.Installment && installments < 1)
            throw new ArgumentOutOfRangeException(nameof(installments));

        this.start = start;
        this.frequency = frequency;
        this.installments = installments;
    }

    public bool OccursIn(int year, int month)
    {
        _ = new DateOnly(year, month, 1);
        int offset = (year - start.Year) * 12 + month - start.Month;
        return frequency switch
        {
            Frequency.Recurring => offset >= 0,
            Frequency.Installment => offset >= 0 && offset < installments,
            _ => offset == 0
        };
    }
}
