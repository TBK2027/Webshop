using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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

        Title = "GamerGear | Termékek";

        Width = 1120;

        Height = 700;

        MinWidth = 680;

        MinHeight = 500;

        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        category.MinWidth=130; brand.MinWidth=130; sort.MinWidth=150;

        sort.DisplayMemberPath = "Value";
        sort.SelectedValuePath = "Key";

        sort.ItemsSource = new[]
        {
            new KeyValuePair<string, string>("price-asc", "Ár szerint növekvő"),
            new KeyValuePair<string, string>("price-desc", "Ár szerint csökkenő"),
            new KeyValuePair<string, string>("name-asc", "Név szerint A–Z")
        };
        // Üres kiválasztás = szerveroldali alapértelmezett sorrend.
        sort.SelectedIndex = -1;

        var filter = new WrapPanel
        {
            Orientation = Orientation.Horizontal,

            HorizontalAlignment = HorizontalAlignment.Stretch,

            Margin = new Thickness(0, 10, 0, 10)
        };

        filter.Children.Add(
        CreateFilterField("Keresés", search, 170)
        );

        filter.Children.Add(
            CreateFilterField("Kategória", category, 150)
        );

        filter.Children.Add(
            CreateFilterField("Márka", brand, 150)
        );

        filter.Children.Add(
            CreateFilterField("Min. ár", min, 120)
        );

        filter.Children.Add(
            CreateFilterField("Max. ár", max, 120)
        );

        filter.Children.Add(
            CreateFilterField("Rendezés", sort, 170)
        );

        var filterButtons = new WrapPanel
        {
            Orientation = Orientation.Horizontal,

            VerticalAlignment = VerticalAlignment.Bottom,

            Margin = new Thickness(4, 0, 4, 12)
        };

        filterButtons.Children.Add(
            Ui.Button(
                "Szűrés",
                async (_, __) => await Load()
            )
        );

        filterButtons.Children.Add(
            Ui.Button(
                "Törlés",
                (_, __) => Reset(),
                true
            )
        );

        filter.Children.Add(filterButtons);


        var actions = new WrapPanel
        {
            Orientation = Orientation.Horizontal,

            HorizontalAlignment = HorizontalAlignment.Stretch,

            Margin = new Thickness(0, 0, 0, 10)
        };

        actions.Children.Add(
            Ui.Button(
                "Részletek",
                (_, __) => OpenDetails()
            )
        );

        actions.Children.Add(
            Ui.Button(
                "Kosárba",
                async (_, __) => await AddCart()
            )
        );

        actions.Children.Add(
            Ui.Button(
                "Kedvenc ★",
                async (_, __) => await AddFavorite(),
                true
            )
        );

        actions.Children.Add(
            Ui.Button(
                "Új termék",
                (_, __) => Create()
            )
        );

        actions.Children.Add(
            Ui.Button(
                "Szerkesztés",
                (_, __) => Edit()
            )
        );

        actions.Children.Add(
            Ui.Button(
                "Törlés",
                async (_, __) => await Delete(),
                true
            )
        );


        grid.AutoGenerateColumns = true;
        grid.IsReadOnly = true;
        grid.SelectionMode = DataGridSelectionMode.Single;
        grid.HorizontalAlignment = HorizontalAlignment.Stretch;
        grid.VerticalAlignment = VerticalAlignment.Stretch;
        grid.MinColumnWidth = 65;
        grid.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        grid.AutoGeneratingColumn += (sender, e) =>
        {
            if (e.PropertyName == nameof(Product.Image)) { e.Cancel = true; return; }
            e.Column.Header = e.PropertyName switch
            {
                nameof(Product.Id) => "Azonosító",
                nameof(Product.Name) => "Termék neve",
                nameof(Product.Category) => "Kategória",
                nameof(Product.Brand) => "Márka",
                nameof(Product.Price) => "Ár (Ft)",
                nameof(Product.Badge) => "Jelölés",
                nameof(Product.Description) => "Leírás",
                nameof(Product.CreatedAt) => "Létrehozás dátuma",
                _ => e.PropertyName
            };
            e.Column.HeaderStyle = new Style(typeof(DataGridColumnHeader))
            {
                Setters =
                {
                    new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Left),
                    new Setter(Control.PaddingProperty, new Thickness(9, 7, 9, 7))
                }
            };
            if (e.PropertyName == nameof(Product.Id)) e.Column.Width = 75;
            else if (e.PropertyName == nameof(Product.Name))
            {
                e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
                e.Column.MinWidth = 150;
                if (e.Column is DataGridTextColumn nc) nc.ElementStyle = CellTextStyle();
            }
            else if (e.PropertyName == nameof(Product.Category)) e.Column.Width = 115;
            else if (e.PropertyName == nameof(Product.Brand)) e.Column.Width = 105;
            else if (e.PropertyName == nameof(Product.Price))
            {
                e.Column.Width = 105;
                if (e.Column is DataGridTextColumn pc)
                    pc.Binding = new Binding(nameof(Product.Price)) { StringFormat = "{0:N0} Ft", ConverterCulture = System.Globalization.CultureInfo.GetCultureInfo("hu-HU") };
            }
            else if (e.PropertyName == nameof(Product.Badge)) e.Column.Width = 90;
            else if (e.PropertyName == nameof(Product.Description))
            {
                e.Column.Width = 190; e.Column.MinWidth = 130;
                if (e.Column is DataGridTextColumn dc)
                {
                    dc.ElementStyle = CellTextStyle(true);
                    dc.Binding = new Binding(nameof(Product.Description)) { TargetNullValue = "" };
                }
            }
            else if (e.PropertyName == nameof(Product.CreatedAt)) e.Column.Width = 145;
        };

        var root = new Grid();

        root.RowDefinitions.Add(
            new RowDefinition
            {
                Height = GridLength.Auto
            }
        );

        root.RowDefinitions.Add(
            new RowDefinition
            {
                Height = GridLength.Auto
            }
        );

        root.RowDefinitions.Add(
            new RowDefinition
            {
                Height = GridLength.Auto
            }
        );

        root.RowDefinitions.Add(
            new RowDefinition
            {
                Height = GridLength.Auto
            }
        );

        root.RowDefinitions.Add(
            new RowDefinition
            {
                Height = new GridLength(
                    1,
                    GridUnitType.Star
                )
            }
        );

        var smallTitle = Ui.Text(
    "TERMÉKKÍNÁLAT",
    11,
    true,
    Ui.Accent
);

        var mainTitle = Ui.Text(
            "Keresés és termékkezelés",
            23,
            true
        );

        // 0. sor
        Grid.SetRow(smallTitle, 0);

        root.Children.Add(smallTitle);

        // 1. sor
        Grid.SetRow(mainTitle, 1);

        root.Children.Add(mainTitle);

        // 2. sor
        Grid.SetRow(filter, 2);

        root.Children.Add(filter);

        // 3. sor
        Grid.SetRow(actions, 3);

        root.Children.Add(actions);

        // 4. sor
        Grid.SetRow(grid, 4);

        root.Children.Add(grid);

        Content = new Border
        {
            Background = Ui.Panel,
            Padding = new Thickness(16),
            Child = root
        };

        Loaded += async (_, __) => await Load();
    }

    private static Style CellTextStyle(bool ellipsis = false)
    {
        var style = new Style(typeof(TextBlock));
        style.Setters.Add(new Setter(TextBlock.TextWrappingProperty, ellipsis ? TextWrapping.NoWrap : TextWrapping.Wrap));
        style.Setters.Add(new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center));
        if (ellipsis)
        {
            style.Setters.Add(new Setter(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis));
            style.Setters.Add(new Setter(TextBlock.ToolTipProperty, new Binding()));
        }
        return style;
    }

    private StackPanel CreateFilterField(
    string label,
    FrameworkElement control,
    double width)
    {
        var field = new StackPanel
        {
            Width = width,

            Margin = new Thickness(4, 0, 4, 8)
        };

        field.Children.Add(
            Ui.Text(label, 12, true, Ui.Muted)
        );

        field.Children.Add(control);

        return field;
    }

    async Task Load()
    {
        try
        {
            products = await MainWindow.Api.GetProductsAsync(
                search.Text,
                category.SelectedItem?.ToString() == "Összes kategória" ? "" : category.SelectedItem?.ToString() ?? "",
                brand.SelectedItem?.ToString() == "Összes márka" ? "" : brand.SelectedItem?.ToString() ?? "",
                min.Text,
                max.Text,
                sort.SelectedValue?.ToString() ?? ""
            );

            grid.ItemsSource=products;
            var all=await MainWindow.Api.GetProductsAsync();
            var selectedCategory = category.SelectedItem?.ToString();
            var selectedBrand = brand.SelectedItem?.ToString();
            category.ItemsSource = new[] { "Összes kategória" }.Concat(all.Select(x => x.Category).Distinct().OrderBy(x => x)).ToList();
            brand.ItemsSource = new[] { "Összes márka" }.Concat(all.Select(x => x.Brand).Distinct().OrderBy(x => x)).ToList();
            category.SelectedItem = category.Items.Contains(selectedCategory) ? selectedCategory : "Összes kategória";
            brand.SelectedItem = brand.Items.Contains(selectedBrand) ? selectedBrand : "Összes márka";
        }
        catch(Exception ex){Ui.Error(ex);}
    }
    Product? Selected=>grid.SelectedItem as Product;
    void Reset()
    {
        search.Clear(); min.Clear(); max.Clear();
        category.SelectedIndex = 0; brand.SelectedIndex = 0; sort.SelectedIndex = -1;
        _ = Load();
    }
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
