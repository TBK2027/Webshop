using GamerGear.Domain.Enums;

namespace GamerGear.Domain.Entities;

public class Order
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public int TotalPrice { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];

    private Order() { }

    public Order(int userId, IEnumerable<OrderItem> items)
    {
        var orderItems = items.ToList();
        if (userId <= 0 || orderItems.Count == 0)
            throw new ArgumentException("A rendelés nem üres és érvényes felhasználóhoz kell tartozzon.");
        UserId = userId;
        Items = orderItems;
        TotalPrice = orderItems.Sum(item => item.UnitPrice * item.Quantity);
        Status = OrderStatus.Processing;
        CreatedAt = DateTime.UtcNow;
    }

    public void ChangeStatus(OrderStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentException("Érvénytelen rendelési állapot.");
        if ((int)status != (int)Status + 1)
            throw new InvalidOperationException("A rendelés állapota csak a következő lépésre módosítható.");
        Status = status;
    }
}
