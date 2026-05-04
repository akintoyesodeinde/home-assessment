using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProductsApi.Application.DTOs;

namespace ProductsApi.Api.Controllers;

/// <summary>
/// Authentication controller for issuing JWT tokens.
/// This is a simplified auth endpoint for demo/test purposes.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IConfiguration configuration, ILogger<AuthController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Generate a JWT token using demo credentials.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <returns>JWT token and expiry.</returns>
    [HttpPost("token")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public IActionResult GenerateToken([FromBody] LoginRequest request)
    {
        // Validate demo credentials from configuration
        var validUsername = _configuration["Auth:Username"];
        var validPassword = _configuration["Auth:Password"];

        if (request.Username != validUsername || request.Password != validPassword)
        {
            _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
            return Unauthorized(ApiResponse<object>.FailResponse("Invalid username or password."));
        }

        var token = GenerateJwtToken(request.Username);

        _logger.LogInformation("Token generated for user: {Username}", request.Username);

        var response = new LoginResponse
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(
                double.Parse(_configuration["Jwt:ExpiryInHours"] ?? "1"))
        };

        return Ok(ApiResponse<LoginResponse>.SuccessResponse(response, "Token generated successfully."));
    }

    private string GenerateJwtToken(string username)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "User"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var expiryHours = double.Parse(_configuration["Jwt:ExpiryInHours"] ?? "1");

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiryHours),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
