using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Mappings;

public static class BudgetMapper
{
    public static BudgetDto ToDto(Budget budget)
    {
        return new BudgetDto
        {
            Id = budget.Id,
            CategoryId = budget.CategoryId,
            CategoryName = budget.Category?.Name ?? string.Empty,
            Amount = budget.Amount,
            Month = budget.Month,
            Year = budget.Year,
            CreatedAt = budget.CreatedAt,
            UpdatedAt = budget.UpdatedAt
        };
    }

    public static Budget ToEntity(CreateBudgetDto dto, Guid userId)
    {
        return new Budget(userId, dto.CategoryId, dto.Amount, dto.Month, dto.Year);
    }

    public static void UpdateEntity(UpdateBudgetDto dto, Budget budget)
    {
        budget.UpdateAmount(dto.Amount);
    }
}