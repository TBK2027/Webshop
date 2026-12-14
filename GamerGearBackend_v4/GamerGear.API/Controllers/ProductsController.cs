using GamerGear.Application.DTOs.Product;
using GamerGear.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GamerGear.API.Controllers;
[ApiController]
[Route("api/products")]
public class ProductsController(IProductService service) : ControllerBase
{
    // A webshop termékeit bejelentkezés nélkül is böngészni lehet.
    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] ProductQueryDto query) =>
        Ok(await service.GetAllAsync(query));

    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var dto = await service.GetByIdAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost, Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto input)
    {
        var dto = await service.CreateAsync(input);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto input)
    {
        var dto = await service.UpdateAsync(id, input);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Delete(int id) => await service.DeleteAsync(id) ? NoContent() : NotFound();
}
