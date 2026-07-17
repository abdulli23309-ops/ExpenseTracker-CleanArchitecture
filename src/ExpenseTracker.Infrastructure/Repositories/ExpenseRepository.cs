using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public class ExpenseRepository : GenericRepository<Expense>, IExpenseRepository
{
    public ExpenseRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Expense>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.AsNoTracking()
                           .Include(e => e.Category) // for mapping
                           .Where(e => e.UserId == userId)
                           .ToListAsync();
    }

    public async Task<IEnumerable<Expense>> GetByCategoryIdAsync(Guid categoryId)
    {
        return await _dbSet.AsNoTracking()
                           .Where(e => e.CategoryId == categoryId)
                           .ToListAsync();
    }

    public async Task<bool> IsExpenseOwnedByUserAsync(Guid expenseId, Guid userId)
    {
        return await _dbSet.AnyAsync(e => e.Id == expenseId && e.UserId == userId);
    }
}