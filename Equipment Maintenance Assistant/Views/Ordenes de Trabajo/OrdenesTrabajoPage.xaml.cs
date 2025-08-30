using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Equipment_Maintenance_Assistant.Views;

public partial class OrdenesTrabajoPage : ContentView
{
    private OrdenDeTrabajo ordenSeleccionada;
    private List<Cliente> clientes;
    private readonly AppDatabase _database;

    public OrdenesTrabajoPage()
    {
        InitializeComponent();
        _database = App.Database;

        FechaInicioPicker.Date = DateTime.Today;
        FechaEstimadaFinPicker.Date = DateTime.Today;
        FechaFinPicker.Date = DateTime.Today;

        CargarClientes();
        CargarOrdenes();

        MessagingCenter.Subscribe<GastosPage>(this, "ActualizarOrdenes", (sender) => CargarOrdenes());
    }

    private async void CargarClientes()
    {
        clientes = await _database.GetClientesAsync();
        ClientePicker.ItemsSource = clientes.Select(c => c.Nombre).ToList();

        if (clientes.Count == 0)
        {
            bool agregar = await Application.Current.MainPage.DisplayAlert("Aviso", "No hay clientes registrados. ¿Quieres agregar uno ahora?", "Sí", "No");
            if (agregar)
                await Application.Current.MainPage.DisplayAlert("Info", "Por favor agrega clientes desde el módulo Clientes.", "OK");
        }
    }

    private async void CargarOrdenes()
    {
        var ordenes = await _database.GetOrdenesDeTrabajoAsync();

        foreach (var orden in ordenes)
        {
            var cliente = await _database.GetClienteByIdAsync(orden.ClienteId);
            orden.ClienteNombre = cliente?.Nombre ?? "Desconocido";

            orden.GastoAcumuladoNeto = await _database.CalcularGastoAcumuladoSinIVA(orden.Id);
            orden.GastoAcumuladoConIVA = await _database.CalcularGastoAcumuladoConIVA(orden.Id);

            orden.Situacion = CalcularSituacion(orden);
            orden.Alerta = orden.GastoAcumuladoNeto > (orden.ValorSinIVA * 0.7m);
        }

        OrdenesCollectionView.ItemsSource = ordenes;
    }

    private string CalcularSituacion(OrdenDeTrabajo orden)
    {
        var hoy = DateTime.Today;

        if (orden.FechaFin.HasValue && orden.FechaFin.Value <= orden.FechaEstimadaFin)
            return "Finalizada a Tiempo";
        if (orden.FechaFin.HasValue && orden.FechaFin.Value > orden.FechaEstimadaFin)
            return "Finalizada con Retraso";
        if (!orden.FechaFin.HasValue && hoy > orden.FechaEstimadaFin)
            return "Atrasada";

        return "En Ejecución";
    }

