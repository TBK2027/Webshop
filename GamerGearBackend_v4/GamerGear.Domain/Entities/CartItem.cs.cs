
namespace GamerGear.Domain.Entities;

public class CartItem
{
    public int Id { get; private set; }

    public int UserId { get; private set; }
    public User User { get; private set; } = null!;

    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;

    public int Quantity { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private CartItem() { }

    public CartItem(int userId, int productId, int quantity = 1)
    {
        if (userId <= 0 || productId <= 0)
            throw new ArgumentException("Érvénytelen felhasználó vagy termék.");

        UserId = userId;
        ProductId = productId;
        UpdateQuantity(quantity);
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity < 1 || quantity > 99)
            throw new ArgumentException("A mennyiség 1 és 99 között lehet.");

        Quantity = quantity;
    }
}
