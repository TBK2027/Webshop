using GamerGear.Application.DTOs.Product;
namespace GamerGear.Application.Interfaces;
public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(ProductQueryDto? query = null);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}
