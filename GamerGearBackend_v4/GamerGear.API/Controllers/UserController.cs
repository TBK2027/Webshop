using GamerGear.Application.DTOs.User;
using GamerGear.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GamerGear.API.Controllers;
[ApiController]
[Route("api/user")]
[Authorize(Roles = "ADMIN")]
public class UserController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var dto = await service.GetByIdAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPut("{id:int}/role")]
    public async Task<ActionResult<UserDto>> ChangeRole(int id, UpdateUserRoleDto input)
    {
        var dto = await service.ChangeRoleAsync(id, input.Role!.Value);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var currentUserId)) return Unauthorized();
        return await service.DeleteAsync(id, currentUserId) ? NoContent() : NotFound();
    }
}
