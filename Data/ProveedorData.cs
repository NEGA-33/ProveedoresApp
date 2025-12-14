using SQLite;
using ProveedoresApp.Models;

namespace ProveedoresApp.Data;

public class ProveedorData
{
    private SQLiteAsyncConnection? _db;

    private async Task Init()
    {
        if (_db != null) return;

        var ruta = Path.Combine(FileSystem.AppDataDirectory, "proveedores.db3");
        _db = new SQLiteAsyncConnection(ruta);
        await _db.CreateTableAsync<Proveedor>();
    }

    public async Task<List<Proveedor>> GetAllAsync()
    {
        await Init();
        return await _db!.Table<Proveedor>().ToListAsync();
    }

    public async Task<int> InsertAsync(Proveedor p)
    {
        await Init();
        return await _db!.InsertAsync(p);
    }

    public async Task<int> UpdateAsync(Proveedor p)
    {
        await Init();
        return await _db!.UpdateAsync(p);
    }

    public async Task<int> DeleteAsync(Proveedor p)
    {
        await Init();
        return await _db!.DeleteAsync(p);
    }
}

