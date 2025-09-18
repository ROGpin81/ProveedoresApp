using SQLite;

namespace ProveedoresApp.Models;

[Table("Proveedores")]
public class Proveedor
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public string Nombre { get; set; } = string.Empty;

    public string Empresa { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;
}

