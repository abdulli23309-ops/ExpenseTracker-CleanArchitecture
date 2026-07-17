using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetUserExpensesAsync(Guid userId);
    Task<ExpenseDto?> GetByIdAsync(Guid id, Guid userId);
    Task<ExpenseDto> CreateAsync(CreateExpenseDto dto, Guid userId);
    Task<ExpenseDto?> UpdateAsync(Guid id, UpdateExpenseDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}