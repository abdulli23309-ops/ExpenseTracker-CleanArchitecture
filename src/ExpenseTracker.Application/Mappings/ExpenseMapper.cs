using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Mappings;

public static class ExpenseMapper
{
    public static ExpenseDto ToDto(Expense expense)
    {
        return new ExpenseDto
        {
            Id = expense.Id,
            CategoryId = expense.CategoryId,
            CategoryName = expense.Category?.Name ?? string.Empty,
            Title = expense.Title,
            Description = expense.Description,
            Amount = expense.Amount,
            ExpenseDate = expense.ExpenseDate,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };
    }

    public static Expense ToEntity(CreateExpenseDto dto, Guid userId)
    {
        return new Expense(userId, dto.CategoryId, dto.Title, dto.Amount, dto.ExpenseDate, dto.Description);
    }

    public static void UpdateEntity(UpdateExpenseDto dto, Expense expense)
    {
        expense.UpdateDetails(dto.Title, dto.Amount, dto.ExpenseDate, dto.Description);
    }
}