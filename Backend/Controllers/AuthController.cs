using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Models;
using BCrypt.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public IActionResult Register(User user)
    {
        var exists = _db.Users.Any(u => u.Username == user.Username);
        if (exists) return BadRequest("User already exists");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok("Registered");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(User login)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == login.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(login.PasswordHash, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };

        var identity = new ClaimsIdentity(claims, "Cookies");

        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

        return Ok("Login success");
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return Ok("Logged out");
    }
}