
using System.ComponentModel.DataAnnotations;

namespace GamerGear.Application.DTOs.Cart;

public record CartItemDto(
    int Id,
    int ProductId,
    string Name,
    string Category,
    string Brand,
    int Price,
    string Badge,
    string Description,
    string Image,
    int Quantity,
    int LineTotal
);

public class AddCartItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 99)]
    public int Quantity { get; set; }
}
