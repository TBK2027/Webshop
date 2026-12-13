using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class FavoritesWindow : Window
{
    readonly ListBox list=new();
    public FavoritesWindow()
    {
        Ui.ApplyTheme(this);
        Title="GamerGear | Kedvencek";Width=620;Height=460;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(18),Child=Ui.Column(Ui.Text("KEDVENCEK",11,true,Ui.Accent),Ui.Text("Elmentett termékek",23,true),list,Ui.Row(Ui.Button("Kosárba",(_,__)=>Add()),Ui.Button("Eltávolítás",(_,__)=>Remove(),true)))};
        Loaded+=(_,__)=>Refresh();
    }
    void Refresh(){list.ItemsSource=null;list.ItemsSource=MainWindow.Favorites.Select(p=>$"{p.Name} — {p.Price:N0} Ft").ToList();}
    void Add(){if(list.SelectedIndex<0)return;var p=MainWindow.Favorites[list.SelectedIndex];var line=MainWindow.Cart.FirstOrDefault(x=>x.Product.Id==p.Id);if(line==null)MainWindow.Cart.Add(new CartLine{Product=p});else line.Quantity++;MessageBox.Show("Kosárba helyezve.");}
    void Remove(){if(list.SelectedIndex>=0)MainWindow.Favorites.RemoveAt(list.SelectedIndex);Refresh();}
}
