using GamerGear.Application.DTOs.Product;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Exceptions;
using GamerGear.Domain.Repositories;
namespace GamerGear.Application.Services;

public class ProductService(IProductRepository repository) : IProductService
{
    private static ProductDto Map(Product p) =>
        new(p.Id, p.Name, p.Category, p.Brand, p.Price, p.Badge, p.Description, p.Image, p.CreatedAt);

    public async Task<List<ProductDto>> GetAllAsync(ProductQueryDto? query = null)
    {
        var filter = query is null ? null
            : new ProductFilter(query.Search?.Trim(), query.Category?.Trim(), query.Brand?.Trim(),
                query.MinPrice, query.MaxPrice, query.Sort);
        return (await repository.GetAllAsync(filter)).Select(Map).ToList();
    }
    public async Task<ProductDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } p ? Map(p) : null;

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var entity = new Product(dto.Name, dto.Category, dto.Brand, dto.Price, dto.Badge, dto.Description, dto.Image);
        if (await repository.GetByNameAsync(entity.Name) is not null)
            throw new ConflictException("Ilyen nevű termék már létezik.");
        await repository.AddAsync(entity);
        return Map(entity);
    }
    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity is null) return null;
        var existing = await repository.GetByNameAsync(dto.Name.Trim());
        if (existing is not null && existing.Id != id) throw new ConflictException("Ilyen nevű termék már létezik.");
        entity.Update(dto.Name, dto.Category, dto.Brand, dto.Price, dto.Badge, dto.Description, dto.Image);
        await repository.UpdateAsync(entity);
        return Map(entity);
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity is null) return false;
        await repository.DeleteAsync(entity);
        return true;
    }
}
