using System.Collections.ObjectModel;
using System.Windows.Input;
using ProveedoresApp.Models;

namespace ProveedoresApp.ViewModels;

public class ProveedorViewModel : BindableObject
{
    public ObservableCollection<Proveedor> Proveedores { get; } = new();

    private Proveedor? proveedorSeleccionado;
    public Proveedor? ProveedorSeleccionado
    {
        get => proveedorSeleccionado;
        set
        {
            proveedorSeleccionado = value;
            OnPropertyChanged();

            if (value != null)
            {
                Nombre = value.Nombre;
                Empresa = value.Empresa;
                Telefono = value.Telefono;
                Email = value.Email;
            }
        }
    }

    private string nombre = "";
    public string Nombre { get => nombre; set { nombre = value; OnPropertyChanged(); } }

    private string empresa = "";
    public string Empresa { get => empresa; set { empresa = value; OnPropertyChanged(); } }

    private string telefono = "";
    public string Telefono { get => telefono; set { telefono = value; OnPropertyChanged(); } }

    private string email = "";
    public string Email { get => email; set { email = value; OnPropertyChanged(); } }

    public ICommand AgregarCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand LimpiarCommand { get; }

    private int _idAuto = 1;

    public ProveedorViewModel()
    {
        AgregarCommand = new Command(Agregar);
        EditarCommand = new Command(Editar);
        EliminarCommand = new Command(Eliminar);
        LimpiarCommand = new Command(Limpiar);

        // Datos de prueba (opcional)
        Proveedores.Add(new Proveedor { Id = _idAuto++, Nombre = "Néstor", Empresa = "Muni", Telefono = "9999-9999", Email = "correo@ejemplo.com" });
    }

    private void Agregar()
    {
        if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Empresa))
            return;

        Proveedores.Add(new Proveedor
        {
            Id = _idAuto++,
            Nombre = Nombre.Trim(),
            Empresa = Empresa.Trim(),
            Telefono = Telefono.Trim(),
            Email = Email.Trim()
        });

        Limpiar();
    }

    private void Editar()
    {
        if (ProveedorSeleccionado == null) return;

        ProveedorSeleccionado.Nombre = Nombre.Trim();
        ProveedorSeleccionado.Empresa = Empresa.Trim();
        ProveedorSeleccionado.Telefono = Telefono.Trim();
        ProveedorSeleccionado.Email = Email.Trim();

        // Refresca lista en UI
        var index = Proveedores.IndexOf(ProveedorSeleccionado);
        if (index >= 0)
        {
            Proveedores.RemoveAt(index);
            Proveedores.Insert(index, ProveedorSeleccionado);
        }

        Limpiar();
    }

    private void Eliminar()
    {
        if (ProveedorSeleccionado == null) return;

        Proveedores.Remove(ProveedorSeleccionado);
        Limpiar();
    }

    private void Limpiar()
    {
        Nombre = "";
        Empresa = "";
        Telefono = "";
        Email = "";
        ProveedorSeleccionado = null;
    }
}
