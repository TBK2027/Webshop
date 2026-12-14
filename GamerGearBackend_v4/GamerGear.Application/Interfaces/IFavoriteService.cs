
using GamerGear.Application.DTOs.Favorite;

namespace GamerGear.Application.Interfaces;

public interface IFavoriteService
{
    Task<List<FavoriteDto>> GetAsync(int userId);
    Task<List<FavoriteDto>?> AddAsync(int userId, int productId);
    Task<bool> RemoveAsync(int userId, int productId);
}
