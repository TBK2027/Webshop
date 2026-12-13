using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class CartWindow : Window
{
    readonly ListBox list=new(); readonly TextBlock total=Ui.Text("");
    public CartWindow()
    {
        Ui.ApplyTheme(this);
        Title="GamerGear | Kosár";Width=720;Height=540;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var buttons=Ui.Row(Ui.Button("Mennyiség +",(_,__)=>Change(1)),Ui.Button("Mennyiség −",(_,__)=>Change(-1),true),Ui.Button("Eltávolítás",(_,__)=>Remove(),true),Ui.Button("Kosár ürítése",(_,__)=>{MainWindow.Cart.Clear();Refresh();},true),Ui.Button("Rendelés leadása",async (_,__)=>await Checkout()));
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(18),Child=Ui.Column(Ui.Text("KOSARAM",11,true,Ui.Accent),Ui.Text("A kiválasztott termékek",23,true),list,buttons,total)};
        Loaded+=(_,__)=>Refresh();
    }
    void Refresh(){list.ItemsSource=null;list.ItemsSource=MainWindow.Cart.Select(x=>$"{x.Product.Name}  × {x.Quantity}  —  {x.Subtotal:N0} Ft").ToList();total.Text="Végösszeg: "+MainWindow.Cart.Sum(x=>x.Subtotal).ToString("N0")+" Ft";}
    int SelectedIndex=>list.SelectedIndex;
    void Change(int delta){if(SelectedIndex<0)return;var l=MainWindow.Cart[SelectedIndex];l.Quantity=Math.Max(1,l.Quantity+delta);Refresh();}
    void Remove(){if(SelectedIndex>=0)MainWindow.Cart.RemoveAt(SelectedIndex);Refresh();}
    async Task Checkout()
    {
        if(MainWindow.Cart.Count==0){MessageBox.Show("A kosár üres.");return;}
        if(!MainWindow.Api.IsLoggedIn){MessageBox.Show("A rendelés leadásához jelentkezz be a főablakban.");return;}
        try{await MainWindow.Api.CreateOrderAsync(MainWindow.Cart);MainWindow.Cart.Clear();Refresh();MessageBox.Show("A rendelés sikeresen rögzítve. A Rendeléseim ablakban követheted.");}
        catch(Exception ex){Ui.Error(ex);}
    }
}
