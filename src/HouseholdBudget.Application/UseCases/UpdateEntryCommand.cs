using ErrorOr;
using HouseholdBudget.Domain;

namespace HouseholdBudget.Application.UseCases;

public sealed record UpdateEntryInput(Guid Id, string Description, string Category, decimal Amount,
    bool IsIncome, DateOnly Start, EntryFrequency Frequency, int Installments) : IInput;
public sealed record UpdateEntryOutput;

public sealed class UpdateEntryCommand(IBudgetStore store) : IUseCase<UpdateEntryInput, ErrorOr<UpdateEntryOutput>>
{
    public Task<ErrorOr<UpdateEntryOutput>> Handle(UpdateEntryInput input, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        FinancialEntry entry;
        try
        {
            entry = new FinancialEntry(input.Description, input.Category, input.Amount, input.IsIncome,
                input.Start, input.Frequency.MapToDomain(), input.Installments);
        }
        catch (ArgumentException error)
        {
            return Task.FromResult<ErrorOr<UpdateEntryOutput>>(Error.Validation("Entry.Invalid", error.Message));
        }
        store.SaveEntry(new SavedEntry(input.Id, entry));
        return Task.FromResult<ErrorOr<UpdateEntryOutput>>(new UpdateEntryOutput());
    }
}
