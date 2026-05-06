namespace Sigecur.Api.Application.Common.DTOs;

// ============================================================
// Formato estándar de respuesta de la API.
// Todos los endpoints devuelven uno de estos dos tipos.
// ============================================================

public sealed class ApiResponse<T>
{
    public bool Success { get; init; } = true;
    public required string Message { get; init; }
    public T? Data { get; init; }
    public PaginationMeta? Meta { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Request processed successfully", PaginationMeta? meta = null)
        => new() { Message = message, Data = data, Meta = meta };

    public static ApiResponse<object?> Ok(string message = "Request processed successfully")
        => new ApiResponse<object?> { Message = message, Data = null };
}

public sealed class ApiErrorResponse
{
    public bool Success { get; init; } = false;
    public required string Message { get; init; }
    public required string ErrorCode { get; init; }
    public object? Details { get; init; }
    public required string Timestamp { get; init; }
    public required string Path { get; init; }
}

public sealed class PaginationMeta
{
    public int Total { get; init; }
    public int Page { get; init; }
    public int Limit { get; init; }
    public int TotalPages { get; init; }
    public bool HasNextPage { get; init; }
    public bool HasPrevPage { get; init; }

    public static PaginationMeta Build(int total, int page, int limit)
    {
        var totalPages = (int)Math.Ceiling((double)total / limit);
        return new PaginationMeta
        {
            Total = total,
            Page = page,
            Limit = limit,
            TotalPages = totalPages,
            HasNextPage = page < totalPages,
            HasPrevPage = page > 1
        };
    }
}
