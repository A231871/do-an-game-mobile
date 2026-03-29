using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool success, string token, UserDto? user)> Login(LoginDto loginDto);
        Task<(bool success, string message, UserDto? user)> Register(RegisterDto registerDto);
        string GenerateJwtToken(UserDto user);
    }
}