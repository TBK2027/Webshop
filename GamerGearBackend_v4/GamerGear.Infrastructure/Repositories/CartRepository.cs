
using GamerGear.Domain.Entities;
using GamerGear.Domain.Repositories;
using GamerGear.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamerGear.Infrastructure.Repositories;

public class CartRepository(AppDbContext context) : ICartRepository
{
    public Task<List<CartItem>> GetByUserIdAsync(int userId) =>
        context.CartItems
            .Include(item => item.Product)
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.CreatedAt)
            .ToListAsync();

    public Task<CartItem?> GetByUserAndProductIdAsync(int userId, int productId) =>
        context.CartItems
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item =>
                item.UserId == userId &&
                item.ProductId == productId);

    public async Task AddAsync(CartItem item)
    {
        context.CartItems.Add(item);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CartItem item)
    {
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(CartItem item)
    {
        context.CartItems.Remove(item);
        await context.SaveChangesAsync();
    }

    public async Task ClearAsync(int userId)
    {
        var items = await context.CartItems
            .Where(item => item.UserId == userId)
            .ToListAsync();

        context.CartItems.RemoveRange(items);
        await context.SaveChangesAsync();
    }
}
