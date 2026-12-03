using System.ComponentModel.DataAnnotations;

namespace Milestone05_WebAPI.Dtos;

public class NoteRequest
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Required]
    [StringLength(2000)]
    public string Content { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}

public class NoteResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string Category { get; set; } = "";
}
