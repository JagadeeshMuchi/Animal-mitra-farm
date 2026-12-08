using Backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MekalaMitra.Api.Controllers;

public record LoginRequest(string Username, string Password);

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuthController(AppDbContext db) => _db = db;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username and password are required." });

        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Username.ToLower() == request.Username.Trim().ToLower() &&
            u.Password == request.Password);

        if (user == null)
            return Unauthorized(new { message = "Invalid username or password." });

        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        return Ok(new
        {
            token,
            user = new
            {
                id = user.Id,
                username = user.Username,
                name = user.DisplayName,
                role = user.Role
            }
        });
    }
}
