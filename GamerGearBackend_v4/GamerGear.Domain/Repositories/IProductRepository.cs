using GamerGear.Domain.Entities;
namespace GamerGear.Domain.Repositories;
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(ProductFilter? filter = null);
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetByNameAsync(string name);
    Task<int> CountAsync();
    Task AddAsync(Product entity);
    Task UpdateAsync(Product entity);
    Task DeleteAsync(Product entity);
}
