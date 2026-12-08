using Microsoft.AspNetCore.Identity;

namespace GrillHouse.Api.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}