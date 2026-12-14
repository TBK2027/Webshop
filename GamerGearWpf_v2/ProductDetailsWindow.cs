using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class ProductDetailsWindow : Window
{
    public ProductDetailsWindow(Product p)
    {
        Ui.ApplyTheme(this);
        Title="Termék részletei";Width=480;Height=440;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(22),Child=Ui.Column(Ui.Text("TERMÉK ADATLAP",11,true,Ui.Accent),Ui.Text(p.Name,25,true),Ui.Text($"{p.Brand}  /  {p.Category}",14,false,Ui.Muted),Ui.Text(p.Price.ToString("N0")+" Ft",22,true,Ui.Accent),Ui.Text(p.Badge),Ui.Text(p.Description,14),Ui.Text("Kép URL: "+p.Image,11,false,Ui.Muted),Ui.Button("Bezárás",(_,__)=>Close()))};
    }
}
