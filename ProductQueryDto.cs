namespace GamerGear.Application.DTOs.Product;
// Szűrés: ?search=&category=&brand=&minPrice=&maxPrice=&sort=price-asc|price-desc|name-asc
public class ProductQueryDto
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public string? Sort { get; set; }
}
