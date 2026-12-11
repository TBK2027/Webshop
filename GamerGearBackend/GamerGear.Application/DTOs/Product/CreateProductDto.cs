using System.ComponentModel.DataAnnotations;
namespace GamerGear.Application.DTOs.Product;
public class CreateProductDto
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(50)] public string Category { get; set; } = string.Empty;
    [Required, StringLength(50)] public string Brand { get; set; } = string.Empty;
    [Range(0, int.MaxValue)] public int Price { get; set; }
    [StringLength(30)] public string? Badge { get; set; }
    [StringLength(500)] public string? Description { get; set; }
    [StringLength(1000)] public string? Image { get; set; }
}
