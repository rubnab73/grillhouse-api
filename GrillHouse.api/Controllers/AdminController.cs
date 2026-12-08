using GrillHouse.Api.Common;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrillHouse.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(AdminService admin) : ControllerBase
{
    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<OrderDetailsDto>>> ListOrders([FromQuery] string? stage) =>
        this.ToActionResult(await admin.GetOrdersAsync(stage));

    [HttpPatch("orders/{id:int}/stage")]
    public async Task<ActionResult<OrderStageUpdatedDto>> AdvanceStage(int id, UpdateOrderStageDto dto) =>
        this.ToActionResult(await admin.AdvanceOrderStageAsync(id, dto));

    [HttpPost("dishes")]
    public async Task<ActionResult<DishDto>> CreateDish(SaveDishDto dto)
    {
        var result = await admin.CreateDishAsync(dto);
        if (!result.IsSuccess)
            return this.ToActionResult(result);

        return Created($"/api/dishes/{result.Value!.Id}", result.Value);
    }

    [HttpPut("dishes/{id:int}")]
    public async Task<ActionResult<DishDto>> UpdateDish(int id, SaveDishDto dto) =>
        this.ToActionResult(await admin.UpdateDishAsync(id, dto));

    [HttpPatch("dishes/{id:int}/availability")]
    public async Task<ActionResult<DishAvailabilityResultDto>> ToggleAvailability(int id, DishAvailabilityDto dto) =>
        this.ToActionResult(await admin.SetDishAvailabilityAsync(id, dto.IsAvailable));

    [HttpDelete("dishes/{id:int}")]
    public async Task<ActionResult<DeleteDishResultDto>> DeleteDish(int id)
    {
        var result = await admin.DeleteDishAsync(id);
        if (!result.IsSuccess)
            return this.ToActionResult(result);

        return result.Value!.Deleted ? NoContent() : Ok(result.Value);
    }
}