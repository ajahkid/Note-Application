using Milestone05_WebAPI.Data;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _notes;
    private readonly ICategoryRepository _categories;

    public NoteService(INoteRepository notes, ICategoryRepository categories)
    {
        _notes = notes;
        _categories = categories;
    }

    public async Task<List<NoteResponse>> GetAllAsync(int ownerId)
    {
        List<Note> notes = await _notes.GetForOwnerAsync(ownerId);
        return notes.Select(ToResponse).ToList();
    }

    public async Task<NoteStatisticsResponse> GetStatisticsAsync(int ownerId)
    {
        List<CategoryNoteSummary> summaries = await _notes.GetCountsByCategoryAsync(ownerId);
        List<CategoryNoteCount> counts = summaries.Select(item => new CategoryNoteCount
        {
            Category = item.Category,
            Count = item.Count
        }).ToList();
        return new NoteStatisticsResponse
        {
            TotalNotes = counts.Sum(item => item.Count),
            NotesByCategory = counts
        };
    }

    public async Task<OperationResult<NoteResponse>> GetByIdAsync(int id, int ownerId)
    {
        Note? note = await _notes.FindByIdAsync(id);
        if (note == null)
        {
            return new OperationResult<NoteResponse>(OperationStatus.NotFound);
        }

        if (note.OwnerId != ownerId)
        {
            return new OperationResult<NoteResponse>(OperationStatus.Forbidden);
        }

        return new OperationResult<NoteResponse>(OperationStatus.Success, ToResponse(note));
    }

    public async Task<OperationResult<NoteResponse>> CreateAsync(NoteRequest request, int ownerId)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            string.IsNullOrWhiteSpace(request.Content))
        {
            return new OperationResult<NoteResponse>(OperationStatus.Invalid);
        }

        Category? category = await _categories.FindByIdAsync(request.CategoryId);
        if (category == null)
        {
            return new OperationResult<NoteResponse>(OperationStatus.Invalid);
        }

        Note note = new Note
        {
            Title = request.Title.Trim(),
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow,
            OwnerId = ownerId,
            CategoryId = category.Id,
            Category = category
        };

        await _notes.AddAsync(note);
        return new OperationResult<NoteResponse>(OperationStatus.Success, ToResponse(note));
    }

    public async Task<OperationResult<NoteResponse>> UpdateAsync(int id, NoteRequest request, int ownerId)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            string.IsNullOrWhiteSpace(request.Content))
        {
            return new OperationResult<NoteResponse>(OperationStatus.Invalid);
        }

        Note? note = await _notes.FindByIdAsync(id);
        if (note == null)
        {
            return new OperationResult<NoteResponse>(OperationStatus.NotFound);
        }

        if (note.OwnerId != ownerId)
        {
            return new OperationResult<NoteResponse>(OperationStatus.Forbidden);
        }

        Category? category = await _categories.FindByIdAsync(request.CategoryId);
        if (category == null)
        {
            return new OperationResult<NoteResponse>(OperationStatus.Invalid);
        }

        note.Title = request.Title.Trim();
        note.Content = request.Content.Trim();
        note.CategoryId = category.Id;
        note.Category = category;
        await _notes.SaveChangesAsync();

        return new OperationResult<NoteResponse>(OperationStatus.Success, ToResponse(note));
    }

    public async Task<OperationResult<bool>> DeleteAsync(int id, int ownerId)
    {
        Note? note = await _notes.FindByIdAsync(id);
        if (note == null)
        {
            return new OperationResult<bool>(OperationStatus.NotFound);
        }

        if (note.OwnerId != ownerId)
        {
            return new OperationResult<bool>(OperationStatus.Forbidden);
        }

        await _notes.DeleteAsync(note);
        return new OperationResult<bool>(OperationStatus.Success, true);
    }

    private static NoteResponse ToResponse(Note note)
    {
        return new NoteResponse
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            CreatedAt = note.CreatedAt,
            Category = note.Category.Name
        };
    }
}
