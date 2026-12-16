using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class ProductEditWindow : Window
{
    readonly Product? original;
    readonly TextBox name=Ui.Input(),category=Ui.Input(),brand=Ui.Input(),price=Ui.Input(),badge=Ui.Input(),description=Ui.Input(),image=Ui.Input();
    readonly TextBlock message=Ui.Text("");
    public ProductEditWindow(Product? product=null)
    {
        Ui.ApplyTheme(this);
        original=product; Title=product==null?"Új termék":"Termék szerkesztése";Width=560;Height=700;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        if(product!=null){name.Text=product.Name;category.Text=product.Category;brand.Text=product.Brand;price.Text=product.Price.ToString();badge.Text=product.Badge;description.Text=product.Description;image.Text=product.Image;}
        description.Height=80;description.AcceptsReturn=true;
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(20),Child=Ui.Column(Ui.Text(product==null?"ÚJ TERMÉK":"TERMÉK MÓDOSÍTÁSA",11,true,Ui.Accent),Ui.Text("Termék neve"),name,Ui.Text("Kategória"),category,Ui.Text("Márka"),brand,Ui.Text("Ár (Ft)"),price,Ui.Text("Jelvény"),badge,Ui.Text("Leírás"),description,Ui.Text("Kép URL"),image,Ui.Row(Ui.Button("Mentés",async (_,__)=>await Save()),Ui.Button("Mégse",(_,__)=>Close(),true)),message)};
    }
    async Task Save()
    {
        if(!int.TryParse(price.Text,out int amount)||amount<0){message.Text="Az ár legyen 0 vagy annál nagyobb egész szám.";return;}
        var p=new Product{Name=name.Text.Trim(),Category=category.Text.Trim(),Brand=brand.Text.Trim(),Price=amount,Badge=badge.Text.Trim(),Description=description.Text.Trim(),Image=image.Text.Trim()};
        if(string.IsNullOrWhiteSpace(p.Name)||string.IsNullOrWhiteSpace(p.Category)||string.IsNullOrWhiteSpace(p.Brand)){message.Text="A név, kategória és márka kötelező.";return;}
        try{if(original==null)await MainWindow.Api.CreateProductAsync(p);else{p.Id=original.Id;await MainWindow.Api.UpdateProductAsync(p);}DialogResult=true;Close();}
        catch(Exception ex){message.Text=ex.Message;}
    }
}
