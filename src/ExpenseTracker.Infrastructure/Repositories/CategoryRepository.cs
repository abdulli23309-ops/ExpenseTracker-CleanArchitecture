using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Category>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.AsNoTracking()
                           .Where(c => c.UserId == userId)
                           .ToListAsync();
    }

    public async Task<bool> IsCategoryOwnedByUserAsync(Guid categoryId, Guid userId)
    {
        return await _dbSet.AnyAsync(c => c.Id == categoryId && c.UserId == userId);
    }
}