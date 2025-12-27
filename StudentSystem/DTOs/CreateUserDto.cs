namespace StudentSystem.DTOs;
public class CreateUserDto
{
    public string Role { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Username { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MiddleName { get; set; }
    public int? GroupId { get; set; }
    public string Password { get; set; } = string.Empty;
}