using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GamerGearWpf;

public static class Ui
{
    public static readonly Brush Background = new SolidColorBrush(Color.FromRgb(9,11,10));
    public static readonly Brush InputBackground = new SolidColorBrush(Color.FromRgb(12,16,13));

    // Minden külön megnyíló ablak ugyanazt a sötét GamerGear témát kapja.
    public static void ApplyTheme(Window window)
    {
        window.Background = Background;
        window.Foreground = Brushes.White;
        window.FontFamily = new FontFamily("Segoe UI");
    }

    public static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(183,255,0));
    public static readonly Brush Panel = new SolidColorBrush(Color.FromRgb(18,22,19));
    public static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(160,170,161));
    public static TextBlock Text(string text, double size=14, bool bold=false, Brush? color=null) =>
        new() { Text=text, FontSize=size, FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal, Foreground=color??Brushes.White, Margin=new Thickness(4), TextWrapping=TextWrapping.Wrap };
    public static Button Button(string text, RoutedEventHandler click, bool secondary=false)
    {
        var b = new Button { Content=text, Padding=new Thickness(14,8,14,8), Margin=new Thickness(4), FontWeight=FontWeights.SemiBold, Cursor=System.Windows.Input.Cursors.Hand };
        b.Background=secondary?new SolidColorBrush(Color.FromRgb(40,50,42)):Accent;
        b.Foreground=secondary?Brushes.White:new SolidColorBrush(Color.FromRgb(10,15,8));
        b.BorderBrush=secondary?new SolidColorBrush(Color.FromRgb(65,80,68)):Accent;
        b.Click += click; return b;
    }
    public static TextBox Input(string value="", string? hint=null)
    {
        var t = new TextBox { Text=value, Margin=new Thickness(4), Padding=new Thickness(9), Background=InputBackground, Foreground=Brushes.White, BorderBrush=new SolidColorBrush(Color.FromRgb(53,66,56)), MinWidth=120 };
        if (hint != null) t.ToolTip=hint;
        return t;
    }
    public static StackPanel Row(params UIElement[] children)
    {
        var p=new StackPanel { Orientation=Orientation.Horizontal, VerticalAlignment=VerticalAlignment.Center };
        foreach(var c in children) p.Children.Add(c); return p;
    }
    public static StackPanel Column(params UIElement[] children)
    {
        var p=new StackPanel(); foreach(var c in children) p.Children.Add(c); return p;
    }
    public static Border Card(UIElement child) => new() { Child=child, Background=Panel, BorderBrush=new SolidColorBrush(Color.FromRgb(41,51,43)), BorderThickness=new Thickness(1), Padding=new Thickness(14), Margin=new Thickness(6) };
    public static void Error(Exception ex) => MessageBox.Show(ex.Message,"GamerGear – hiba",MessageBoxButton.OK,MessageBoxImage.Warning);
}
