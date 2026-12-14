using System.Text.Json;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Repositories;
namespace GamerGear.API.Initialization;
public static class ProductSeeder
{
    private record SeedProduct(string Name, string Category, string Brand, int Price, string? Badge, string? Description, string? Image);

    // Üres Products tábla esetén betölti a Seed/products.json termékeit; ismételt induláskor nem duplikál.
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        if (await repository.CountAsync() > 0) return;
        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "products.json");
        if (!File.Exists(path)) return;
        var items = JsonSerializer.Deserialize<List<SeedProduct>>(await File.ReadAllTextAsync(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        foreach (var i in items)
            await repository.AddAsync(new Product(i.Name, i.Category, i.Brand, i.Price, i.Badge, i.Description, i.Image));
    }
}
