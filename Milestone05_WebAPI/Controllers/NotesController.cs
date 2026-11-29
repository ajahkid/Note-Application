using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milestone05_WebAPI.Data;
using Milestone05_WebAPI.Dtos;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Controllers;

[ApiController]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly NoteDbContext _context;

    public NotesController(NoteDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Note>>> GetAll()
    {
        List<Note> notes = await _context.Notes
            .OrderBy(note => note.Id)
            .ToListAsync();

        return Ok(notes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Note>> GetById(int id)
    {
        Note? note = await _context.Notes.FindAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<Note>> Create(NoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest("Title and content are required.");
        }

        Note note = new Note
        {
            Title = request.Title.Trim(),
            Content = request.Content.Trim()
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Note>> Update(int id, NoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest("Title and content are required.");
        }

        Note? note = await _context.Notes.FindAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        note.Title = request.Title.Trim();
        note.Content = request.Content.Trim();
        await _context.SaveChangesAsync();

        return Ok(note);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        Note? note = await _context.Notes.FindAsync(id);

        if (note == null)
        {
            return NotFound();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
