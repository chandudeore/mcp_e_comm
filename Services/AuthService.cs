// Services/AuthService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EcommerceApi.DTOs.Auth;
using EcommerceApi.Entities;
using EcommerceApi.Middlewares;
using EcommerceApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace EcommerceApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(IUserRepository users, IConfiguration config)
    {
        _users = users;
        _config = config;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        if (await _users.FindByEmailAsync(dto.Email) is not null)
            throw new AppException("Please try another email", 409);

        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.Trim(),
            Role = "customer",
            Status = true
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        var created = await _users.CreateAsync(user);
        return ToAuthResponse(created);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);
        if (user is null || !user.Status)
            throw new AppException("Invalid email or password", 401);

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new AppException("Invalid email or password", 401);

        return ToAuthResponse(user);
    }

    private AuthResponseDto ToAuthResponse(User user)
    {
        var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing");
        var issuer = _config["Jwt:Issuer"];
        var audience = _config["Jwt:Audience"];
        var days = int.TryParse(_config["Jwt:ExpiresInDays"], out var d) ? d : 7;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(days),
            signingCredentials: creds
        );

        return new AuthResponseDto(
            new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.Role, user.Status),
            new JwtSecurityTokenHandler().WriteToken(token)
        );
    }
}