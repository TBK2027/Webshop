using System.Security.Claims;
using GamerGear.Application.DTOs.Order;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GamerGear.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(IOrderService service) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue("sub")!);

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto input)
    {
        var order = await service.CreateAsync(CurrentUserId, input);
        return CreatedAtAction(nameof(GetMine), new { }, order);
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<OrderDto>>> GetMine() =>
        Ok(await service.GetMyOrdersAsync(CurrentUserId));

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<List<OrderDto>>> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<OrderDto>> ChangeStatus(int id, UpdateOrderStatusDto input)
    {
        if (!Enum.IsDefined(input.Status)) return BadRequest("Érvénytelen rendelési állapot.");
        var order = await service.ChangeStatusAsync(id, input.Status);
        return order is null ? NotFound() : Ok(order);
    }
}
