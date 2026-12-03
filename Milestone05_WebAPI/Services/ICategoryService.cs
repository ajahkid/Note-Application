using Milestone05_WebAPI.Dtos;

namespace Milestone05_WebAPI.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();
}
