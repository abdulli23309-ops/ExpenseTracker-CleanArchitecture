using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Mappings;

namespace ExpenseTracker.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BudgetService(IBudgetRepository budgetRepository, ICategoryRepository categoryRepository)
    {
        _budgetRepository = budgetRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<BudgetDto>> GetUserBudgetsAsync(Guid userId)
    {
        var budgets = await _budgetRepository.GetByUserIdAsync(userId);
        return budgets.Select(BudgetMapper.ToDto);
    }

    public async Task<BudgetDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var budget = await _budgetRepository.GetByIdAsync(id);
        if (budget is null || budget.UserId != userId)
            return null;

        return BudgetMapper.ToDto(budget);
    }

    public async Task<BudgetDto> CreateAsync(CreateBudgetDto dto, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category is null || category.UserId != userId)
            throw new InvalidOperationException("Invalid category.");

        var existing = await _budgetRepository.GetByUserAndCategoryAndMonthAsync(userId, dto.CategoryId, dto.Month, dto.Year);
        if (existing is not null)
            throw new InvalidOperationException("A budget already exists for this category and month.");

        var budget = BudgetMapper.ToEntity(dto, userId);
        await _budgetRepository.AddAsync(budget);
        await _budgetRepository.SaveChangesAsync();

        return new BudgetDto
        {
            Id = budget.Id,
            CategoryId = budget.CategoryId,
            CategoryName = category.Name,
            Amount = budget.Amount,
            Month = budget.Month,
            Year = budget.Year,
            CreatedAt = budget.CreatedAt,
            UpdatedAt = budget.UpdatedAt
        };
    }

    public async Task<BudgetDto?> UpdateAsync(Guid id, UpdateBudgetDto dto, Guid userId)
    {
        var budget = await _budgetRepository.GetByIdAsync(id);
        if (budget is null || budget.UserId != userId)
            return null;

        BudgetMapper.UpdateEntity(dto, budget);
        _budgetRepository.Update(budget);
        await _budgetRepository.SaveChangesAsync();
        return BudgetMapper.ToDto(budget);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var budget = await _budgetRepository.GetByIdAsync(id);
        if (budget is null || budget.UserId != userId)
            return false;

        _budgetRepository.Delete(budget);
        await _budgetRepository.SaveChangesAsync();
        return true;
    }
}