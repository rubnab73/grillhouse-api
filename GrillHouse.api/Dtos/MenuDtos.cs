using System.ComponentModel.DataAnnotations;

namespace GrillHouse.Api.Dtos;

public record CategorySummaryDto(int Id, string Name, int DisplayOrder, int AvailableDishes);

public record DishDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int PrepMinutes,
    string SpiceLevel,
    string? ImageUrl,
    bool IsAvailable,
    string Category);

public record DishQueryParams(
    int? CategoryId,
    string? Search,
    string? Spice,
    decimal? MaxPrice,
    bool AvailableOnly = false,
    string? SortBy = null,
    int Page = 1,
    int PageSize = 15);

public record PaginatedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public record SaveDishDto(
    [Required, MaxLength(120)] string Name,
    [Required, MaxLength(500)] string Description,
    [Range(0.50, 5000)] decimal Price,
    [Range(1, 180)] int PrepMinutes,
    [Required] string SpiceLevel,
    [MaxLength(500)] string? ImageUrl,
    bool IsAvailable,
    [Required] int CategoryId);

public record DishAvailabilityDto(bool IsAvailable);

public record DishAvailabilityResultDto(int Id, string Name, bool IsAvailable);

public record DeleteDishResultDto(bool Deleted, bool Archived, string? Message = null);