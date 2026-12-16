using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class OrdersWindow : Window
{
    readonly bool admin; readonly DataGrid grid=new(); readonly TextBlock info=Ui.Text("");
    public OrdersWindow(bool isAdmin){
        Ui.ApplyTheme(this);admin=isAdmin;Title=admin?"GamerGear | Rendelések kezelése":"GamerGear | Rendeléseim";Width=1050;Height=650;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        grid.IsReadOnly=true;grid.SelectionMode=DataGridSelectionMode.Single;
        var buttons=admin?Ui.Row(Ui.Button("Részletek",(_,__)=>Details()),Ui.Button("Feladjuk",async (_,__)=>await SetStatus("Shipped")),Ui.Button("Kézbesítve",async (_,__)=>await SetStatus("Delivered"),true),Ui.Button("Frissítés",async (_,__)=>await Load(),true)):
            Ui.Row(Ui.Button("Rendelés részletei",(_,__)=>Details()),Ui.Button("Frissítés",async (_,__)=>await Load(),true));
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(16),Child=Ui.Column(Ui.Text(admin?"ADMIN / RENDELÉSKEZELÉS":"FIÓK / RENDELÉSEIM",11,true,Ui.Accent),Ui.Text(admin?"Beérkezett rendelések":"Rendeléseid állapota",23,true),grid,buttons,info)};
        Loaded+=async (_,__)=>await Load();
    }
    async Task Load(){try{var orders=admin?await MainWindow.Api.GetAllOrdersAsync():await MainWindow.Api.GetMyOrdersAsync();grid.ItemsSource=orders?.Select(o=>new OrderRow{Id=o.Id,Username=o.Username,CreatedAt=o.CreatedAt,Status=o.Status,TotalPrice=o.TotalPrice,Items=o.Items.Count}).ToList()??[];info.Text=$"Rendelések: {grid.Items.Count}";}catch(Exception ex){Ui.Error(ex);}}
    OrderInfo? SelectedOrder()
    {
        if(grid.SelectedItem is not OrderRow row)return null;
        // A részletes rendelést újra lekérjük, a lista csak az áttekintő adatokat tartalmazza.
        return null;
    }
    async void Details()
    {
        if(grid.SelectedItem is not OrderRow row){MessageBox.Show("Válassz ki egy rendelést.");return;}
        try{var orders=admin?await MainWindow.Api.GetAllOrdersAsync():await MainWindow.Api.GetMyOrdersAsync();var o=orders?.FirstOrDefault(x=>x.Id==row.Id);if(o==null)return;
            var text=$"Rendelés #{o.Id}\nFelhasználó: {o.Username}\nDátum: {o.CreatedAt:g}\nÁllapot: {o.Status}\n\n"+string.Join("\n",o.Items.Select(i=>$"{i.ProductName} × {i.Quantity} — {i.UnitPrice*i.Quantity:N0} Ft"))+$"\n\nVégösszeg: {o.TotalPrice:N0} Ft";
            MessageBox.Show(text,"Rendelés részletei");
        }catch(Exception ex){Ui.Error(ex);}
    }
    async Task SetStatus(string status)
    {
        if(grid.SelectedItem is not OrderRow row){MessageBox.Show("Válassz ki egy rendelést.");return;}
        try{await MainWindow.Api.UpdateOrderStatusAsync(row.Id,status);await Load();MessageBox.Show(status=="Shipped"?"A rendelés feladottra állítva.":"A rendelés kézbesítettnek jelölve.");}
        catch(Exception ex){Ui.Error(ex);}
    }
    class OrderRow{public int Id{get;set;}public string Username{get;set;}="";public DateTime CreatedAt{get;set;}public string Status{get;set;}="";public int TotalPrice{get;set;}public int Items{get;set;}}
}
