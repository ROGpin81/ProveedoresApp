using ProveedoresApp.Views;

namespace ProveedoresApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Opción sencilla: ir directo a la MainPage
        MainPage = new NavigationPage(new MainPage());
    }
}
