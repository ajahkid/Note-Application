namespace Milestone05_WebAPI.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Note> Notes { get; set; } = new List<Note>();
}
