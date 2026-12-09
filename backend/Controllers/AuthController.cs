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
        return Ok(new { token, role = user.Role, fullName = user.FullName });
    }

    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        // Отдаем всех, кто Engineer (или просто всех, чтобы точно было видно)
        var users = _context.Users
            .Select(u => new {
                id = u.Id,
                fullName = u.FullName,
                role = u.Role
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