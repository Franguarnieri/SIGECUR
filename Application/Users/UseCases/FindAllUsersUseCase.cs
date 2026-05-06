using Sigecur.Api.Application.Common.DTOs;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Application.Users.Mappers;

namespace Sigecur.Api.Application.Users.UseCases;

public sealed class FindAllUsersUseCase(IUserRepository userRepository)
{
    public async Task<ApiResponse<IEnumerable<UserResponseDto>>> ExecuteAsync(
        ListUsersQuery query, CancellationToken ct = default)
    {
        var (users, total) = await userRepository.FindAllAsync(new(
            query.Page,
            query.Limit,
            query.SortBy,
            query.SortOrder,
            query.Search,
            query.IsActive
        ), ct);

        var data = users.Select(UserMapper.ToResponseDto);
        var meta = PaginationMeta.Build(total, query.Page, query.Limit);

        return new ApiResponse<IEnumerable<UserResponseDto>>
        {
            Message = "Users retrieved successfully",
            Data = data,
            Meta = meta
        };
    }
}
