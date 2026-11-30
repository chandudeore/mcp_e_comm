// Controllers/V1/AuthController.cs
using Asp.Versioning;
using EcommerceApi.Common;
using EcommerceApi.DTOs.Auth;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.V1;

//[ApiController]
//[ApiVersion("1.0")]
//[Route("api/v{version:apiVersion}/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _auth.RegisterAsync(dto);
        return StatusCode(201, ApiResponse<AuthResponseDto>.Ok(result, "User registered successfully"));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful"));
    }
}