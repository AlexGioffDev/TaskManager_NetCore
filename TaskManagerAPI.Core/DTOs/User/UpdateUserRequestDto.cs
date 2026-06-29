namespace TaskManagerAPI.Core.DTOs;

public class UpdateUserRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
}