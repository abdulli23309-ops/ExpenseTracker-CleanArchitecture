using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Interfaces;

public interface IBudgetRepository : IGenericRepository<Budget>
{
    Task<IEnumerable<Budget>> GetByUserIdAsync(Guid userId);
    Task<Budget?> GetByUserAndCategoryAndMonthAsync(Guid userId, Guid categoryId, int month, int year);
    Task<bool> IsBudgetOwnedByUserAsync(Guid budgetId, Guid userId);
}