
using System.Security.Claims;
using GamerGear.Application.DTOs.Favorite;
using GamerGear.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GamerGear.API.Controllers;

[ApiController]
[Route("api/favorites")]
[Authorize]
public class FavoritesController(IFavoriteService service) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<List<FavoriteDto>>> Get()
    {
        return Ok(await service.GetAsync(CurrentUserId));
    }

    [HttpPost("{productId:int}")]
    public async Task<ActionResult<List<FavoriteDto>>> Add(int productId)
    {
        var result = await service.AddAsync(CurrentUserId, productId);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Remove(int productId)
    {
        return await service.RemoveAsync(CurrentUserId, productId)
            ? NoContent()
            : NotFound();
    }
}
