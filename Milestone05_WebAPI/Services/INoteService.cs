using Milestone05_WebAPI.Dtos;

namespace Milestone05_WebAPI.Services;

public interface INoteService
{
    Task<List<NoteResponse>> GetAllAsync(int ownerId);
    Task<NoteStatisticsResponse> GetStatisticsAsync(int ownerId);
    Task<OperationResult<NoteResponse>> GetByIdAsync(int id, int ownerId);
    Task<OperationResult<NoteResponse>> CreateAsync(NoteRequest request, int ownerId);
    Task<OperationResult<NoteResponse>> UpdateAsync(int id, NoteRequest request, int ownerId);
    Task<OperationResult<bool>> DeleteAsync(int id, int ownerId);
}
