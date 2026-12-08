using System.ComponentModel.DataAnnotations;

namespace GrillHouse.Api.Dtos;

public record AddBasketItemDto(
    [Required] int DishId,
    [Range(1, 25)] int Quantity = 1,
    [MaxLength(200)] string? Notes = null);

public record UpdateBasketItemDto(
    [Range(1, 25)] int Quantity,
    [MaxLength(200)] string? Notes = null);

public record BasketLineDto(
    int DishId,
    string DishName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    string? Notes,
    bool IsAvailable);

public record BasketDto(
    IReadOnlyList<BasketLineDto> Items,
    int TotalQuantity,
    decimal Subtotal,
    decimal EstimatedDeliveryFee,
    decimal FreeDeliveryThreshold);