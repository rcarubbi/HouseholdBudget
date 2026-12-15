using ErrorOr;

namespace HouseholdBudget.Application.UseCases;

public sealed record DeleteEntryInput(Guid Id) : IInput;
public sealed record DeleteEntryOutput;

public sealed class DeleteEntryCommand(IBudgetStore store) : IUseCase<DeleteEntryInput, ErrorOr<DeleteEntryOutput>>
{
    public Task<ErrorOr<DeleteEntryOutput>> Handle(DeleteEntryInput input, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        store.DeleteEntry(input.Id);
        return Task.FromResult<ErrorOr<DeleteEntryOutput>>(new DeleteEntryOutput());
    }
}
