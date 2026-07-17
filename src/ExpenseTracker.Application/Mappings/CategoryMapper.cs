using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Mappings;

public static class CategoryMapper
{
    public static CategoryDto ToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }

    public static Category ToEntity(CreateCategoryDto dto, Guid userId)
    {
        return new Category(userId, dto.Name, dto.Description);
    }

    public static void UpdateEntity(UpdateCategoryDto dto, Category category)
    {
        category.Update(dto.Name, dto.Description);
    }
}