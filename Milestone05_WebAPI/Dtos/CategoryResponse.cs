namespace Milestone05_WebAPI.Dtos;

public class CategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class NoteStatisticsResponse
{
    public int TotalNotes { get; set; }
    public List<CategoryNoteCount> NotesByCategory { get; set; } = new List<CategoryNoteCount>();
}

public class CategoryNoteCount
{
    public string Category { get; set; } = "";
    public int Count { get; set; }
}
