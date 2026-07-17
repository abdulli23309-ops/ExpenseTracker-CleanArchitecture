using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Interfaces;

public interface IExpenseRepository : IGenericRepository<Expense>
{
    Task<IEnumerable<Expense>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Expense>> GetByCategoryIdAsync(Guid categoryId);
    Task<bool> IsExpenseOwnedByUserAsync(Guid expenseId, Guid userId);
}