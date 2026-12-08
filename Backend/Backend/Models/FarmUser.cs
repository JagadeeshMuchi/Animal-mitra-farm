using System.ComponentModel.DataAnnotations;

namespace MekalaMitra.Api.Models;

public class FarmUser
{
    public int Id { get; set; }
    [Required] public string Username { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = "You"; // "You" or "Mama"
    public string Role { get; set; } = "Admin";
}
