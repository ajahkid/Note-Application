using Milestone05_WebAPI.Data;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;

    public CategoryService(ICategoryRepository categories)
    {
        _categories = categories;
    }

    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        List<Category> categories = await _categories.GetAllAsync();
        return categories.Select(category => new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name
        }).ToList();
    }
}
