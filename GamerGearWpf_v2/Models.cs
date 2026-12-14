using System.Text.Json.Serialization;

namespace GamerGearWpf;

public class AuthResponse
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "GUEST";
}
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public int Price { get; set; }
    public string Badge { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
public class UserInfo
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
public class OrderInfo
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Processing";
    public int TotalPrice { get; set; }
    public List<OrderItemInfo> Items { get; set; } = [];
}
public class OrderItemInfo
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int UnitPrice { get; set; }
    public int Quantity { get; set; }
}
public class CartLine
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; } = 1;
    public int Subtotal => Product.Price * Quantity;
}

public class CartItemInfo
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public int Price { get; set; }
    public string Badge { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
    public int Quantity { get; set; }
    public int LineTotal { get; set; }
}

public class FavoriteInfo
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public int Price { get; set; }
    public string Badge { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
