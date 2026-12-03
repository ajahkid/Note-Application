using Microsoft.EntityFrameworkCore;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Category>> GetAllAsync()
    {
        return _context.Categories
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public Task<Category?> FindByIdAsync(int id)
    {
        return _context.Categories.FindAsync(id).AsTask();
    }
}
