using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace GamerGearWpf;

public class ApiClient
{
    public const string BaseUrl = "https://gamegear.tryasp.net/api";
    private readonly HttpClient _http = new() { BaseAddress = new Uri(BaseUrl + "/") };
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    public string? Token { get; private set; }
    public string? Username { get; private set; }
    public string Role { get; private set; } = "GUEST";
    public bool IsLoggedIn => !string.IsNullOrWhiteSpace(Token);

    private void SetToken()
    {
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(Token)
            ? null : new AuthenticationHeaderValue("Bearer", Token);
    }

    public async Task LoginAsync(string username, string password)
    {
        var result = await SendAsync<AuthResponse>(HttpMethod.Post, "auth/login",
            new { Username = username, Password = password }, false);
        if (result is null || string.IsNullOrWhiteSpace(result.Token))
            throw new Exception("A szerver nem adott vissza érvényes tokent.");
        Token = result.Token; Username = result.Username; Role = result.Role;
        SetToken();
    }
    public async Task RegisterAsync(string username, string email, string password) =>
        _ = await SendAsync<JsonElement>(HttpMethod.Post, "auth/register",
            new { Username = username, Email = email, Password = password }, false);
    public void Logout() { Token = null; Username = null; Role = "GUEST"; SetToken(); }

    public async Task<List<Product>> GetProductsAsync(string search="", string category="", string brand="", string minPrice="", string maxPrice="", string sort="")
    {
        var query = new List<string>();
        void Add(string key, string value) { if (!string.IsNullOrWhiteSpace(value)) query.Add($"{key}={Uri.EscapeDataString(value)}"); }
        Add("search", search); Add("category", category); Add("brand", brand);
        Add("minPrice", minPrice); Add("maxPrice", maxPrice);
        if (!string.IsNullOrWhiteSpace(sort) && sort != "default") Add("sort", sort);
        var path = "products" + (query.Count == 0 ? "" : "?" + string.Join("&", query));
        return await SendAsync<List<Product>>(HttpMethod.Get, path) ?? [];
    }
    public Task<Product?> GetProductAsync(int id) => SendAsync<Product>(HttpMethod.Get, $"products/{id}");
    public Task<Product?> CreateProductAsync(Product p) => SendAsync<Product>(HttpMethod.Post, "products", ProductBody(p));
    public Task<Product?> UpdateProductAsync(Product p) => SendAsync<Product>(HttpMethod.Put, $"products/{p.Id}", ProductBody(p));
    public async Task DeleteProductAsync(int id) => _ = await SendAsync<JsonElement>(HttpMethod.Delete, $"products/{id}");

    public Task<List<UserInfo>?> GetUsersAsync() => SendAsync<List<UserInfo>>(HttpMethod.Get, "user");
    public Task<UserInfo?> UpdateUserRoleAsync(int id, string role) => SendAsync<UserInfo>(HttpMethod.Put, $"user/{id}/role", new { Role = role });
    public async Task DeleteUserAsync(int id) => _ = await SendAsync<JsonElement>(HttpMethod.Delete, $"user/{id}");

    // A bejelentkezett felhasználó kosara az adatbázisból töltődik be.
    public Task<List<CartItemInfo>?> GetCartAsync() =>
        SendAsync<List<CartItemInfo>>(HttpMethod.Get, "cart");

    public Task<List<CartItemInfo>?> AddCartItemAsync(int productId, int quantity = 1) =>
        SendAsync<List<CartItemInfo>>(HttpMethod.Post, "cart",
            new { ProductId = productId, Quantity = quantity });

    public Task<List<CartItemInfo>?> UpdateCartItemAsync(int productId, int quantity) =>
        SendAsync<List<CartItemInfo>>(HttpMethod.Put, $"cart/{productId}",
            new { Quantity = quantity });

    public async Task RemoveCartItemAsync(int productId) =>
        _ = await SendAsync<JsonElement>(HttpMethod.Delete, $"cart/{productId}");

    public async Task ClearCartAsync() =>
        _ = await SendAsync<JsonElement>(HttpMethod.Delete, "cart/clear");

    // Kedvencek mentése és betöltése felhasználónként.
    public Task<List<FavoriteInfo>?> GetFavoritesAsync() =>
        SendAsync<List<FavoriteInfo>>(HttpMethod.Get, "favorites");

    public Task<List<FavoriteInfo>?> AddFavoriteAsync(int productId) =>
        SendAsync<List<FavoriteInfo>>(HttpMethod.Post, $"favorites/{productId}");

    public async Task RemoveFavoriteAsync(int productId) =>
        _ = await SendAsync<JsonElement>(HttpMethod.Delete, $"favorites/{productId}");

    public Task<List<OrderInfo>?> GetMyOrdersAsync() => SendAsync<List<OrderInfo>>(HttpMethod.Get, "orders/my");
    public Task<List<OrderInfo>?> GetAllOrdersAsync() => SendAsync<List<OrderInfo>>(HttpMethod.Get, "orders");
    public Task<OrderInfo?> CreateOrderAsync(IEnumerable<CartLine> lines) =>
        SendAsync<OrderInfo>(HttpMethod.Post, "orders", new { Items = lines.Select(x => new { ProductId = x.Product.Id, Quantity = x.Quantity }).ToList() });
    public Task<OrderInfo?> UpdateOrderStatusAsync(int id, string status) =>
        SendAsync<OrderInfo>(HttpMethod.Put, $"orders/{id}/status", new { Status = status });

    private static object ProductBody(Product p) => new
    {
        Name=p.Name, Category=p.Category, Brand=p.Brand, Price=p.Price,
        Badge=p.Badge, Description=p.Description, Image=p.Image
    };

    private async Task<T?> SendAsync<T>(HttpMethod method, string path, object? body=null, bool auth=true)
    {
        if (auth) SetToken();
        using var request = new HttpRequestMessage(method, path);
        if (body != null) request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        using var response = await _http.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            string message = $"API hiba: {(int)response.StatusCode} ({response.StatusCode})";
            try
            {
                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;
                if (root.TryGetProperty("detail", out var detail)) message = detail.GetString() ?? message;
                else if (root.TryGetProperty("message", out var msg)) message = msg.GetString() ?? message;
                else if (root.TryGetProperty("title", out var title)) message = title.GetString() ?? message;
                else if (root.TryGetProperty("errors", out var errors))
                    message = string.Join("\n", errors.EnumerateObject().SelectMany(x => x.Value.EnumerateArray().Select(e => x.Name + ": " + e.GetString())));
            }
            catch { if (!string.IsNullOrWhiteSpace(content)) message += "\n" + content; }
            if (response.StatusCode == HttpStatusCode.Unauthorized) message = "A bejelentkezés lejárt vagy hiányzik. Jelentkezz be újra.";
            if (response.StatusCode == HttpStatusCode.Forbidden) message = "Ehhez a művelethez nincs admin jogosultságod.";
            throw new Exception(message);
        }
        if (response.StatusCode == HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(content)) return default;
        return JsonSerializer.Deserialize<T>(content, JsonOptions);
    }
}