using Microsoft.EntityFrameworkCore;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public class NoteRepository : INoteRepository
{
    private readonly AppDbContext _context;

    public NoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Note>> GetForOwnerAsync(int ownerId)
    {
        return _context.Notes
            .Include(note => note.Category)
            .Where(note => note.OwnerId == ownerId)
            .OrderBy(note => note.Id)
            .ToListAsync();
    }

    public Task<List<CategoryNoteSummary>> GetCountsByCategoryAsync(int ownerId)
    {
        return _context.Notes
            .Where(note => note.OwnerId == ownerId)
            .GroupBy(note => note.Category.Name)
            .Select(group => new CategoryNoteSummary
            {
                Category = group.Key,
                Count = group.Count()
            })
            .OrderBy(item => item.Category)
            .ToListAsync();
    }

    public Task<Note?> FindByIdAsync(int id)
    {
        return _context.Notes
            .Include(note => note.Category)
            .FirstOrDefaultAsync(note => note.Id == id);
    }

    public async Task AddAsync(Note note)
    {
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Note note)
    {
        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
    }
}
