using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public class BudgetRepository : GenericRepository<Budget>, IBudgetRepository
{
    public BudgetRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Budget>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.AsNoTracking()
                           .Include(b => b.Category)
                           .Where(b => b.UserId == userId)
                           .ToListAsync();
    }

    public async Task<Budget?> GetByUserAndCategoryAndMonthAsync(Guid userId, Guid categoryId, int month, int year)
    {
        return await _dbSet.FirstOrDefaultAsync(
            b => b.UserId == userId && b.CategoryId == categoryId && b.Month == month && b.Year == year);
    }

    public async Task<bool> IsBudgetOwnedByUserAsync(Guid budgetId, Guid userId)
    {
        return await _dbSet.AnyAsync(b => b.Id == budgetId && b.UserId == userId);
    }
}