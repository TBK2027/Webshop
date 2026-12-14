
using GamerGear.Application.DTOs.Cart;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Repositories;

namespace GamerGear.Application.Services;

public class CartService(
    ICartRepository repository,
    IProductRepository products
) : ICartService
{
    private static CartItemDto Map(CartItem item) => new(
        item.Id,
        item.ProductId,
        item.Product.Name,
        item.Product.Category,
        item.Product.Brand,
        item.Product.Price,
        item.Product.Badge,
        item.Product.Description,
        item.Product.Image,
        item.Quantity,
        item.Product.Price * item.Quantity
    );

    public async Task<List<CartItemDto>> GetAsync(int userId)
    {
        return (await repository.GetByUserIdAsync(userId))
            .Select(Map)
            .ToList();
    }

    public async Task<List<CartItemDto>> AddAsync(
        int userId,
        AddCartItemDto input)
    {
        var product = await products.GetByIdAsync(input.ProductId);

        if (product is null)
            throw new ArgumentException("A termék nem található.");

        var existing = await repository.GetByUserAndProductIdAsync(
            userId,
            input.ProductId
        );

        if (existing is null)
        {
            await repository.AddAsync(
                new CartItem(userId, product.Id, input.Quantity)
            );
        }
        else
        {
            existing.UpdateQuantity(existing.Quantity + input.Quantity);
            await repository.UpdateAsync(existing);
        }

        return await GetAsync(userId);
    }

    public async Task<List<CartItemDto>?> UpdateQuantityAsync(
        int userId,
        int productId,
        int quantity)
    {
        var item = await repository.GetByUserAndProductIdAsync(
            userId,
            productId
        );

        if (item is null)
            return null;

        item.UpdateQuantity(quantity);
        await repository.UpdateAsync(item);

        return await GetAsync(userId);
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        var item = await repository.GetByUserAndProductIdAsync(
            userId,
            productId
        );

        if (item is null)
            return false;

        await repository.DeleteAsync(item);
        return true;
    }

    public async Task ClearAsync(int userId)
    {
        await repository.ClearAsync(userId);
    }
}
