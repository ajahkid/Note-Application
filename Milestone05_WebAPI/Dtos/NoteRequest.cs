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
}