    private async void GuardarButton_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos(out decimal valorSinIVA, out decimal valorConIVA))
            return;

        var clienteSeleccionado = clientes[ClientePicker.SelectedIndex];

        var nuevaOrden = new OrdenDeTrabajo
        {
            NumeroOrden = "OT" + NumeroOrdenEntry.Text.Trim(),
            ClienteId = clienteSeleccionado.Id,
            Objeto = ObjetoEntry.Text,
            ValorSinIVA = valorSinIVA,
            ValorConIVA = valorConIVA,
            FechaCreacion = DateTime.Today,
            FechaInicio = FechaInicioPicker.Date,
            FechaEstimadaFin = FechaEstimadaFinPicker.Date,
            FechaFin = FechaFinPicker.Date,
            Situacion = "",
            GastoAcumuladoNeto = 0,
            GastoAcumuladoConIVA = 0,
            Alerta = false
        };

        await _database.SaveOrdenDeTrabajoAsync(nuevaOrden);
        await Application.Current.MainPage.DisplayAlert("Éxito", "Orden guardada correctamente.", "OK");

        LimpiarCampos();
        CargarOrdenes();
    }

    private bool ValidarCampos(out decimal valorSinIVA, out decimal valorConIVA)
    {
        valorSinIVA = 0;
        valorConIVA = 0;

        if (ClientePicker.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(NumeroOrdenEntry.Text) ||
            string.IsNullOrWhiteSpace(ObjetoEntry.Text) ||
            string.IsNullOrWhiteSpace(ValorSinIVAEntry.Text) ||
            string.IsNullOrWhiteSpace(ValorConIVAEntry.Text))
        {
            Application.Current.MainPage.DisplayAlert("Error", "Por favor completa todos los campos", "OK");
            return false;
        }

        if (!decimal.TryParse(ValorSinIVAEntry.Text, out valorSinIVA) ||
            !decimal.TryParse(ValorConIVAEntry.Text, out valorConIVA))
        {
            Application.Current.MainPage.DisplayAlert("Error", "Los valores deben ser numéricos", "OK");
            return false;
        }

        return true;
    }

    private void LimpiarCampos()
    {
        NumeroOrdenEntry.Text = "";
        ClientePicker.SelectedIndex = -1;
        ObjetoEntry.Text = "";
        ValorSinIVAEntry.Text = "";
        ValorConIVAEntry.Text = "";
        FechaInicioPicker.Date = DateTime.Today;
        FechaEstimadaFinPicker.Date = DateTime.Today;
        FechaFinPicker.Date = DateTime.Today;
        ordenSeleccionada = null;
    }

    private void OrdenesCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ordenSeleccionada = e.CurrentSelection.FirstOrDefault() as OrdenDeTrabajo;

        if (ordenSeleccionada != null)
        {
            NumeroOrdenEntry.Text = ordenSeleccionada.NumeroOrden.StartsWith("OT") ? ordenSeleccionada.NumeroOrden[2..] : ordenSeleccionada.NumeroOrden;

            ClientePicker.SelectedIndex = clientes.FindIndex(c => c.Id == ordenSeleccionada.ClienteId);
            ObjetoEntry.Text = ordenSeleccionada.Objeto;
            ValorSinIVAEntry.Text = ordenSeleccionada.ValorSinIVA.ToString("N2");
            ValorConIVAEntry.Text = ordenSeleccionada.ValorConIVA.ToString("N2");

            FechaInicioPicker.Date = ordenSeleccionada.FechaInicio == DateTime.MinValue ? DateTime.Today : ordenSeleccionada.FechaInicio;
            FechaEstimadaFinPicker.Date = ordenSeleccionada.FechaEstimadaFin == DateTime.MinValue ? DateTime.Today : ordenSeleccionada.FechaEstimadaFin;
            FechaFinPicker.Date = ordenSeleccionada.FechaFin ?? DateTime.Today;
        }
    }

    private async void ActualizarButton_Clicked(object sender, EventArgs e)
    {
        if (ordenSeleccionada == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Selecciona una orden para actualizar", "OK");
            return;
        }

        if (!ValidarCampos(out decimal valorSinIVA, out decimal valorConIVA))
            return;

        var clienteSeleccionado = clientes[ClientePicker.SelectedIndex];

        ordenSeleccionada.NumeroOrden = "OT" + NumeroOrdenEntry.Text.Trim();
        ordenSeleccionada.ClienteId = clienteSeleccionado.Id;
        ordenSeleccionada.Objeto = ObjetoEntry.Text;
        ordenSeleccionada.ValorSinIVA = valorSinIVA;
        ordenSeleccionada.ValorConIVA = valorConIVA;
        ordenSeleccionada.FechaInicio = FechaInicioPicker.Date;
        ordenSeleccionada.FechaEstimadaFin = FechaEstimadaFinPicker.Date;
        ordenSeleccionada.FechaFin = FechaFinPicker.Date;

        ordenSeleccionada.Situacion = CalcularSituacion(ordenSeleccionada);
        ordenSeleccionada.Alerta = ordenSeleccionada.GastoAcumuladoNeto > (ordenSeleccionada.ValorSinIVA * 0.7m);

        await _database.SaveOrdenDeTrabajoAsync(ordenSeleccionada);
        await Application.Current.MainPage.DisplayAlert("Éxito", "Orden actualizada correctamente", "OK");

        LimpiarCampos();
        CargarOrdenes();
    }

    private async void EliminarButton_Clicked(object sender, EventArgs e)
    {
        if (ordenSeleccionada == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Selecciona una orden para eliminar", "OK");
            return;
        }

        if (await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Eliminar la orden {ordenSeleccionada.NumeroOrden}?", "Sí", "No"))
        {
            await _database.DeleteOrdenDeTrabajoAsync(ordenSeleccionada);
            LimpiarCampos();
            CargarOrdenes();
        }
    }

    private async void AgregarCliente_Clicked(object sender, EventArgs e)
    {
        if (await Application.Current.MainPage.DisplayAlert("Agregar Cliente", "¿Quieres ir a la pantalla de Clientes para agregar uno?", "Sí", "No"))
            await Application.Current.MainPage.Navigation.PushAsync(new ClientesPageWrapperPage());
    }

    private void EditarOrden_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is OrdenDeTrabajo orden)
        {
            ordenSeleccionada = orden;

            NumeroOrdenEntry.Text = orden.NumeroOrden.StartsWith("OT") ? orden.NumeroOrden[2..] : orden.NumeroOrden;
            ClientePicker.SelectedIndex = clientes.FindIndex(c => c.Id == orden.ClienteId);
            ObjetoEntry.Text = orden.Objeto;
            ValorSinIVAEntry.Text = orden.ValorSinIVA.ToString("N2");
            ValorConIVAEntry.Text = orden.ValorConIVA.ToString("N2");

            FechaInicioPicker.Date = orden.FechaInicio == DateTime.MinValue ? DateTime.Today : orden.FechaInicio;
            FechaEstimadaFinPicker.Date = orden.FechaEstimadaFin == DateTime.MinValue ? DateTime.Today : orden.FechaEstimadaFin;
            FechaFinPicker.Date = orden.FechaFin ?? DateTime.Today;
        }
    }

    private async void EliminarOrden_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is OrdenDeTrabajo orden)
        {
            if (await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Eliminar la orden {orden.NumeroOrden}?", "Sí", "No"))
            {
                await _database.DeleteOrdenDeTrabajoAsync(orden);
                if (ordenSeleccionada == orden)
                    LimpiarCampos();

                CargarOrdenes();
            }
        }
    }
}
