using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProveedoresApp.ViewModels;

public partial class ProveedoresViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    // Colección que se muestra en la lista
    [ObservableProperty]
    private ObservableCollection<Proveedor> proveedores = new();

    // Item seleccionado en la lista
    [ObservableProperty]
    private Proveedor? selectedProveedor;

    // Campos del formulario (enlazados a Entry/Text)
    [ObservableProperty] private int id;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string empresa = string.Empty;
    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string telefono = string.Empty;
    [ObservableProperty] private string direccion = string.Empty;

    // Mensajes de estado/validación
    [ObservableProperty] private string statusMessage = string.Empty;

    public ProveedoresViewModel(DatabaseService database)
    {
        _database = database;
    }

    // Carga inicial o refresco
    [RelayCommand]
    public async Task LoadAsync()
    {
        var list = await _database.GetAllAsync();
        Proveedores = new ObservableCollection<Proveedor>(list);
        StatusMessage = $"Registros: {Proveedores.Count}";
    }

    // Nuevo (limpia el formulario)
    [RelayCommand]
    public Task NuevoAsync()
    {
        Id = 0;
        Nombre = Empresa = Email = Telefono = Direccion = string.Empty;
        SelectedProveedor = null;
        StatusMessage = "Formulario listo para nuevo proveedor.";
        return Task.CompletedTask;
    }

    // Guardar (insertar/actualizar)
    [RelayCommand]
    public async Task GuardarAsync()
    {
        // Validaciones mínimas en VM (sin UI popups)
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            StatusMessage = "El campo 'Nombre' es obligatorio.";
            return;
        }

        var model = new Proveedor
        {
            Id = Id,
            Nombre = Nombre.Trim(),
            Empresa = Empresa.Trim(),
            Email = Email.Trim(),
            Telefono = Telefono.Trim(),
            Direccion = Direccion.Trim()
        };

        await _database.UpsertAsync(model);
        await LoadAsync();
        await NuevoAsync();

        StatusMessage = "Proveedor guardado correctamente.";
    }

    // Eliminar
    [RelayCommand]
    public async Task EliminarAsync(Proveedor? proveedorParam)
    {
        var target = proveedorParam ?? SelectedProveedor;
        if (target is null)
        {
            StatusMessage = "Selecciona un proveedor para eliminar.";
            return;
        }

        await _database.DeleteAsync(target);
        await LoadAsync();
        await NuevoAsync();

        StatusMessage = "Proveedor eliminado.";
    }

    // Cuando seleccionas en la lista, cargamos al formulario
    partial void OnSelectedProveedorChanged(Proveedor? value)
    {
        if (value is null) return;

        Id = value.Id;
        Nombre = value.Nombre;
        Empresa = value.Empresa;
        Email = value.Email;
        Telefono = value.Telefono;
        Direccion = value.Direccion;

        StatusMessage = $"Editando: {Nombre}";
    }
}
