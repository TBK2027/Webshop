using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class FavoritesWindow : Window
{
    readonly ListBox list = new();

    public FavoritesWindow()
    {
        Ui.ApplyTheme(this);
        Title = "GamerGear | Kedvencek";
        Width = 620; Height = 460;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Content = new Border
        {
            Background = Ui.Panel, Padding = new Thickness(18),
            Child = Ui.Column(Ui.Text("KEDVENCEK",11,true,Ui.Accent),
                Ui.Text("Elmentett termékek",23,true), list,
                Ui.Row(Ui.Button("Kosárba",async (_,__)=>await Add()),
                    Ui.Button("Eltávolítás",async (_,__)=>await Remove(),true)))
        };
        Loaded += async (_,__) => await Refresh();
    }

    async Task Refresh()
    {
        try
        {
            await MainWindow.LoadSavedDataAsync();
            list.ItemsSource = null;
            list.ItemsSource = MainWindow.Favorites.Select(p =>
                $"{p.Name} — {p.Price:N0} Ft").ToList();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task Add()
    {
        if (list.SelectedIndex < 0) return;
        try
        {
            var product = MainWindow.Favorites[list.SelectedIndex];
            await MainWindow.Api.AddCartItemAsync(product.Id);
            await MainWindow.LoadSavedDataAsync();
            MessageBox.Show("A terméket elmentettük a kosárba.");
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task Remove()
    {
        if (list.SelectedIndex < 0) return;
        try
        {
            var product = MainWindow.Favorites[list.SelectedIndex];
            await MainWindow.Api.RemoveFavoriteAsync(product.Id);
            await Refresh();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
