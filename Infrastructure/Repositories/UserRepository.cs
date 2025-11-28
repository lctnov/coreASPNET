using Microsoft.EntityFrameworkCore;
using Application.Data;
using Domain.Entities;
using Application.Interfaces;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) => _context = context;

    // User Operations
    public async Task<User> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(x => x.Email == email);

    public async Task<User> GetByIdAsync(Guid id) =>
        await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<User> CreateAsync(User user)
    {
        var entity = (await _context.Users.AddAsync(user)).Entity;
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> EmailExistsAsync(string email) =>
        await _context.Users.AnyAsync(x => x.Email == email);

    // RefreshToken Operations
    // public async Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken token)
    // {
    //     var entity = (await _context.RefreshTokens.AddAsync(token)).Entity;
    //     await _context.SaveChangesAsync();
    //     return entity;
    // }

    // public async Task<RefreshToken> GetRefreshTokenAsync(string token) =>
    //     await _context.RefreshTokens
    //         .Include(rt => rt.User)
    //         .FirstOrDefaultAsync(r => r.Token == token);

    // public async Task RevokeRefreshTokenAsync(RefreshToken token)
    // {
    //     token.Revoked = DateTime.UtcNow;
    //     _context.RefreshTokens.Update(token);
    //     await _context.SaveChangesAsync();
    // }
    // public async Task<bool> IsTokenRevokedAsync(string token)
    // {
    //     var refreshToken = await GetRefreshTokenAsync(token);
    //     return refreshToken == null || refreshToken.IsRevoked;
    // }
}