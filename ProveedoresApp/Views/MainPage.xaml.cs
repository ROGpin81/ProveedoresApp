using ProveedoresApp.Services;
using ProveedoresApp.ViewModels;

namespace ProveedoresApp.Views;

public partial class MainPage : ContentPage
{
    private readonly ProveedoresViewModel _vm;

    public MainPage()
    {
        InitializeComponent();

        // Sin DI: construimos explícitamente el servicio y el VM
        var db = new DatabaseService();
        _vm = new ProveedoresViewModel(db);

        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
