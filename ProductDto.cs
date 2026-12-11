namespace GamerGear.Application.DTOs.Product;
public record ProductDto(int Id, string Name, string Category, string Brand, int Price,
    string Badge, string Description, string Image, DateTime CreatedAt);
