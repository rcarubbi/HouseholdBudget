using HouseholdBudget.Application.UseCases;
using Moq;

namespace HouseholdBudget.Application.Tests.UseCases;

[TestClass]
public sealed class CreateEntryCommandTests
{
    private readonly Mock<IBudgetStore> _store = new();
    private CreateEntryCommand _sut = null!;

    public CreateEntryCommandTests() => CreateSut();

    private void CreateSut() => _sut = new CreateEntryCommand(_store.Object);

    [TestMethod]
    public async Task Handle_WhenAmountIsInvalid_ThenReturnsValidationErrorWithoutSaving()
    {
        var input = new CreateEntryInput("Rent", "Home", 0m, false,
            new DateOnly(2026, 1, 1), EntryFrequency.OneOff, 1);

        var result = await _sut.Handle(input, TestContext.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.FirstError.Type.ShouldBe(ErrorOr.ErrorType.Validation);
        _store.Verify(x => x.SaveEntry(It.IsAny<SavedEntry>()), Times.Never);
    }

    [TestMethod]
    public async Task Handle_WhenEntryIsValid_ThenStoresEntryAndReturnsItsId()
    {
        SavedEntry? saved = null;
        _store.Setup(x => x.SaveEntry(It.IsAny<SavedEntry>())).Callback<SavedEntry>(x => saved = x);
        var input = new CreateEntryInput("Rent", "Home", 1200m, false,
            new DateOnly(2026, 1, 1), EntryFrequency.Recurring, 1);

        var result = await _sut.Handle(input, TestContext.CancellationToken);

        result.IsError.ShouldBeFalse();
        result.Value.Id.ShouldNotBe(Guid.Empty);
        saved.ShouldNotBeNull();
        saved.Id.ShouldBe(result.Value.Id);
        saved.Entry.Description.ShouldBe("Rent");
        saved.Entry.Amount.ShouldBe(1200m);
        _store.Verify(x => x.SaveEntry(It.IsAny<SavedEntry>()), Times.Once);
    }

    public TestContext TestContext { get; set; } = null!;
}
