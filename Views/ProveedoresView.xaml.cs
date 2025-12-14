using ProveedoresApp.ViewModels;

namespace ProveedoresApp.Views;

public partial class ProveedoresView : ContentPage
{
    public ProveedoresView()
    {
        InitializeComponent();
        BindingContext = new ProveedorViewModel();
    }
}
