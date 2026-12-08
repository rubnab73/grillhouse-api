using System.ComponentModel.DataAnnotations;

namespace GrillHouse.Api.Dtos;

public record CheckoutRequestDto(
    [Required, MinLength(10), MaxLength(300)] string DeliveryAddress);

public record OrderItemDto(
    int DishId,
    string DishName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public record OrderDetailsDto(
    int Id,
    string OrderNumber,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    string Stage,
    string DeliveryAddress,
    decimal Subtotal,
    decimal DeliveryFee,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items);

public record UpdateOrderStageDto([Required] string Stage);

public record OrderStageUpdatedDto(int Id, string OrderNumber, string Stage, DateTime UpdatedAtUtc);