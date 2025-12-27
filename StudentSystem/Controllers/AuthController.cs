using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;
using StudentSystem.Services;
using System.Security.Claims;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IBaseRepository<User> _userRepository;
    private readonly IAuthService _authService;
    private readonly AppDbContext _context;

    public AuthController(IBaseRepository<User> userRepository, IAuthService authService, AppDbContext context)
    {
        _userRepository = userRepository;
        _authService = authService;
        _context = context;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
    {
        var existingUser = (await _userRepository.GetAllAsync())
            .FirstOrDefault(u => u.Username == registerDto.Username);

        if (existingUser != null)
            return BadRequest("Username already exists");

        var (hash, salt) = _authService.HashPassword(registerDto.Password);

        var user = new User
        {
            Username = registerDto.Username,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = registerDto.Role
        };

        await _userRepository.CreateAsync(user);

        var token = _authService.GenerateJwtToken(user);
        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Role = user.Role,
            Expires = DateTime.UtcNow.AddDays(7)
        };
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
    {
        User? user = null;

        
        user = (await _userRepository.GetAllAsync())
            .FirstOrDefault(u => u.Username == loginDto.Username);

       
        if (user == null)
        {
            var student = await _context.students
                .FirstOrDefaultAsync(s => s.Email == loginDto.Username && s.DeletedAt == null);

            if (student != null)
            {
                
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == student.Email);

                if (existingUser != null)
                {
                    user = existingUser;
                }
                else
                {
                    
                    var (hash, salt) = _authService.HashPassword(loginDto.Password);

                    user = new User
                    {
                        Username = student.Email,
                        Role = "Student",
                        PasswordHash = hash,
                        PasswordSalt = salt,
                    };

                    await _userRepository.CreateAsync(user);
                }
            }
        }

        
if (user == null)
{
    
    var allTeachers = await _context.teachers
        .Where(t => t.DeletedAt == null)
        .ToListAsync();

    var teacher = allTeachers
        .FirstOrDefault(t => 
            $"{t.LastName} {t.FirstName} {t.MiddleName}".Trim() == loginDto.Username || 
            $"{t.LastName} {t.FirstName}".Trim() == loginDto.Username ||
            t.LastName == loginDto.Username);

    if (teacher != null)
    {
        var teacherFullName = $"{teacher.LastName} {teacher.FirstName} {teacher.MiddleName}".Trim();
        
        
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == teacherFullName);

        if (existingUser != null)
        {
            user = existingUser;
        }
        else
        {
            var (hash, salt) = _authService.HashPassword(loginDto.Password);
            
            user = new User
            {
                Username = teacherFullName,
                Role = "Teacher",
                PasswordHash = hash,
                PasswordSalt = salt,
            };

            await _userRepository.CreateAsync(user);
        }
    }
}
        
        if (user == null || !_authService.VerifyPassword(loginDto.Password, user.PasswordHash, user.PasswordSalt))
            return Unauthorized("Invalid credentials");

        var token = _authService.GenerateJwtToken(user);
        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Role = user.Role,
            Expires = DateTime.UtcNow.AddDays(7)
        };
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult> GetCurrentUser()
    {
        var username = User.Identity?.Name;
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(username))
            return Unauthorized();

        return Ok(new
        {
            Id = userId,
            Username = username,
            Role = userRole
        });
    }
}