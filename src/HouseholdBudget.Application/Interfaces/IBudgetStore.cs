using HouseholdBudget.Domain;

namespace HouseholdBudget.Application;

public record SavedEntry(Guid Id, FinancialEntry Entry);

public interface IBudgetStore
{
    void SaveEntry(SavedEntry entry);
    void DeleteEntry(Guid id);
    void SaveBudget(int year, int month, decimal budget);
}
