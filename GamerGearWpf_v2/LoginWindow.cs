using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;

public class LoginWindow : Window
{
    readonly TextBox username=Ui.Input(); readonly PasswordBox password=new(){Margin=new Thickness(4),Padding=new Thickness(9),Background=System.Windows.Media.Brushes.Black,Foreground=System.Windows.Media.Brushes.White};
    readonly TextBox email=Ui.Input(); readonly PasswordBox confirm=new(){Margin=new Thickness(4),Padding=new Thickness(9)};
    readonly TextBlock message=Ui.Text("");
    public LoginWindow()
    {
        Ui.ApplyTheme(this);
        Title="GamerGear | Fiók"; Width=430; Height=510; WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var panel=Ui.Column(Ui.Text("FIÓKKEZELÉS",11,true,Ui.Accent),Ui.Text("Bejelentkezés / Regisztráció",24,true),
            Ui.Text("Felhasználónév"),username,Ui.Text("E-mail cím (csak regisztrációnál)"),email,
            Ui.Text("Jelszó"),password,Ui.Text("Jelszó újra (csak regisztrációnál)"),confirm,
            Ui.Row(Ui.Button("Bejelentkezés",async (_,__)=>await Login()),Ui.Button("Regisztráció",async (_,__)=>await Register(),true)),
            message);
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(24),Child=panel,Margin=new Thickness(18)};
    }
    async Task Login()
    {
        try { await MainWindow.Api.LoginAsync(username.Text.Trim(),password.Password); DialogResult=true; Close(); }
        catch(Exception ex){ message.Text=ex.Message; }
    }
    async Task Register()
    {
        if(password.Password.Length<12){message.Text="A jelszónak legalább 12 karakteresnek kell lennie.";return;}
        if(password.Password!=confirm.Password){message.Text="A két jelszó nem egyezik.";return;}
        try { await MainWindow.Api.RegisterAsync(username.Text.Trim(),email.Text.Trim(),password.Password); message.Text="Sikeres regisztráció! Most már bejelentkezhetsz."; }
        catch(Exception ex){message.Text=ex.Message;}
    }
}
