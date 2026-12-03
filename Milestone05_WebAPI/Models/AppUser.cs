using Microsoft.AspNetCore.Identity;

namespace Milestone05_WebAPI.Models;

public class AppUser : IdentityUser<int>
{
    public List<Note> Notes { get; set; } = new List<Note>();
}
