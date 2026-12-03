using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Note>()
            .Property(note => note.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Entity<Note>()
            .Property(note => note.Content)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Entity<Note>()
            .HasOne(note => note.Owner)
            .WithMany(user => user.Notes)
            .HasForeignKey(note => note.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Note>()
            .HasOne(note => note.Category)
            .WithMany(category => category.Notes)
            .HasForeignKey(note => note.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Category>()
            .Property(category => category.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Personal" },
            new Category { Id = 2, Name = "School" },
            new Category { Id = 3, Name = "Work" });
    }
}
