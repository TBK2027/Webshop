using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace GamerGearWpf;

public class ProductsWindow : Window
{
    readonly DataGrid grid=new(); readonly TextBox search=Ui.Input(); readonly TextBox min=Ui.Input(); readonly TextBox max=Ui.Input();
    readonly ComboBox category=new(),brand=new(),sort=new();
    List<Product> products=[];
    public ProductsWindow()
    {
        Ui.ApplyTheme(this);
        Title="GamerGear | Termékek"; Width=1120; Height=700; WindowStartupLocation=WindowStartupLocation.CenterOwner;
        category.MinWidth=130; brand.MinWidth=130; sort.MinWidth=150;
        sort.ItemsSource=new[]{"default","price-asc","price-desc","name-asc"}; sort.SelectedIndex=0;
        var filter=Ui.Row(Ui.Text("Keresés"),search,Ui.Text("Kategória"),category,Ui.Text("Márka"),brand,Ui.Text("Min. ár"),min,Ui.Text("Max. ár"),max,Ui.Text("Rendezés"),sort,
            Ui.Button("Szűrés",async (_,__)=>await Load()),Ui.Button("Törlés",(_,__)=>Reset(),true));
        var actions=Ui.Row(Ui.Button("Részletek",(_,__)=>OpenDetails()),Ui.Button("Kosárba",async (_,__)=>await AddCart()),Ui.Button("Kedvenc ★",async (_,__)=>await AddFavorite(),true),
            Ui.Button("Új termék",(_,__)=>Create()),Ui.Button("Szerkesztés",(_,__)=>Edit()),Ui.Button("Törlés",async (_,__)=>await Delete(),true));
        grid.AutoGenerateColumns=true; grid.IsReadOnly=true; grid.SelectionMode=DataGridSelectionMode.Single;
        var root=Ui.Column(Ui.Text("TERMÉKKÍNÁLAT",11,true,Ui.Accent),Ui.Text("Keresés és termékkezelés",23,true),filter,actions,grid);
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(16),Child=root}; Loaded+=async (_,__)=>await Load();
    }
    async Task Load()
    {
        try
        {
            products=await MainWindow.Api.GetProductsAsync(search.Text,category.SelectedItem?.ToString()??"",brand.SelectedItem?.ToString()??"",min.Text,max.Text,sort.SelectedItem?.ToString()??"default");
            grid.ItemsSource=products;
            var all=await MainWindow.Api.GetProductsAsync();
            category.ItemsSource=new[]{""}.Concat(all.Select(x=>x.Category).Distinct().OrderBy(x=>x)).ToList();
            brand.ItemsSource=new[]{""}.Concat(all.Select(x=>x.Brand).Distinct().OrderBy(x=>x)).ToList();
        }
        catch(Exception ex){Ui.Error(ex);}
    }
    Product? Selected=>grid.SelectedItem as Product;
    void Reset(){search.Clear();min.Clear();max.Clear();category.SelectedIndex=0;brand.SelectedIndex=0;sort.SelectedIndex=0;_ = Load();}
    void OpenDetails(){if(Selected is {} p)new ProductDetailsWindow(p){Owner=this}.ShowDialog();else MessageBox.Show("Válassz ki egy terméket.");}
    async Task AddCart()
    {
        if (Selected is not { } p) { MessageBox.Show("Válassz ki egy terméket."); return; }
        if (!MainWindow.Api.IsLoggedIn) { MessageBox.Show("A kosár mentéséhez jelentkezz be."); return; }
        try
        {
            await MainWindow.Api.AddCartItemAsync(p.Id);
            await MainWindow.LoadSavedDataAsync();
            MessageBox.Show("A termék a kosárba került és elmentettük.");
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    async Task AddFavorite()
    {
        if (Selected is not { } p) { MessageBox.Show("Válassz ki egy terméket."); return; }
        if (!MainWindow.Api.IsLoggedIn) { MessageBox.Show("A kedvencek mentéséhez jelentkezz be."); return; }
        try
        {
            await MainWindow.Api.AddFavoriteAsync(p.Id);
            await MainWindow.LoadSavedDataAsync();
            MessageBox.Show("A terméket elmentettük a kedvencek közé.");
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
    void Create(){if(MainWindow.Api.Role!="ADMIN"){MessageBox.Show("Új terméket csak admin adhat hozzá.");return;}var w=new ProductEditWindow(){Owner=this};if(w.ShowDialog()==true)_=Load();}
    void Edit(){if(MainWindow.Api.Role!="ADMIN"){MessageBox.Show("Szerkesztéshez ADMIN jogosultság kell.");return;}if(Selected is not {} p){MessageBox.Show("Válassz terméket.");return;}var w=new ProductEditWindow(p){Owner=this};if(w.ShowDialog()==true)_=Load();}
    async Task Delete()
    {
        if(MainWindow.Api.Role!="ADMIN"){MessageBox.Show("Törléshez ADMIN jogosultság kell.");return;}
        if(Selected is not {} p)return;
        if(MessageBox.Show($"Biztosan törlöd: {p.Name}?","Megerősítés",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
        try{await MainWindow.Api.DeleteProductAsync(p.Id);await Load();}catch(Exception ex){Ui.Error(ex);}
    }
}
