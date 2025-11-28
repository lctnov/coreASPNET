using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Shared.Helpers;

namespace Api.Middleware;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;

    public JwtMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        
        if (!string.IsNullOrWhiteSpace(token) && JwtHelper.ValidateToken(token))
        {
            var principal = JwtHelper.GetPrincipalFromToken(token);
            if (principal != null)
            {
                context.User = principal;
                context.Items["UserId"] = principal.FindFirst("id")?.Value;
                context.Items["Email"] = principal.FindFirst(ClaimTypes.Email)?.Value;
            }
        }

        await _next(context);
    }
}