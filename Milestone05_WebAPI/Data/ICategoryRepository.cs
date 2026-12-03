using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> FindByIdAsync(int id);
}
