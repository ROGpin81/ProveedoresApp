using SQLite;
using ProveedoresApp.Models;

namespace ProveedoresApp.Services;

public class DatabaseService
{
    private const string DatabaseFileName = "proveedores.db3";
    private SQLiteAsyncConnection? _db;

    private static string DbPath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

    private async Task InitAsync()
    {
        if (_db != null) return;

        _db = new SQLiteAsyncConnection(DbPath, SQLiteOpenFlags.ReadWrite |
                                                   SQLiteOpenFlags.Create |
                                                   SQLiteOpenFlags.SharedCache);

        await _db.CreateTableAsync<Proveedor>(); // Crea la tabla si no existe
    }

    public async Task<List<Proveedor>> GetAllAsync()
    {
        await InitAsync();
        return await _db!.Table<Proveedor>()
                        .OrderBy(p => p.Nombre)
                        .ToListAsync();
    }

    public async Task<int> InsertAsync(Proveedor proveedor)
    {
        await InitAsync();
        return await _db!.InsertAsync(proveedor);
    }

    public async Task<int> UpdateAsync(Proveedor proveedor)
    {
        await InitAsync();
        return await _db!.UpdateAsync(proveedor);
    }

    public async Task<int> DeleteAsync(Proveedor proveedor)
    {
        await InitAsync();
        return await _db!.DeleteAsync(proveedor);
    }

    public async Task<int> UpsertAsync(Proveedor proveedor)
    {
        await InitAsync();
        if (proveedor.Id == 0)
            return await _db!.InsertAsync(proveedor);
        else
            return await _db!.UpdateAsync(proveedor);
    }
}
