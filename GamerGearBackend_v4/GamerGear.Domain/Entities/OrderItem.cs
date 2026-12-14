namespace GamerGear.Domain.Entities;

public class OrderItem
{
    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public Order Order { get; private set; } = null!;
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    private OrderItem() { }

    public OrderItem(int productId, string productName, int unitPrice, int quantity)
    {
        if (productId <= 0 || string.IsNullOrWhiteSpace(productName) || unitPrice < 0 || quantity < 1 || quantity > 99)
            throw new ArgumentException("Érvénytelen rendelési tétel.");
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
