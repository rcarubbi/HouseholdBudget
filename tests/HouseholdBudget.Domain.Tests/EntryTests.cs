using HouseholdBudget.Domain;

namespace HouseholdBudget.Domain.Tests;

[TestClass]
public class EntryTests
{
    [TestMethod]
    public void Constructor_WhenInstallmentCountIsZero_ThenThrows()
    {
        Should.Throw<ArgumentOutOfRangeException>(() =>
            new Entry(new DateOnly(2026, 1, 1), Frequency.Installment, 0));
    }

    [TestMethod]
    public void OccursIn_WhenInstallmentsCrossYear_ThenStopsAfterSpecifiedCount()
    {
        var entry = new Entry(new DateOnly(2026, 12, 31), Frequency.Installment, 3);

        entry.OccursIn(2026, 11).ShouldBeFalse();
        entry.OccursIn(2026, 12).ShouldBeTrue();
        entry.OccursIn(2027, 2).ShouldBeTrue();
        entry.OccursIn(2027, 3).ShouldBeFalse();
    }

    [TestMethod]
    public void OccursIn_WhenRecurring_ThenOccursFromStartMonthOnwards()
    {
        var entry = new Entry(new DateOnly(2026, 12, 15), Frequency.Recurring);

        entry.OccursIn(2026, 11).ShouldBeFalse();
        entry.OccursIn(2026, 12).ShouldBeTrue();
        entry.OccursIn(2027, 1).ShouldBeTrue();
    }

    [TestMethod]
    public void OccursIn_WhenOneOff_ThenOccursOnlyInStartingMonth()
    {
        var entry = new Entry(new DateOnly(2026, 5, 15), Frequency.OneOff);

        entry.OccursIn(2026, 5).ShouldBeTrue();
        entry.OccursIn(2026, 6).ShouldBeFalse();
    }
}
