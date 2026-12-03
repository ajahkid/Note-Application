using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Services;

namespace Milestone05_WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<NoteResponse>>> GetAll()
    {
        return Ok(await _noteService.GetAllAsync(GetUserId()));
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<NoteStatisticsResponse>> GetStatistics()
    {
        return Ok(await _noteService.GetStatisticsAsync(GetUserId()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<NoteResponse>> GetById(int id)
    {
        OperationResult<NoteResponse> result = await _noteService.GetByIdAsync(id, GetUserId());
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest request)
    {
        OperationResult<NoteResponse> result = await _noteService.CreateAsync(request, GetUserId());
        if (result.Status == OperationStatus.Success)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        return ToActionResult(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<NoteResponse>> Update(int id, NoteRequest request)
    {
        OperationResult<NoteResponse> result =
            await _noteService.UpdateAsync(id, request, GetUserId());
        return ToActionResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        OperationResult<bool> result = await _noteService.DeleteAsync(id, GetUserId());
        if (result.Status == OperationStatus.Success)
        {
            return NoContent();
        }

        return ToActionResult(result);
    }

    private int GetUserId()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(userId!);
    }

    private ActionResult ToActionResult<T>(OperationResult<T> result)
    {
        if (result.Status == OperationStatus.NotFound)
        {
            return NotFound();
        }

        if (result.Status == OperationStatus.Forbidden)
        {
            return Forbid();
        }

        if (result.Status == OperationStatus.Invalid)
        {
            return BadRequest(new { message = "The note fields or category are invalid." });
        }

        return Ok(result.Value);
    }
}
