using System.Windows;
using System.Windows.Controls;

namespace GamerGearWpf;
public class UsersWindow : Window
{
    readonly DataGrid grid=new();
    public UsersWindow()
    {
        Ui.ApplyTheme(this);
        Title="GamerGear | Felhasználók";Width=900;Height=600;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        grid.IsReadOnly=true;grid.SelectionMode=DataGridSelectionMode.Single;
        Content=new Border{Background=Ui.Panel,Padding=new Thickness(16),Child=Ui.Column(Ui.Text("ADMIN / FIÓKOK",11,true,Ui.Accent),Ui.Text("Felhasználók kezelése",23,true),grid,Ui.Row(Ui.Button("Szerepkör: GUEST",async (_,__)=>await SetRole("GUEST")),Ui.Button("Szerepkör: ADMIN",async (_,__)=>await SetRole("ADMIN"),true),Ui.Button("Felhasználó törlése",async (_,__)=>await Delete(),true),Ui.Button("Frissítés",async (_,__)=>await Load(),true)))};
        Loaded+=async (_,__)=>await Load();
    }
    async Task Load(){try{grid.ItemsSource=await MainWindow.Api.GetUsersAsync();}catch(Exception ex){Ui.Error(ex);}}
    UserInfo? Selected=>grid.SelectedItem as UserInfo;
    async Task SetRole(string role){if(Selected==null){MessageBox.Show("Válassz felhasználót.");return;}try{await MainWindow.Api.UpdateUserRoleAsync(Selected.Id,role);await Load();}catch(Exception ex){Ui.Error(ex);}}
    async Task Delete(){if(Selected==null)return;if(MessageBox.Show($"Biztosan törlöd a(z) {Selected.Username} felhasználót?","Megerősítés",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;try{await MainWindow.Api.DeleteUserAsync(Selected.Id);await Load();}catch(Exception ex){Ui.Error(ex);}}
}
