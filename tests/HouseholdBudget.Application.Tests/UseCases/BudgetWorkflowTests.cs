using HouseholdBudget.Application.UseCases;

namespace HouseholdBudget.Application.Tests.UseCases;

[TestClass]
public sealed class BudgetWorkflowTests
{
    private readonly MemoryStore _store = new();
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Handle_WhenMonthIsRequested_ThenReturnsThatMonthsBudget()
    {
        var set = new SetBudgetCommand(_store);
        var query = new GetMonthQuery(_store);
        await set.Handle(new SetBudgetInput(2026, 1, 1250m), TestContext.CancellationToken);

        var january = await query.Handle(new GetMonthInput(2026, 1), TestContext.CancellationToken);
        var february = await query.Handle(new GetMonthInput(2026, 2), TestContext.CancellationToken);

        january.Value.Budget.ShouldBe(1250m);
        february.Value.Budget.ShouldBe(0m);
    }

    [TestMethod]
    public async Task Handle_WhenBudgetIsSet_ThenSummaryUsesSelectedMonth()
    {
        await new CreateEntryCommand(_store).Handle(new CreateEntryInput("Rent", "Home", 400m,
            false, new DateOnly(2026, 1, 1), EntryFrequency.Recurring, 1), TestContext.CancellationToken);
        await new SetBudgetCommand(_store).Handle(new SetBudgetInput(2026, 2, 1000m), TestContext.CancellationToken);

        var result = await new GetMonthQuery(_store).Handle(new GetMonthInput(2026, 2), TestContext.CancellationToken);

        result.Value.Expenses.ShouldBe(400m);
        result.Value.BudgetRemaining.ShouldBe(600m);
        result.Value.Balance.ShouldBe(-400m);
    }

    [TestMethod]
    public async Task Handle_WhenSeriesIsUpdatedAndDeleted_ThenBothChangesAffectWholeSeries()
    {
        var created = await new CreateEntryCommand(_store).Handle(new CreateEntryInput("Rent", "Home",
            100m, false, new DateOnly(2026, 1, 1), EntryFrequency.Recurring, 1), TestContext.CancellationToken);
        var id = created.Value.Id;
        await new UpdateEntryCommand(_store).Handle(new UpdateEntryInput(id, "Rent updated", "Home",
            150m, false, new DateOnly(2026, 1, 1), EntryFrequency.Recurring, 1), TestContext.CancellationToken);
        var query = new GetMonthQuery(_store);
        var updated = await query.Handle(new GetMonthInput(2026, 2), TestContext.CancellationToken);

        await new DeleteEntryCommand(_store).Handle(new DeleteEntryInput(id), TestContext.CancellationToken);
        var deleted = await query.Handle(new GetMonthInput(2026, 2), TestContext.CancellationToken);

        updated.Value.Entries.Single().Amount.ShouldBe(150m);
        deleted.Value.Entries.ShouldBeEmpty();
    }

    [TestMethod]
    public async Task Handle_WhenEntryIsCreated_ThenItAppearsInMonth()
    {
        var input = new CreateEntryInput("Groceries", "Food", 25m, false,
            new DateOnly(2026, 1, 1), EntryFrequency.OneOff, 1);

        var created = await new CreateEntryCommand(_store).Handle(input, TestContext.CancellationToken);
        var month = await new GetMonthQuery(_store).Handle(new GetMonthInput(2026, 1), TestContext.CancellationToken);

        created.Value.Id.ShouldNotBe(Guid.Empty);
        var saved = month.Value.Entries.Single();
        saved.Id.ShouldBe(created.Value.Id);
        saved.Description.ShouldBe("Groceries");
    }

    private sealed class MemoryStore : IBudgetStore, IBudgetQueries
    {
        private readonly Dictionary<Guid, SavedEntry> entries = [];
        private readonly Dictionary<(int, int), decimal> budgets = [];
        public IReadOnlyList<SavedEntry> LoadEntries() => entries.Values.ToArray();
        public IReadOnlyList<SavedEntry> ReadEntries() => LoadEntries();
        public void SaveEntry(SavedEntry entry) => entries[entry.Id] = entry;
        public void DeleteEntry(Guid id) => entries.Remove(id);
        public decimal LoadBudget(int year, int month) => budgets.GetValueOrDefault((year, month));
        public decimal ReadBudget(int year, int month) => LoadBudget(year, month);
        public void SaveBudget(int year, int month, decimal budget) => budgets[(year, month)] = budget;
    }
}
