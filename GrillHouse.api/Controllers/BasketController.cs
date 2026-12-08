using GrillHouse.Api.Common;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Extensions;
using GrillHouse.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrillHouse.Api.Controllers;

[ApiController]
[Route("api/basket")]
[Authorize]
public class BasketController(BasketService basket) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<BasketDto>> Get() =>
        Ok(await basket.GetAsync(User.GetUserId()));

    [HttpPost("items")]
    public async Task<ActionResult<BasketDto>> AddItem(AddBasketItemDto dto) =>
        this.ToActionResult(await basket.AddItemAsync(User.GetUserId(), dto));

    [HttpPatch("items/{dishId:int}")]
    public async Task<ActionResult<BasketDto>> UpdateItem(int dishId, UpdateBasketItemDto dto) =>
        this.ToActionResult(await basket.UpdateItemAsync(User.GetUserId(), dishId, dto));

    [HttpDelete("items/{dishId:int}")]
    public async Task<ActionResult<BasketDto>> RemoveItem(int dishId) =>
        this.ToActionResult(await basket.RemoveItemAsync(User.GetUserId(), dishId));

    [HttpDelete]
    public async Task<ActionResult<BasketDto>> Clear() =>
        Ok(await basket.ClearAsync(User.GetUserId()));
}