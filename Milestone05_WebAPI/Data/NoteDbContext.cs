using Microsoft.EntityFrameworkCore;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public class NoteDbContext : DbContext
{
    public NoteDbContext(DbContextOptions<NoteDbContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes => Set<Note>();
}
