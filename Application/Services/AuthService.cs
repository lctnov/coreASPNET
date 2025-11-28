using BCrypt.Net;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;

    public AuthService(IUserRepository repo) => _repo = repo;

    public async Task<TokenResponseDto> RegisterAsync(string email, string password, string firstName, string lastName)
    {
        // Check if email already exists
        if (await _repo.EmailExistsAsync(email))
            throw new Exception("Email already registered");

        // Hash password
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        // Create new user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = hash,
            CreatedAt = DateTime.UtcNow
        };

        // Save to database
        var createdUser = await _repo.CreateAsync(user);

        // Generate tokens
        var accessToken = GenerateJwtToken(createdUser);
        // var refreshToken = GenerateRefreshToken();

        // Save refresh token
        // var refreshTokenEntity = new RefreshToken
        // {
        //     Id = Guid.NewGuid(),
        //     Token = refreshToken,
        //     Expires = DateTime.UtcNow.AddDays(7),
        //     Created = DateTime.UtcNow,
        //     CreatedByIp = "127.0.0.1",
        //     UserId = createdUser.Id
        // };

        // await _repo.CreateRefreshTokenAsync(refreshTokenEntity);

        return new TokenResponseDto
        {
            AccessToken = accessToken,
            // RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    public async Task<TokenResponseDto> LoginAsync(string email, string password)
    {
        var user = await _repo.GetByEmailAsync(email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new Exception("Invalid email or password");

        var accessToken = GenerateJwtToken(user);
        // var refreshToken = GenerateRefreshToken();

        // var refreshTokenEntity = new RefreshToken
        // {
        //     Id = Guid.NewGuid(),
        //     Token = refreshToken,
        //     Expires = DateTime.UtcNow.AddDays(7),
        //     Created = DateTime.UtcNow,
        //     CreatedByIp = "127.0.0.1",
        //     UserId = user.Id
        // };

        // await _repo.CreateRefreshTokenAsync(refreshTokenEntity);

        return new TokenResponseDto
        {
            AccessToken = accessToken,
            // RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    // public async Task<TokenResponseDto> RefreshTokenAsync(string refreshToken, string ipAddress)
    // {
    //     var token = await _repo.GetRefreshTokenAsync(refreshToken);
        
    //     if (token == null || token.IsExpired || token.IsRevoked)
    //         throw new Exception("Invalid or expired refresh token");

    //     var user = token.User;
    //     var newAccessToken = GenerateJwtToken(user);
    //     var newRefreshToken = GenerateRefreshToken();

    //     // Revoke old token
    //     await _repo.RevokeRefreshTokenAsync(token);

    //     // Create new refresh token
    //     var newTokenEntity = new RefreshToken
    //     {
    //         Id = Guid.NewGuid(),
    //         Token = newRefreshToken,
    //         Expires = DateTime.UtcNow.AddDays(7),
    //         Created = DateTime.UtcNow,
    //         CreatedByIp = ipAddress,
    //         UserId = user.Id
    //     };

    //     await _repo.CreateRefreshTokenAsync(newTokenEntity);

    //     return new TokenResponseDto
    //     {
    //         AccessToken = newAccessToken,
    //         RefreshToken = newRefreshToken,
    //         ExpiresAt = DateTime.UtcNow.AddHours(1)
    //     };
    // }

    // public async Task<bool> RevokeTokenAsync(string refreshToken)
    // {
    //     var token = await _repo.GetRefreshTokenAsync(refreshToken);
    //     if (token == null) return false;

    //     await _repo.RevokeRefreshTokenAsync(token);
    //     return true;
    // }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var key = Encoding.ASCII.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET") ?? "LCT24H_6d73d681ed87961b07e4469f3a20f7e5");
            var tokenHandler = new JwtSecurityTokenHandler();

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return validatedToken != null;
        }
        catch
        {
            return false;
        }
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET") ?? "LCT24H_6d73d681ed87961b07e4469f3a20f7e5");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("id", user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    // private string GenerateRefreshToken()
    // {
    //     var random = new byte[64];
    //     using (var rng = RandomNumberGenerator.Create())
    //     {
    //         rng.GetBytes(random);
    //         return Convert.ToBase64String(random);
    //     }
    // }
}
