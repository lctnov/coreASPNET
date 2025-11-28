using Domain.Entities;

namespace Application.Interfaces;

public interface IUserRepository
{
    // User Operations
    Task<User> GetByEmailAsync(string email);
    Task<User> GetByIdAsync(Guid id);
    Task<User> CreateAsync(User user);
    Task<bool> EmailExistsAsync(string email);
    
    // RefreshToken Operations
    // Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken token);
    // Task<RefreshToken> GetRefreshTokenAsync(string token);
    // Task RevokeRefreshTokenAsync(RefreshToken token);
    // Task<bool> IsTokenRevokedAsync(string token);
}
