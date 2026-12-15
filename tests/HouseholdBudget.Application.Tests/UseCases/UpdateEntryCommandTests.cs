using HouseholdBudget.Application.UseCases;
using Moq;

namespace HouseholdBudget.Application.Tests.UseCases;

[TestClass]
public sealed class UpdateEntryCommandTests
{
    private readonly Mock<IBudgetStore> _store = new();
    private UpdateEntryCommand _sut = null!;
    public UpdateEntryCommandTests() => CreateSut();
    private void CreateSut() => _sut = new UpdateEntryCommand(_store.Object);
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Handle_WhenEntryIsValid_ThenUpdatesSeriesWithSameId()
    {
        var id = Guid.NewGuid();
        SavedEntry? saved = null;
        _store.Setup(x => x.SaveEntry(It.IsAny<SavedEntry>())).Callback<SavedEntry>(x => saved = x);
        var input = new UpdateEntryInput(id, "Rent", "Home", 150m, false,
            new DateOnly(2026, 1, 1), EntryFrequency.Recurring, 1);

        var result = await _sut.Handle(input, TestContext.CancellationToken);

        result.IsError.ShouldBeFalse();
        saved.ShouldNotBeNull();
        saved.Id.ShouldBe(id);
        saved.Entry.Amount.ShouldBe(150m);
        _store.Verify(x => x.SaveEntry(It.IsAny<SavedEntry>()), Times.Once);
    }
}
