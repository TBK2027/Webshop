
namespace GamerGear.Application.DTOs.Favorite;

public record FavoriteDto(
    int Id,
    int ProductId,
    string Name,
    string Category,
    string Brand,
    int Price,
    string Badge,
    string Description,
    string Image,
    DateTime CreatedAt
);
