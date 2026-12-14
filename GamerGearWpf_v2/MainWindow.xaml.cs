using System.Windows;

namespace GamerGearWpf;

public partial class MainWindow : Window
{
    internal static readonly ApiClient Api = new();
    internal static readonly List<CartLine> Cart = [];
    internal static readonly List<Product> Favorites = [];
    public MainWindow() { InitializeComponent(); UpdateSession(); Loaded += async (_,__) => await RefreshStatsAsync(); }

    private void UpdateSession()
    {
        bool logged=Api.IsLoggedIn;
        SessionText.Text=logged?$"{Api.Username}  /  {Api.Role}":"Nincs bejelentkezve";
        LoginButton.Visibility=logged?Visibility.Collapsed:Visibility.Visible;
        LogoutButton.Visibility=logged?Visibility.Visible:Visibility.Collapsed;
    }
    internal static async Task LoadSavedDataAsync()
    {
        if (!Api.IsLoggedIn) return;

        var savedCart = await Api.GetCartAsync() ?? [];
        Cart.Clear();
        foreach (var item in savedCart)
        {
            Cart.Add(new CartLine
            {
                Product = new Product
                {
                    Id = item.ProductId, Name = item.Name, Category = item.Category,
                    Brand = item.Brand, Price = item.Price, Badge = item.Badge,
                    Description = item.Description, Image = item.Image
                },
                Quantity = item.Quantity
            });
        }

        var savedFavorites = await Api.GetFavoritesAsync() ?? [];
        Favorites.Clear();
        foreach (var item in savedFavorites)
        {
            Favorites.Add(new Product
            {
                Id = item.ProductId, Name = item.Name, Category = item.Category,
                Brand = item.Brand, Price = item.Price, Badge = item.Badge,
                Description = item.Description, Image = item.Image
            });
        }
    }

    private async Task RefreshStatsAsync()
    {
        try
        {
            var products = await Api.GetProductsAsync();
            ProductCount.Text = products.Count.ToString();
            if (Api.IsLoggedIn) await LoadSavedDataAsync();
        }
        catch { ProductCount.Text = "API offline"; }
        CartCount.Text = Cart.Sum(x => x.Quantity).ToString();
        FavoriteCount.Text = Favorites.Count.ToString();
    }
    private async void Login_Click(object sender,RoutedEventArgs e)
    {
        var w=new LoginWindow { Owner=this };
        if (w.ShowDialog() == true)
        {
            UpdateSession();
            try { await LoadSavedDataAsync(); }
            catch (Exception ex) { Ui.Error(ex); }
            await RefreshStatsAsync();
        }
    }
    private void Logout_Click(object sender,RoutedEventArgs e)
    {
        Api.Logout();
        Cart.Clear();
        Favorites.Clear();
        UpdateSession();
        _ = RefreshStatsAsync();
        MessageBox.Show("Sikeresen kijelentkeztél.");
    }
    private void Home_Click(object sender,RoutedEventArgs e) { /* A főablak az áttekintő oldal. */ }
    private void Products_Click(object sender,RoutedEventArgs e) { new ProductsWindow { Owner=this }.Show(); }
    private void Cart_Click(object sender,RoutedEventArgs e) { new CartWindow { Owner=this }.Show(); }
    private void Favorites_Click(object sender,RoutedEventArgs e) { new FavoritesWindow { Owner=this }.Show(); }
    private void MyOrders_Click(object sender,RoutedEventArgs e) { new OrdersWindow(false) { Owner=this }.Show(); }
    private void AdminOrders_Click(object sender,RoutedEventArgs e) { if(!RequireAdmin()) return; new OrdersWindow(true) { Owner=this }.Show(); }
    private void Users_Click(object sender,RoutedEventArgs e) { if(!RequireAdmin()) return; new UsersWindow { Owner=this }.Show(); }
    private void NewProduct_Click(object sender,RoutedEventArgs e) { if(!RequireAdmin()) return; var w=new ProductEditWindow() { Owner=this }; if(w.ShowDialog()==true) new ProductsWindow { Owner=this }.Show(); }
    internal bool RequireLogin()
    {
        if(Api.IsLoggedIn) return true;
        MessageBox.Show("Ehhez a funkcióhoz először jelentkezz be."); Login_Click(this,new RoutedEventArgs()); return Api.IsLoggedIn;
    }
    internal bool RequireAdmin()
    {
        if(Api.Role=="ADMIN") return true;
        MessageBox.Show("Ez a funkció csak ADMIN jogosultsággal érhető el."); return false;
    }
}
