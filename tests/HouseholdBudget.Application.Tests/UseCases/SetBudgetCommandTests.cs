using HouseholdBudget.Application.UseCases;
using Moq;

namespace HouseholdBudget.Application.Tests.UseCases;

[TestClass]
public sealed class SetBudgetCommandTests
{
    private readonly Mock<IBudgetStore> _store = new();
    private SetBudgetCommand _sut = null!;
    public SetBudgetCommandTests() => CreateSut();
    private void CreateSut() => _sut = new SetBudgetCommand(_store.Object);
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task Handle_WhenBudgetIsNegative_ThenReturnsValidationErrorWithoutSaving()
    {
        var input = new SetBudgetInput(2026, 2, -1m);

        var result = await _sut.Handle(input, TestContext.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.FirstError.Type.ShouldBe(ErrorOr.ErrorType.Validation);
        _store.Verify(x => x.SaveBudget(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
    }

    [TestMethod]
    public async Task Handle_WhenBudgetIsValid_ThenSavesForSelectedMonth()
    {
        var input = new SetBudgetInput(2026, 2, 1000m);

        var result = await _sut.Handle(input, TestContext.CancellationToken);

        result.IsError.ShouldBeFalse();
        _store.Verify(x => x.SaveBudget(2026, 2, 1000m), Times.Once);
    }
}
