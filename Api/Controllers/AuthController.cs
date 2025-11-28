using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        try
        {
			Console.WriteLine("Register result: " + dto);
            // Validate input
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email and password are required" });

            if (dto.Password != dto.PasswordConfirm)
                return BadRequest(new { message = "Passwords do not match" });

            if (dto.Password.Length < 6)
                return BadRequest(new { message = "Password must be at least 6 characters" });

            var result = await _authService.RegisterAsync(dto.Email, dto.Password, "", "");
			Console.WriteLine("Register result: " + result);
            // Set httpOnly refresh token cookie
            // SetRefreshTokenCookie(result.RefreshToken);

            return Ok(new
            {
                success = true,
                message = "Registration successful",
                accessToken = result.AccessToken,
                expiresAt = result.ExpiresAt
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email and password are required" });

            var result = await _authService.LoginAsync(dto.Email, dto.Password);

            // Set httpOnly refresh token cookie
            // SetRefreshTokenCookie(result.RefreshToken);

            return Ok(new
            {
                success = true,
                message = "Login successful",
                accessToken = result.AccessToken,
                expiresAt = result.ExpiresAt
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // [HttpPost("refresh")]
    // public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    // {
    //     try
    //     {
    //         var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

    //         if (string.IsNullOrWhiteSpace(dto.Token))
    //             return BadRequest(new { message = "Refresh token is required" });

    //         var result = await _authService.RefreshTokenAsync(dto.Token, ipAddress);

    //         // Set new httpOnly refresh token cookie
    //         SetRefreshTokenCookie(result.RefreshToken);

    //         return Ok(new
    //         {
    //             success = true,
    //             message = "Token refreshed successfully",
    //             accessToken = result.AccessToken,
    //             expiresAt = result.ExpiresAt
    //         });
    //     }
    //     catch (Exception ex)
    //     {
    //         return BadRequest(new { message = ex.Message });
    //     }
    // }

    // [HttpPost("logout")]
    // public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
    // {
    //     try
    //     {
    //         if (string.IsNullOrWhiteSpace(dto.Token))
    //             return BadRequest(new { message = "Refresh token is required" });

    //         var result = await _authService.RevokeTokenAsync(dto.Token);

    //         if (!result)
    //             return NotFound(new { message = "Token not found" });

    //         // Clear refresh token cookie
    //         Response.Cookies.Delete("refreshToken");

    //         return Ok(new
    //         {
    //             success = true,
    //             message = "Logout successful"
    //         });
    //     }
    //     catch (Exception ex)
    //     {
    //         return BadRequest(new { message = ex.Message });
    //     }
    // }

    [HttpGet("validate")]
    public async Task<IActionResult> ValidateToken()
    {
        try
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized(new { message = "Token is required" });

            var isValid = await _authService.ValidateTokenAsync(token);

            if (!isValid)
                return Unauthorized(new { message = "Invalid token" });

            var userId = HttpContext.Items["UserId"]?.ToString();

            return Ok(new
            {
                success = true,
                message = "Token is valid",
                userId = userId
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // private void SetRefreshTokenCookie(string token)
    // {
    //     var cookieOptions = new CookieOptions
    //     {
    //         HttpOnly = true,
    //         Secure = true,
    //         SameSite = SameSiteMode.Strict,
    //         Expires = DateTime.UtcNow.AddDays(7)
    //     };

    //     Response.Cookies.Append("refreshToken", token, cookieOptions);
    // }
}
