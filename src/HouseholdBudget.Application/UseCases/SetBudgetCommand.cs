using ErrorOr;
using HouseholdBudget.Domain;

namespace HouseholdBudget.Application.UseCases;

public sealed record SetBudgetInput(int Year, int Month, decimal Amount) : IInput;
public sealed record SetBudgetOutput;

public sealed class SetBudgetCommand(IBudgetStore store) : IUseCase<SetBudgetInput, ErrorOr<SetBudgetOutput>>
{
    public Task<ErrorOr<SetBudgetOutput>> Handle(SetBudgetInput input, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        try
        {
            _ = MonthlySummary.Calculate([], input.Year, input.Month, input.Amount);
        }
        catch (ArgumentOutOfRangeException error)
        {
            return Task.FromResult<ErrorOr<SetBudgetOutput>>(Error.Validation("Budget.Invalid", error.Message));
        }
        store.SaveBudget(input.Year, input.Month, input.Amount);
        return Task.FromResult<ErrorOr<SetBudgetOutput>>(new SetBudgetOutput());
    }
}
