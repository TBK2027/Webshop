using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class CartWindow : Window
{
    readonly ListBox list = new();
    readonly TextBlock total = Ui.Text("");

    public CartWindow()
    {
        Ui.ApplyTheme(this);
        Title = "GamerGear | Kosár";
        Width = 720; Height = 540;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var buttons = Ui.Row(
            Ui.Button("Mennyiség +", async (_,__) => await Change(1)),
            Ui.Button("Mennyiség −", async (_,__) => await Change(-1), true),
            Ui.Button("Eltávolítás", async (_,__) => await Remove(), true),
            Ui.Button("Kosár ürítése", async (_,__) => await Clear(), true),
            Ui.Button("Rendelés leadása", async (_,__) => await Checkout()));
        Content = new Border
        {
            Background = Ui.Panel, Padding = new Thickness(18),
            Child = Ui.Column(Ui.Text("KOSARAM",11,true,Ui.Accent),
                Ui.Text("A kiválasztott termékek",23,true), list, buttons, total)
        };
        Loaded += async (_,__) => await Refresh();
    }

    async Task Refresh()
    {
        try
        {
            await MainWindow.LoadSavedDataAsync();
            list.ItemsSource = null;
            list.ItemsSource = MainWindow.Cart.Select(x =>
                $"{x.Product.Name}  × {x.Quantity}  —  {x.Subtotal:N0} Ft").ToList();
            total.Text = "Végösszeg: " +
                MainWindow.Cart.Sum(x => x.Subtotal).ToString("N0") + " Ft";
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task Change(int delta)
    {
        if (list.SelectedIndex < 0) return;
        var line = MainWindow.Cart[list.SelectedIndex];
        int newQuantity = line.Quantity + delta;
        if (newQuantity < 1) return;
        try
        {
            await MainWindow.Api.UpdateCartItemAsync(line.Product.Id, newQuantity);
            await Refresh();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task Remove()
    {
        if (list.SelectedIndex < 0) return;
        try
        {
            var line = MainWindow.Cart[list.SelectedIndex];
            await MainWindow.Api.RemoveCartItemAsync(line.Product.Id);
            await Refresh();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task Clear()
    {
        if (MainWindow.Cart.Count == 0) return;
        try
        {
            await MainWindow.Api.ClearCartAsync();
            await Refresh();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task Checkout()
    {
        if (MainWindow.Cart.Count == 0) { MessageBox.Show("A kosár üres."); return; }
        if (!MainWindow.Api.IsLoggedIn) { MessageBox.Show("A rendelés leadásához jelentkezz be."); return; }
        try
        {
            await MainWindow.Api.CreateOrderAsync(MainWindow.Cart);
            await MainWindow.Api.ClearCartAsync();
            await Refresh();
            MessageBox.Show("A rendelés sikeresen elmentve az adatbázisba. A Rendeléseim ablakban követheted.");
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
