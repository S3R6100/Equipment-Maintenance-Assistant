using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;

namespace Equipment_Maintenance_Assistant.Views;

public partial class ClientesPage : ContentView
{
    private Cliente clienteSeleccionado;

    public ClientesPage()
    {
        InitializeComponent();
        LoadClientes();
    }

    private async void LoadClientes()
    {
        try
        {
            var clientes = await App.Database.GetClientesAsync();
            ClientesListView.ItemsSource = clientes;
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error al cargar clientes", ex.Message, "OK");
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
            var nuevoCliente = new Cliente
            {
                Nombre = NombreEntry.Text,
                RUC = RUCEntry.Text
            };

            await App.Database.SaveClienteAsync(nuevoCliente);

            NombreEntry.Text = "";
            RUCEntry.Text = "";

            clienteSeleccionado = null;

            LoadClientes();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo guardar el cliente: {ex.Message}", "OK");
        }
    }

    private void ClientesListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        clienteSeleccionado = e.SelectedItem as Cliente;

        if (clienteSeleccionado != null)
        {
            NombreEntry.Text = clienteSeleccionado.Nombre;
            RUCEntry.Text = clienteSeleccionado.RUC;
        }
    }

    private void ClientesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedCliente = e.CurrentSelection.FirstOrDefault() as Cliente;
        if (selectedCliente != null)
        {
            NombreEntry.Text = selectedCliente.Nombre;
            RUCEntry.Text = selectedCliente.RUC;
        }
    }


    private async void ActualizarButton_Clicked(object sender, EventArgs e)
    {
        if (clienteSeleccionado == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Seleccione un cliente para actualizar", "OK");
            return;
        }

        clienteSeleccionado.Nombre = NombreEntry.Text;
        clienteSeleccionado.RUC = RUCEntry.Text;

        await App.Database.SaveClienteAsync(clienteSeleccionado);

        await Application.Current.MainPage.DisplayAlert("Éxito", "Cliente actualizado correctamente", "OK");

        NombreEntry.Text = "";
        RUCEntry.Text = "";
        clienteSeleccionado = null;

        LoadClientes();
    }

    private async void EliminarButton_Clicked(object sender, EventArgs e)
    {
        if (clienteSeleccionado == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Seleccione un cliente para eliminar", "OK");
            return;
        }

        var confirm = await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Está seguro de eliminar a {clienteSeleccionado.Nombre}?", "Sí", "No");
        if (confirm)
        {
            await App.Database.DeleteClienteAsync(clienteSeleccionado);

            NombreEntry.Text = "";
            RUCEntry.Text = "";
            clienteSeleccionado = null;

            LoadClientes();
        }
    }
}
