using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Equipment_Maintenance_Assistant.Views;

public partial class PagosPage : ContentView
{
    private AppDatabase _database;
    private List<OrdenDeTrabajo> _ordenes;
    private List<Pago> _pagos;

    public PagosPage()
    {
        InitializeComponent();

        _database = App.Database;

        // Inicializar controles
        FechaPagoPicker.Date = DateTime.Today;
        OrdenesPicker.IsEnabled = false;

        CargarOrdenes();
        CargarPagos();
    }

    private async void CargarOrdenes()
    {
        _ordenes = await _database.GetOrdenesDeTrabajoAsync();
        OrdenesPicker.ItemsSource = _ordenes.Select(o => o.NumeroOrden).ToList();
    }

    private async void CargarPagos()
    {
        _pagos = await _database.GetPagosAsync();
        PagosCollectionView.ItemsSource = _pagos;
    }

    private void RelacionadoCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        bool relacionado = e.Value;
        OrdenesPicker.IsEnabled = relacionado;
        // Si desmarcan, desbloquear las entradas manuales
        PeriodoEntry.IsEnabled = !relacionado;
        ClienteEntry.IsEnabled = !relacionado;
        ObjetoEntry.IsEnabled = !relacionado;

        if (!relacionado)
        {
            OrdenesPicker.SelectedIndex = -1;
            PeriodoEntry.Text = string.Empty;
            ClienteEntry.Text = string.Empty;
            ObjetoEntry.Text = string.Empty;
        }
    }

    private async void OrdenesPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (OrdenesPicker.SelectedIndex == -1) return;

        var orden = _ordenes[OrdenesPicker.SelectedIndex];
        if (orden == null) return;

        // Rellenar Cliente (obtener nombre del cliente)
        var cliente = await _database.GetClienteByIdAsync(orden.ClienteId);
        ClienteEntry.Text = cliente?.Nombre ?? "Desconocido";

        // Rellenar Objeto desde la orden
        ObjetoEntry.Text = orden.Objeto ?? string.Empty;

        // Rellenar Periodo: usar FechaCreacion (MM/yyyy) si no tienes campo periodo
        if (orden.FechaCreacion != DateTime.MinValue)
            PeriodoEntry.Text = orden.FechaCreacion.ToString("MM/yyyy");
        else
            PeriodoEntry.Text = DateTime.Today.ToString("MM/yyyy");

        // Al estar relacionado, deshabilitar edición manual de esos campos
        PeriodoEntry.IsEnabled = false;
        ClienteEntry.IsEnabled = false;
        ObjetoEntry.IsEnabled = false;
    }

    private void TipoPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (TipoPicker.SelectedIndex == -1)
        {
            NumeroTipoLabel.Text = "Número (según tipo)";
            return;
        }

        var tipo = TipoPicker.Items[TipoPicker.SelectedIndex];
        NumeroTipoLabel.Text = $"Número de {tipo}";
    }

    private async void GuardarPago_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NumeroFacturaEntry.Text))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingrese número de factura", "OK");
                return;
            }

            if (!decimal.TryParse(ValorPagoEntry.Text, out decimal valor))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Ingrese un valor numérico para el pago", "OK");
                return;
            }

            string tipo = TipoPicker.SelectedIndex != -1 ? TipoPicker.Items[TipoPicker.SelectedIndex] : null;
            if (string.IsNullOrWhiteSpace(tipo))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Seleccione un tipo de pago", "OK");
                return;
            }

            int? ordenId = null;
            if (RelacionadoCheckBox.IsChecked)
            {
                if (OrdenesPicker.SelectedIndex == -1)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Seleccione la orden relacionada", "OK");
                    return;
                }
                ordenId = _ordenes[OrdenesPicker.SelectedIndex].Id;
            }

            var pago = new Pago
            {
                NumeroFactura = NumeroFacturaEntry.Text.Trim(),
                RelacionConOrden = RelacionadoCheckBox.IsChecked,
                OrdenDeTrabajoId = ordenId,
                ValorPago = valor,
                Tipo = tipo,
                NumeroTipo = NumeroTipoEntry.Text?.Trim(),
                Periodo = PeriodoEntry.Text?.Trim(),
                Cliente = ClienteEntry.Text?.Trim(),
                Objeto = ObjetoEntry.Text?.Trim(),
                FechaPago = FechaPagoPicker.Date
            };

            await _database.SavePagoAsync(pago);

            await Application.Current.MainPage.DisplayAlert("Éxito", "Pago guardado correctamente", "OK");

            LimpiarCampos();
            CargarPagos();
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void Limpiar_Clicked(object sender, EventArgs e)
    {
        LimpiarCampos();
    }

    private void LimpiarCampos()
    {
        NumeroFacturaEntry.Text = string.Empty;
        RelacionadoCheckBox.IsChecked = false;
        OrdenesPicker.SelectedIndex = -1;
        ValorPagoEntry.Text = string.Empty;
        TipoPicker.SelectedIndex = -1;
        NumeroTipoEntry.Text = string.Empty;
        PeriodoEntry.Text = string.Empty;
        ClienteEntry.Text = string.Empty;
        ObjetoEntry.Text = string.Empty;
        FechaPagoPicker.Date = DateTime.Today;

        PeriodoEntry.IsEnabled = true;
        ClienteEntry.IsEnabled = true;
        ObjetoEntry.IsEnabled = true;
    }
}
