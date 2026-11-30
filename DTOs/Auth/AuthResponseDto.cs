// DTOs/Auth/AuthDtos.cs
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs.Auth;

public record UserDto(
    uint Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool Status
);

public record AuthResponseDto(UserDto User, string Token);