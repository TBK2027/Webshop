
using GamerGear.Application.DTOs.Cart;

namespace GamerGear.Application.Interfaces;

public interface ICartService
{
    Task<List<CartItemDto>> GetAsync(int userId);
    Task<List<CartItemDto>> AddAsync(int userId, AddCartItemDto input);
    Task<List<CartItemDto>?> UpdateQuantityAsync(int userId, int productId, int quantity);
    Task<bool> RemoveAsync(int userId, int productId);
    Task ClearAsync(int userId);
}
