using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Mappings;

namespace ExpenseTracker.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryDto>> GetUserCategoriesAsync(Guid userId)
    {
        var categories = await _categoryRepository.GetByUserIdAsync(userId);
        return categories.Select(CategoryMapper.ToDto);
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null || category.UserId != userId)
            return null;

        return CategoryMapper.ToDto(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, Guid userId)
    {
        var category = CategoryMapper.ToEntity(dto, userId);
        await _categoryRepository.AddAsync(category);
        await _categoryRepository.SaveChangesAsync(); // persist
        return CategoryMapper.ToDto(category);
    }

    public async Task<CategoryDto?> UpdateAsync(Guid id, UpdateCategoryDto dto, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null || category.UserId != userId)
            return null;

        CategoryMapper.UpdateEntity(dto, category);
        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync();
        return CategoryMapper.ToDto(category);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null || category.UserId != userId)
            return false;

        _categoryRepository.Delete(category);
        await _categoryRepository.SaveChangesAsync();
        return true;
    }
}