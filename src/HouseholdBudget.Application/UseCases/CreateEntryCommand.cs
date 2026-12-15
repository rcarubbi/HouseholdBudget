using ErrorOr;
using HouseholdBudget.Domain;

namespace HouseholdBudget.Application.UseCases;

public sealed record CreateEntryInput(string Description, string Category, decimal Amount,
    bool IsIncome, DateOnly Start, EntryFrequency Frequency, int Installments) : IInput;

public sealed record CreateEntryOutput(Guid Id);

public sealed class CreateEntryCommand(IBudgetStore store) : IUseCase<CreateEntryInput, ErrorOr<CreateEntryOutput>>
{
    public Task<ErrorOr<CreateEntryOutput>> Handle(CreateEntryInput input, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        FinancialEntry entry;
        try
        {
            entry = new FinancialEntry(input.Description, input.Category, input.Amount,
                input.IsIncome, input.Start, input.Frequency.MapToDomain(), input.Installments);
        }
        catch (ArgumentException error)
        {
            return Task.FromResult<ErrorOr<CreateEntryOutput>>(Error.Validation(
                code: "Entry.Invalid", description: error.Message));
        }
        var id = Guid.NewGuid();
        store.SaveEntry(new SavedEntry(id, entry));
        return Task.FromResult<ErrorOr<CreateEntryOutput>>(new CreateEntryOutput(id));
    }
}
