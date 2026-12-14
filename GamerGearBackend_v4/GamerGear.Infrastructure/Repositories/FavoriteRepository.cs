
using GamerGear.Domain.Entities;
using GamerGear.Domain.Repositories;
using GamerGear.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamerGear.Infrastructure.Repositories;

public class FavoriteRepository(AppDbContext context) : IFavoriteRepository
{
    public Task<List<Favorite>> GetByUserIdAsync(int userId) =>
        context.Favorites
            .Include(item => item.Product)
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync();

    public Task<Favorite?> GetByUserAndProductIdAsync(int userId, int productId) =>
        context.Favorites
            .FirstOrDefaultAsync(item =>
                item.UserId == userId &&
                item.ProductId == productId);

    public async Task AddAsync(Favorite favorite)
    {
        context.Favorites.Add(favorite);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Favorite favorite)
    {
        context.Favorites.Remove(favorite);
        await context.SaveChangesAsync();
    }
}
