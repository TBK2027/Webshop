namespace GamerGear.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Brand { get; private set; } = string.Empty;
    public int Price { get; private set; }
    public string Badge { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Image { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Product() { } // EF Core
    public Product(string name, string category, string brand, int price,
        string? badge, string? description, string? image)
    {
        Update(name, category, brand, price, badge, description, image);
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string category, string brand, int price,
        string? badge, string? description, string? image)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            throw new ArgumentException("Érvénytelen terméknév.");
        if (string.IsNullOrWhiteSpace(category) || category.Trim().Length > 50)
            throw new ArgumentException("Érvénytelen kategória.");
        if (string.IsNullOrWhiteSpace(brand) || brand.Trim().Length > 50)
            throw new ArgumentException("Érvénytelen márka.");
        if (price < 0) throw new ArgumentException("Az ár nem lehet negatív.");
        if (badge?.Trim().Length > 30) throw new ArgumentException("Túl hosszú jelvény.");
        if (description?.Trim().Length > 500) throw new ArgumentException("Túl hosszú leírás.");
        if (image?.Trim().Length > 1000) throw new ArgumentException("Túl hosszú képcím.");
        Name = name.Trim();
        Category = category.Trim();
        Brand = brand.Trim();
        Price = price;
        Badge = badge?.Trim() ?? string.Empty;
        Description = description?.Trim() ?? string.Empty;
        Image = image?.Trim() ?? string.Empty;
    }
}
