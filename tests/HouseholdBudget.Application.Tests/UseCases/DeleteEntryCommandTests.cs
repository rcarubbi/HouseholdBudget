using HouseholdBudget.Application.UseCases;
using Moq;

namespace HouseholdBudget.Application.Tests.UseCases;

[TestClass]
public sealed class DeleteEntryCommandTests
{
    private readonly Mock<IBudgetStore> _store = new();
    private DeleteEntryCommand _sut = null!;

    public DeleteEntryCommandTests() => CreateSut();
    private void CreateSut() => _sut = new DeleteEntryCommand(_store.Object);
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Handle_WhenEntryIsSelected_ThenDeletesItsSeries()
    {
        var id = Guid.NewGuid();

        var result = await _sut.Handle(new DeleteEntryInput(id), TestContext.CancellationToken);

        result.IsError.ShouldBeFalse();
        _store.Verify(x => x.DeleteEntry(id), Times.Once);
    }
}
