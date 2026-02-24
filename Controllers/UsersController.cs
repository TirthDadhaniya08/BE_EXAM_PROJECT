using BE_EXAM_PROJECT.DTOs;
using BE_EXAM_PROJECT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "MANAGER")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Include(u => u.Role)
            .Select(u => new
            {
                id = u.Id,
                name = u.Name,
                email = u.Email,
                role = new
                {
                    id = u.Role.Id,
                    name = u.Role.Name
                },
                created_at = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }


    [HttpPost]
    public async Task<IActionResult> CreateUser(UserDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("Email already exists");

        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == dto.Role);

        if (role == null)
            return BadRequest("Invalid role");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            RoleId = role.Id,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return StatusCode(201, new
        {
            id = user.Id,
            name = user.Name,
            email = user.Email,
            role = new
            {
                id = role.Id,
                name = role.Name
            },
            created_at = user.CreatedAt
        });
    }
}