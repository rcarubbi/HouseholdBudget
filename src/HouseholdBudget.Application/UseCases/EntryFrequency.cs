namespace HouseholdBudget.Application.UseCases;

public enum EntryFrequency { OneOff, Recurring, Installment }

internal static class EntryFrequencyMapping
{
    public static Domain.Frequency MapToDomain(this EntryFrequency value) => value switch
    {
        EntryFrequency.OneOff => Domain.Frequency.OneOff,
        EntryFrequency.Recurring => Domain.Frequency.Recurring,
        EntryFrequency.Installment => Domain.Frequency.Installment,
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static EntryFrequency MapToOutput(this Domain.Frequency value) => value switch
    {
        Domain.Frequency.OneOff => EntryFrequency.OneOff,
        Domain.Frequency.Recurring => EntryFrequency.Recurring,
        Domain.Frequency.Installment => EntryFrequency.Installment,
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };
}
