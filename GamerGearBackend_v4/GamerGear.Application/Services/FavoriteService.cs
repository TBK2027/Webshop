
using GamerGear.Application.DTOs.Favorite;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Repositories;

namespace GamerGear.Application.Services;

public class FavoriteService(
    IFavoriteRepository repository,
    IProductRepository products
) : IFavoriteService
{
    private static FavoriteDto Map(Favorite item) => new(
        item.Id,
        item.ProductId,
        item.Product.Name,
        item.Product.Category,
        item.Product.Brand,
        item.Product.Price,
        item.Product.Badge,
        item.Product.Description,
        item.Product.Image,
        item.CreatedAt
    );

    public async Task<List<FavoriteDto>> GetAsync(int userId)
    {
        return (await repository.GetByUserIdAsync(userId))
            .Select(Map)
            .ToList();
    }

    public async Task<List<FavoriteDto>?> AddAsync(
        int userId,
        int productId)
    {
        var product = await products.GetByIdAsync(productId);

        if (product is null)
            throw new ArgumentException("A termék nem található.");

        var existing = await repository.GetByUserAndProductIdAsync(
            userId,
            productId
        );

        if (existing is null)
        {
            await repository.AddAsync(
                new Favorite(userId, productId)
            );
        }

        return await GetAsync(userId);
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        var favorite = await repository.GetByUserAndProductIdAsync(
            userId,
            productId
        );

        if (favorite is null)
            return false;

        await repository.DeleteAsync(favorite);
        return true;
    }
}
