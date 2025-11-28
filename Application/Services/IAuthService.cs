using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto> LoginAsync(string email, string password);
    Task<TokenResponseDto> RegisterAsync(string email, string password, string firstName, string lastName);
    // Task<TokenResponseDto> RefreshTokenAsync(string refreshToken, string ipAddress);
    // Task<bool> RevokeTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string token);
}