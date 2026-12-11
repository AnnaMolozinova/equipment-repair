using backend.Services;
using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly AppDbContext _context;

    public AuthController(AuthService authService, AppDbContext context)
    {
        _authService = authService;
        _context = context;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _authService.Authenticate(request.Login, request.Password);
        if (user == null) return Unauthorized(new { message = "Неверный логин или пароль" });

        var token = _authService.GenerateJwtToken(user);

        return Ok(new
        {
            id = user.Id,
            login = user.Login,
            role = user.Role?.Name,
            fullName = user.FullName,
            token = token
        });
    }

    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        var users = _context.Users
            .Include(u => u.Role)
            .Select(u => new {
                id = u.Id,
                fullName = u.FullName,
                role = u.Role != null ? u.Role.Name : "Unknown"
            })
            .ToList();

        return Ok(users);
    }
}

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}