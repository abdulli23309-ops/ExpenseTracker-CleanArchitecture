using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Interfaces;

public interface IBudgetService
{
    Task<IEnumerable<BudgetDto>> GetUserBudgetsAsync(Guid userId);
    Task<BudgetDto?> GetByIdAsync(Guid id, Guid userId);
    Task<BudgetDto> CreateAsync(CreateBudgetDto dto, Guid userId);
    Task<BudgetDto?> UpdateAsync(Guid id, UpdateBudgetDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}