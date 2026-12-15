using ErrorOr;
using HouseholdBudget.Domain;

namespace HouseholdBudget.Application.UseCases;

public interface IBudgetQueries
{
    IReadOnlyList<SavedEntry> ReadEntries();
    decimal ReadBudget(int year, int month);
}

public sealed record GetMonthInput(int Year, int Month) : IInput;
public sealed record MonthEntry(Guid Id, string Description, string Category, decimal Amount,
    bool IsIncome, DateOnly Start, EntryFrequency Frequency, int Installments);
public sealed record GetMonthOutput(decimal Income, decimal Expenses, decimal Balance,
    decimal Budget, decimal BudgetRemaining, IReadOnlyList<MonthEntry> Entries);

public sealed class GetMonthQuery(IBudgetQueries queries) : IUseCase<GetMonthInput, ErrorOr<GetMonthOutput>>
{
    public Task<ErrorOr<GetMonthOutput>> Handle(GetMonthInput input, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var entries = queries.ReadEntries();
        decimal budget = queries.ReadBudget(input.Year, input.Month);
        var summary = MonthlySummary.Calculate(entries.Select(x => x.Entry), input.Year, input.Month, budget);
        var result = entries.Where(x => x.Entry.OccursIn(input.Year, input.Month))
            .OrderBy(x => x.Entry.Start.Day).ThenBy(x => x.Entry.Description)
            .Select(x => new MonthEntry(x.Id, x.Entry.Description, x.Entry.Category, x.Entry.Amount,
                x.Entry.IsIncome, x.Entry.Start, x.Entry.Frequency.MapToOutput(), x.Entry.Installments)).ToArray();
        return Task.FromResult<ErrorOr<GetMonthOutput>>(new GetMonthOutput(summary.Income,
            summary.Expenses, summary.Balance, budget, summary.BudgetRemaining, result));
    }
}
