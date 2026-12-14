
using GamerGear.Domain.Entities;

namespace GamerGear.Domain.Repositories;

public interface IFavoriteRepository
{
    Task<List<Favorite>> GetByUserIdAsync(int userId);
    Task<Favorite?> GetByUserAndProductIdAsync(int userId, int productId);
    Task AddAsync(Favorite favorite);
    Task DeleteAsync(Favorite favorite);
}
