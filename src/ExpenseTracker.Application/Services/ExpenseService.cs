using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Mappings;

namespace ExpenseTracker.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ExpenseService(IExpenseRepository expenseRepository, ICategoryRepository categoryRepository)
    {
        _expenseRepository = expenseRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<ExpenseDto>> GetUserExpensesAsync(Guid userId)
    {
        var expenses = await _expenseRepository.GetByUserIdAsync(userId);
        return expenses.Select(ExpenseMapper.ToDto);
    }

    public async Task<ExpenseDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense is null || expense.UserId != userId)
            return null;

        return ExpenseMapper.ToDto(expense);
    }

    public async Task<ExpenseDto> CreateAsync(CreateExpenseDto dto, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category is null || category.UserId != userId)
            throw new InvalidOperationException("Invalid category.");

        var expense = ExpenseMapper.ToEntity(dto, userId);
        await _expenseRepository.AddAsync(expense); // saves
        await _expenseRepository.SaveChangesAsync();

        return new ExpenseDto
        {
            Id = expense.Id,
            CategoryId = expense.CategoryId,
            CategoryName = category.Name,
            Title = expense.Title,
            Description = expense.Description,
            Amount = expense.Amount,
            ExpenseDate = expense.ExpenseDate,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };
    }

    public async Task<ExpenseDto?> UpdateAsync(Guid id, UpdateExpenseDto dto, Guid userId)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense is null || expense.UserId != userId)
            return null;

        ExpenseMapper.UpdateEntity(dto, expense);
        _expenseRepository.Update(expense); // saves
        await _expenseRepository.SaveChangesAsync();
        return ExpenseMapper.ToDto(expense);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var expense = await _expenseRepository.GetByIdAsync(id);
        if (expense is null || expense.UserId != userId)
            return false;

        _expenseRepository.Delete(expense); // saves
        await _expenseRepository.SaveChangesAsync();
        return true;
    }
}