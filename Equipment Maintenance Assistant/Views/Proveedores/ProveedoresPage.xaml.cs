using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;

namespace Equipment_Maintenance_Assistant.Views;

public partial class ProveedoresPage : ContentView
{
    private Proveedor proveedorSeleccionado;

    public ProveedoresPage()
    {
        InitializeComponent();
        LoadProveedores();
    }

    private async void LoadProveedores()
    {
        try
        {
            var proveedores = await App.Database.GetProveedoresAsync();
            ProveedoresListView.ItemsSource = proveedores;
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error al cargar proveedores", ex.Message, "OK");
        }
    }

    private async void GuardarButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text) || string.IsNullOrWhiteSpace(RUCEntry.Text))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Por favor ingrese nombre y RUC", "OK");
            return;
        }

        try
        {
            var nuevoProveedor = new Proveedor
            {
                Nombre = NombreEntry.Text,
                RUC = RUCEntry.Text
            };

            await App.Database.SaveProveedorAsync(nuevoProveedor);

            NombreEntry.Text = "";
            RUCEntry.Text = "";

            proveedorSeleccionado = null;

            LoadProveedores();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo guardar el proveedor: {ex.Message}", "OK");
        }
    }

    private void ProveedoresListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        proveedorSeleccionado = e.SelectedItem as Proveedor;

        if (proveedorSeleccionado != null)
        {
            NombreEntry.Text = proveedorSeleccionado.Nombre;
            RUCEntry.Text = proveedorSeleccionado.RUC;
        }
    }

    private void ProveedoresListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedProveedor = e.CurrentSelection.FirstOrDefault() as Proveedor;
        if (selectedProveedor != null)
        {
            NombreEntry.Text = selectedProveedor.Nombre;
            RUCEntry.Text = selectedProveedor.RUC;
        }
    }


    private async void ActualizarButton_Clicked(object sender, EventArgs e)
    {
        if (proveedorSeleccionado == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Seleccione un proveedor para actualizar", "OK");
            return;
        }

        proveedorSeleccionado.Nombre = NombreEntry.Text;
        proveedorSeleccionado.RUC = RUCEntry.Text;

        try
        {
            await App.Database.SaveProveedorAsync(proveedorSeleccionado);

            await Application.Current.MainPage.DisplayAlert("Éxito", "Proveedor actualizado correctamente", "OK");

            NombreEntry.Text = "";
            RUCEntry.Text = "";
            proveedorSeleccionado = null;

            LoadProveedores();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo actualizar el proveedor: {ex.Message}", "OK");
        }
    }

    private async void EliminarButton_Clicked(object sender, EventArgs e)
    {
        if (proveedorSeleccionado == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Seleccione un proveedor para eliminar", "OK");
            return;
        }

        var confirm = await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Está seguro de eliminar a {proveedorSeleccionado.Nombre}?", "Sí", "No");
        if (confirm)
        {
            try
            {
                await App.Database.DeleteProveedorAsync(proveedorSeleccionado);

                NombreEntry.Text = "";
                RUCEntry.Text = "";
                proveedorSeleccionado = null;

                LoadProveedores();
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo eliminar el proveedor: {ex.Message}", "OK");
            }
        }
    }
}
