using GrillHouse.Api.Common;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Extensions;
using GrillHouse.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrillHouse.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(OrderService orders) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDetailsDto>> PlaceOrder(CheckoutRequestDto dto)
    {
        var result = await orders.CheckoutAsync(User.GetUserId(), dto);
        if (!result.IsSuccess)
            return this.ToActionResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDetailsDto>>> GetMyOrders() =>
        Ok(await orders.GetMyOrdersAsync(User.GetUserId()));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetailsDto>> GetById(int id)
    {
        var order = await orders.GetOrderByIdAsync(id, User.GetUserId());
        return order is null
            ? Problem(detail: $"Order #{id} was not found.", statusCode: StatusCodes.Status404NotFound)
            : Ok(order);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderDetailsDto>> Cancel(int id) =>
        this.ToActionResult(await orders.CancelOrderAsync(id, User.GetUserId()));
}