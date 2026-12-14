
namespace GamerGear.Domain.Entities;

public class Favorite
{
    public int Id { get; private set; }

    public int UserId { get; private set; }
    public User User { get; private set; } = null!;

    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    public DateTime CreatedAt { get; private set; }

    private Favorite() { }

    public Favorite(int userId, int productId)
    {
        if (userId <= 0 || productId <= 0)
            throw new ArgumentException("Érvénytelen felhasználó vagy termék.");

        UserId = userId;
        ProductId = productId;
        CreatedAt = DateTime.UtcNow;
    }
}
