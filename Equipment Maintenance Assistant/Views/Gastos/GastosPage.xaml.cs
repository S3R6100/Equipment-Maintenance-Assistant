using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;  // Asegúrate de tener esto para MessagingCenter

namespace Equipment_Maintenance_Assistant.Views;

public partial class GastosPage : ContentView
{
    private List<OrdenDeTrabajo> ordenes;
    private List<Gasto> gastos;
    private AppDatabase _database;
    private Gasto gastoSeleccionado;

    public GastosPage()
    {
        InitializeComponent();
        _database = App.Database;
        CargarOrdenes();
        CargarGastos();
        FechaGastoPicker.Date = DateTime.Today;
    }

    private async void CargarOrdenes()
    {
        ordenes = await _database.GetOrdenesDeTrabajoAsync();
        OrdenesPicker.ItemsSource = ordenes.Select(o => o.NumeroOrden).ToList();
    }

    private async void CargarGastos()
    {
        gastos = await _database.GetGastosAsync();
        GastosCollectionView.ItemsSource = gastos;
    }

    private async void GuardarGasto_Clicked(object sender, EventArgs e)
    {
        if (OrdenesPicker.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(NumeroFacturaEntry.Text) ||
            string.IsNullOrWhiteSpace(ProveedorEntry.Text) ||
            string.IsNullOrWhiteSpace(RUCFacturaEntry.Text) ||
            string.IsNullOrWhiteSpace(MaterialEntry.Text) ||
            string.IsNullOrWhiteSpace(GastoSinIVAEntry.Text) ||
            string.IsNullOrWhiteSpace(GastoConIVAEntry.Text))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Completa todos los campos.", "OK");
            return;
        }

        if (!decimal.TryParse(GastoSinIVAEntry.Text, out decimal gastoSinIVA) ||
            !decimal.TryParse(GastoConIVAEntry.Text, out decimal gastoConIVA))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Los gastos deben ser numéricos.", "OK");
            return;
        }

        var nuevoGasto = new Gasto
        {
            FechaGasto = FechaGastoPicker.Date,
            OrdenDeTrabajoId = ordenes[OrdenesPicker.SelectedIndex].Id,
            NumeroFactura = NumeroFacturaEntry.Text.Trim(),
            Proveedor = ProveedorEntry.Text.Trim(),
            RUCFactura = RUCFacturaEntry.Text.Trim(),
            Material = MaterialEntry.Text.Trim(),
            GastoSinIVA = gastoSinIVA,
            GastoConIVA = gastoConIVA
        };

        await _database.SaveGastoAsync(nuevoGasto);
        await ActualizarGastoAcumulado(nuevoGasto.OrdenDeTrabajoId);
        LimpiarCampos();
        CargarGastos();

        // Enviar mensaje para actualizar OrdenesTrabajoPage
        MessagingCenter.Send(this, "ActualizarOrdenes");
    }

    private async Task ActualizarGastoAcumulado(int ordenId)
    {
        var orden = ordenes.FirstOrDefault(o => o.Id == ordenId);
        if (orden != null)
        {
            orden.GastoAcumuladoNeto = await _database.CalcularGastoAcumuladoSinIVA(ordenId);
            orden.GastoAcumuladoConIVA = await _database.CalcularGastoAcumuladoConIVA(ordenId);
            orden.Alerta = orden.GastoAcumuladoNeto > (orden.ValorSinIVA * 0.7m);
            await _database.SaveOrdenDeTrabajoAsync(orden);
        }
    }

    private void LimpiarCampos_Clicked(object sender, EventArgs e)
    {
        LimpiarCampos();
    }

    private void LimpiarCampos()
    {
        FechaGastoPicker.Date = DateTime.Today;
        OrdenesPicker.SelectedIndex = -1;
        NumeroFacturaEntry.Text = "";
        ProveedorEntry.Text = "";
        RUCFacturaEntry.Text = "";
        MaterialEntry.Text = "";
        GastoSinIVAEntry.Text = "";
        GastoConIVAEntry.Text = "";
    }
}
