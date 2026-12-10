using Microsoft.AspNetCore.Identity;
using TodoList.Api.DTOs;

namespace TodoList.Api.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegisterDto dto);
        Task<(string Token, string RefreshToken, string Email)?> LoginAsync(LoginDto dto);
        Task<(string Token, string RefreshToken)?> RefreshTokenAsync(TokenDto dto);
    }
}
