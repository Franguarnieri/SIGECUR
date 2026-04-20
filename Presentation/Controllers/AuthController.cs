using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sigecur.Api.Application.Auth.DTOs;
using Sigecur.Api.Application.Auth.UseCases;
using Sigecur.Api.Application.Common.DTOs;
using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Presentation.Extensions;

namespace Sigecur.Api.Presentation.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public sealed class AuthController(
    LoginUseCase loginUseCase,
    RegisterUseCase registerUseCase,
    RefreshTokenUseCase refreshTokenUseCase,
    LogoutUseCase logoutUseCase,
    GetMeUseCase getMeUseCase) : ControllerBase
{
    /// <summary>Registrar nuevo usuario</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct)
    {
        var data = await registerUseCase.ExecuteAsync(dto, ct);
        return CreatedAtAction(nameof(GetMe), null, ApiResponse<AuthResponseDto>.Ok(data, "Registration successful"));
    }

    /// <summary>Iniciar sesión</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var data = await loginUseCase.ExecuteAsync(dto, ct);
        return Ok(ApiResponse<AuthResponseDto>.Ok(data, "Login successful"));
    }

    /// <summary>Renovar access token usando refresh token</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TokensDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto, CancellationToken ct)
    {
        var data = await refreshTokenUseCase.ExecuteAsync(dto.RefreshToken, ct);
        return Ok(ApiResponse<TokensDto>.Ok(data, "Token refreshed successfully"));
    }

    /// <summary>Cerrar sesión (revoca el refresh token)</summary>
    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto, CancellationToken ct)
    {
        await logoutUseCase.ExecuteAsync(dto.RefreshToken, ct);
        return Ok(ApiResponse<object?>.Ok("Logged out successfully"));
    }

    /// <summary>Cerrar todas las sesiones activas</summary>
    [HttpPost("logout-all")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LogoutAll(CancellationToken ct)
    {
        await logoutUseCase.ExecuteGlobalAsync(User.GetUserId(), ct);
        return Ok(ApiResponse<object?>.Ok("All sessions terminated successfully"));
    }

    /// <summary>Obtener perfil del usuario autenticado</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var data = await getMeUseCase.ExecuteAsync(User.GetUserId(), ct);
        return Ok(ApiResponse<UserResponseDto>.Ok(data, "Profile retrieved successfully"));
    }
}
