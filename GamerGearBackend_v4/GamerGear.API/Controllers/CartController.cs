
using System.Security.Claims;
using GamerGear.Application.DTOs.Cart;
using GamerGear.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GamerGear.API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController(ICartService service) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<List<CartItemDto>>> Get()
    {
        return Ok(await service.GetAsync(CurrentUserId));
    }

    [HttpPost]
    public async Task<ActionResult<List<CartItemDto>>> Add(AddCartItemDto input)
    {
        return Ok(await service.AddAsync(CurrentUserId, input));
    }

    [HttpPut("{productId:int}")]
    public async Task<ActionResult<List<CartItemDto>>> Update(
        int productId,
        UpdateCartItemDto input)
    {
        var result = await service.UpdateQuantityAsync(
            CurrentUserId,
            productId,
            input.Quantity
        );

        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Remove(int productId)
    {
        return await service.RemoveAsync(CurrentUserId, productId)
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        await service.ClearAsync(CurrentUserId);
        return NoContent();
    }
}
