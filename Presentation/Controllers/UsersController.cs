using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sigecur.Api.Application.Common.DTOs;
using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Application.Users.UseCases;

namespace Sigecur.Api.Presentation.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
[Produces("application/json")]
public sealed class UsersController(
    CreateUserUseCase createUser,
    FindAllUsersUseCase findAll,
    FindUserByIdUseCase findById,
    UpdateUserUseCase update,
    DeleteUserUseCase delete) : ControllerBase
{
    /// <summary>Crear nuevo usuario</summary>
    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto, CancellationToken ct)
    {
        var data = await createUser.ExecuteAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = data.Id },
            ApiResponse<UserResponseDto>.Ok(data, "User created successfully"));
    }

    /// <summary>Listar usuarios con paginación y filtros</summary>
    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] ListUsersQuery query, CancellationToken ct)
    {
        var result = await findAll.ExecuteAsync(query, ct);
        return Ok(result);
    }

    /// <summary>Obtener usuario por ID</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var data = await findById.ExecuteAsync(id, ct);
        return Ok(ApiResponse<UserResponseDto>.Ok(data, "User retrieved successfully"));
    }

    /// <summary>Actualizar usuario (PATCH parcial)</summary>
    [HttpPatch("{id:guid}")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto dto, CancellationToken ct)
    {
        var data = await update.ExecuteAsync(id, dto, ct);
        return Ok(ApiResponse<UserResponseDto>.Ok(data, "User updated successfully"));
    }

    /// <summary>Eliminar usuario (soft delete)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await delete.ExecuteAsync(id, ct);
        return Ok(ApiResponse<object?>.Ok("User deleted successfully"));
    }
}
