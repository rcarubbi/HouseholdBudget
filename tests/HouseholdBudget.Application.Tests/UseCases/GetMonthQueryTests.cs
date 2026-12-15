using HouseholdBudget.Application.UseCases;
using HouseholdBudget.Domain;
using Moq;

namespace HouseholdBudget.Application.Tests.UseCases;

[TestClass]
public sealed class GetMonthQueryTests
{
    private readonly Mock<IBudgetQueries> _queries = new();
    private GetMonthQuery _sut = null!;
    public GetMonthQueryTests() => CreateSut();
    private void CreateSut() => _sut = new GetMonthQuery(_queries.Object);
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Handle_WhenMonthHasEntries_ThenReturnsOnlyApplicableEntriesAndSummary()
    {
        var id = Guid.NewGuid();
        _queries.Setup(x => x.ReadBudget(2026, 2)).Returns(1000m);
        _queries.Setup(x => x.ReadEntries()).Returns([
            new SavedEntry(id, new FinancialEntry("Rent", "Home", 400m, false,
                new DateOnly(2026, 1, 1), Frequency.Recurring)),
            new SavedEntry(Guid.NewGuid(), new FinancialEntry("Trip", "Travel", 200m, false,
                new DateOnly(2026, 3, 1), Frequency.OneOff))
        ]);

        var result = await _sut.Handle(new GetMonthInput(2026, 2), TestContext.CancellationToken);

        result.IsError.ShouldBeFalse();
        result.Value.Expenses.ShouldBe(400m);
        result.Value.BudgetRemaining.ShouldBe(600m);
        result.Value.Entries.Count.ShouldBe(1);
        result.Value.Entries[0].Id.ShouldBe(id);
        result.Value.Entries[0].Description.ShouldBe("Rent");
    }
}
