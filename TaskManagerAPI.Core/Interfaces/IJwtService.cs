using TaskManagerAPI.Core.Entities;
namespace TaskManagerAPI.Core.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Guid? ValidateRefreshToken(string token);
}