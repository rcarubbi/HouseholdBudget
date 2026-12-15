using HouseholdBudget.Domain;

namespace HouseholdBudget.Domain.Tests;

[TestClass]
public class MoneyTests
{
    [TestMethod]
    public void Constructor_WhenAmountHasFractionalCents_ThenThrows()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new Money(1.001m));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void Constructor_WhenAmountIsNotPositive_ThenThrows(int amount)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new Money(amount));
    }
}
