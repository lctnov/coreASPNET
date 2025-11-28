namespace Application.DTOs;

public class LoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class RegisterDto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string PasswordConfirm { get; set; }
}

// public class RefreshTokenDto
// {
//     public string Token { get; set; }
// }

public class AuthResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string AccessToken { get; set; }
    // public string RefreshToken { get; set; }
    public DateTime ExpiresIn { get; set; }
}

public class TokenResponseDto
{
    public string AccessToken { get; set; }
    // public string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
}
