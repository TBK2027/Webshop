using GamerGear.Domain.Entities;
using GamerGear.Domain.Exceptions;
using GamerGear.Domain.Repositories;
using GamerGear.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
namespace GamerGear.Infrastructure.Repositories;
public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> GetAllAsync(ProductFilter? filter = null)
    {
        IQueryable<Product> query = context.Products.AsNoTracking();
        if (filter is not null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var s = filter.Search;
                query = query.Where(p => p.Name.Contains(s) || p.Brand.Contains(s) || p.Category.Contains(s));
            }
            if (!string.IsNullOrWhiteSpace(filter.Category)) query = query.Where(p => p.Category == filter.Category);
            if (!string.IsNullOrWhiteSpace(filter.Brand)) query = query.Where(p => p.Brand == filter.Brand);
            if (filter.MinPrice is { } min) query = query.Where(p => p.Price >= min);
            if (filter.MaxPrice is { } max) query = query.Where(p => p.Price <= max);
        }
        query = filter?.Sort switch
        {
            "price-asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price-desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "name-asc" => query.OrderBy(p => p.Name).ThenBy(p => p.Id),
            _ => query.OrderBy(p => p.Id)
        };
        return await query.ToListAsync();
    }
    public Task<Product?> GetByIdAsync(int id) => context.Products.FirstOrDefaultAsync(e => e.Id == id);
    public Task<Product?> GetByNameAsync(string name) => context.Products.FirstOrDefaultAsync(e => e.Name == name);
    public Task<int> CountAsync() => context.Products.CountAsync();
    public async Task AddAsync(Product entity) { context.Products.Add(entity); await SaveAsync(); }
    public async Task UpdateAsync(Product entity) { context.Products.Update(entity); await SaveAsync(); }
    public async Task DeleteAsync(Product entity) { context.Products.Remove(entity); await SaveAsync(); }
    private async Task SaveAsync()
    {
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { throw new ConflictException("Az adat időközben megváltozott vagy törlődött."); }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        { throw new ConflictException("Az egyedi érték már foglalt."); }
    }
}
