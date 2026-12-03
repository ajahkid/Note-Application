using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public interface INoteRepository
{
    Task<List<Note>> GetForOwnerAsync(int ownerId);
    Task<List<CategoryNoteSummary>> GetCountsByCategoryAsync(int ownerId);
    Task<Note?> FindByIdAsync(int id);
    Task AddAsync(Note note);
    Task SaveChangesAsync();
    Task DeleteAsync(Note note);
}
