
using GamerGear.Domain.Entities;

namespace GamerGear.Domain.Repositories;

public interface ICartRepository
{
    Task<List<CartItem>> GetByUserIdAsync(int userId);
    Task<CartItem?> GetByUserAndProductIdAsync(int userId, int productId);
    Task AddAsync(CartItem item);
    Task UpdateAsync(CartItem item);
    Task DeleteAsync(CartItem item);
    Task ClearAsync(int userId);
}
