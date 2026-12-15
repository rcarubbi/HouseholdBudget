namespace HouseholdBudget.Application.UseCases;

public interface IInput;

public interface IUseCase<in TInput, TOutput> where TInput : IInput
{
    Task<TOutput> Handle(TInput input, CancellationToken ct);
}
