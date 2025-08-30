using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Equipment_Maintenance_Assistant.Views
{
    public partial class FacturasPage : ContentView
    {
        private AppDatabase _database;
        private List<Factura> facturas;
        private List<Cliente> clientes;
        private Factura facturaEnEdicion = null;

        public FacturasPage()
        {
            InitializeComponent();

            _database = App.Database;

            // Agregamos "Seleccione..." como primer elemento
            MesPicker.ItemsSource = new List<string> { "Seleccione...", "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" };
            AnioPicker.ItemsSource = new List<string> { "Seleccione..." }
                .Concat(Enumerable.Range(DateTime.Now.Year - 10, 21).Select(y => y.ToString()))
                .ToList();

            // Inicializamos fechas
            FechaPicker.Date = DateTime.Today;
            FechaCobroPicker.Date = DateTime.Today;
            FechaPagoFacturaPicker.Date = DateTime.Today;

            TieneFechaPagoSwitch.IsToggled = false;
            FechaPagoFacturaPicker.IsEnabled = false;

            _ = CargarClientes();
            _ = CargarFacturas();

            EstadoFiltroPicker.Focused += (s, e) =>
            {
                EstadoFiltroPicker.Unfocus();
            };
        }

        private async Task CargarClientes()
        {
            clientes = await _database.GetClientesAsync();
            ClientePicker.ItemsSource = new List<string> { "Seleccione..." }
                .Concat(clientes.Select(c => c.Nombre))
                .ToList();
        }

        private async Task CargarFacturas()
        {
            facturas = await _database.GetFacturasAsync();
            FacturasCollectionView.ItemsSource = facturas;
        }

        private void TieneFechaPagoSwitch_Toggled(object sender, ToggledEventArgs e)
        {
            FechaPagoFacturaPicker.IsEnabled = TieneFechaPagoSwitch.IsToggled;
        }

        private void EstadoFiltroPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EstadoFiltroPicker.SelectedIndex == 0)
            {
                // Mostrar todas las facturas
                FacturasCollectionView.ItemsSource = facturas;
            }
            else if (EstadoFiltroPicker.SelectedItem.ToString() == "Pagadas")
            {
                // Solo las facturas pagadas
                FacturasCollectionView.ItemsSource = facturas
                    .Where(f => f.Estado == "Pagada")
                    .ToList();
            }
            else if (EstadoFiltroPicker.SelectedItem.ToString() == "No Pagadas")
            {
                // Solo las pendientes o atrasadas
                FacturasCollectionView.ItemsSource = facturas
                    .Where(f => f.Estado == "Pendiente" || f.Estado == "Atrasado")
                    .ToList();
            }
        }

        private void ValorOIVATextChanged(object sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(ValorEntry.Text, out decimal valor) && decimal.TryParse(IvaEntry.Text, out decimal ivaPorcentaje))
            {
                decimal iva = valor * (ivaPorcentaje / 100);
                TotalEntry.Text = (valor + iva).ToString("F2");
            }
            else
            {
                TotalEntry.Text = "";
            }
        }

        private void DiasCredito_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(DiasCreditoEntry.Text, out int diasCredito))
            {
                FechaCobroPicker.Date = FechaPicker.Date.AddDays(diasCredito);
            }
        }

        private void FechaPicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            if (int.TryParse(DiasCreditoEntry.Text, out int diasCredito))
            {
                FechaCobroPicker.Date = FechaPicker.Date.AddDays(diasCredito);
            }
        }

        // Guardar o actualizar factura
        private async void GuardarFactura_Clicked(object sender, EventArgs e)
        {
            // Validación de campos
            if (ClientePicker.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(NumeroFacturaEntry.Text) ||
                MesPicker.SelectedIndex <= 0 ||
                AnioPicker.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(ObjetoEntry.Text) ||
                string.IsNullOrWhiteSpace(ValorEntry.Text) ||
                string.IsNullOrWhiteSpace(IvaEntry.Text) ||
                string.IsNullOrWhiteSpace(DiasCreditoEntry.Text))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Completa todos los campos y selecciona opciones válidas.", "OK");
                return;
            }

            // Validación numérica
            if (!decimal.TryParse(ValorEntry.Text, out decimal valor) ||
                !decimal.TryParse(IvaEntry.Text, out decimal ivaPorcentaje) ||
                !int.TryParse(DiasCreditoEntry.Text, out int diasCredito))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Datos numéricos inválidos.", "OK");
                return;
            }

            decimal iva = valor * (ivaPorcentaje / 100);
            decimal total = valor + iva;
            DateTime fechaCobro = FechaPicker.Date.AddDays(diasCredito);
            DateTime? fechaPago = TieneFechaPagoSwitch.IsToggled ? FechaPagoFacturaPicker.Date : (DateTime?)null;

            string estado;
            if (!fechaPago.HasValue && fechaCobro < DateTime.Today) estado = "Atrasado";
            else if (fechaPago.HasValue) estado = "Pagada";
            else estado = "Pendiente";

            // Cliente seleccionado
            var clienteSeleccionado = clientes[ClientePicker.SelectedIndex - 1];

            if (facturaEnEdicion != null)
            {
                // Actualizar factura existente
                facturaEnEdicion.NumeroFactura = NumeroFacturaEntry.Text.Trim();
                facturaEnEdicion.Periodo = $"{MesPicker.SelectedItem}/{AnioPicker.SelectedItem}";
                facturaEnEdicion.Fecha = FechaPicker.Date;
                facturaEnEdicion.Objeto = ObjetoEntry.Text.Trim();
                facturaEnEdicion.DiasCredito = diasCredito;
                facturaEnEdicion.FechaCobro = fechaCobro;
                facturaEnEdicion.FechaPagoFactura = fechaPago;
                facturaEnEdicion.Valor = valor;
                facturaEnEdicion.Iva = iva;
                facturaEnEdicion.Total = total;
                facturaEnEdicion.Estado = estado;
                facturaEnEdicion.ClienteId = clienteSeleccionado.Id;
                facturaEnEdicion.ClienteNombre = clienteSeleccionado.Nombre;

                await _database.SaveFacturaAsync(facturaEnEdicion);
                facturaEnEdicion = null;
            }
            else
            {
                // Nueva factura
                var nuevaFactura = new Factura
                {
                    NumeroFactura = NumeroFacturaEntry.Text.Trim(),
                    Periodo = $"{MesPicker.SelectedItem}/{AnioPicker.SelectedItem}",
                    Fecha = FechaPicker.Date,
                    Objeto = ObjetoEntry.Text.Trim(),
                    DiasCredito = diasCredito,
                    FechaCobro = fechaCobro,
                    FechaPagoFactura = fechaPago,
                    Valor = valor,
                    Iva = iva,
                    Total = total,
                    Estado = estado,
                    ClienteId = clienteSeleccionado.Id,
                    ClienteNombre = clienteSeleccionado.Nombre
                };

                await _database.SaveFacturaAsync(nuevaFactura);
            }

            LimpiarCampos();
            await CargarFacturas();
        }

        // Editar factura desde CollectionView
        private void EditarFactura_Clicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Factura factura)
            {
                facturaEnEdicion = factura;

                ClientePicker.SelectedIndex = clientes.FindIndex(c => c.Id == factura.ClienteId) + 1;
                NumeroFacturaEntry.Text = factura.NumeroFactura;

                var periodoParts = factura.Periodo.Split('/');
                if (periodoParts.Length == 2)
                {
                    MesPicker.SelectedItem = periodoParts[0];
                    AnioPicker.SelectedItem = periodoParts[1];
                }

                FechaPicker.Date = factura.Fecha;
                ObjetoEntry.Text = factura.Objeto;
                DiasCreditoEntry.Text = factura.DiasCredito.ToString();
                FechaCobroPicker.Date = factura.FechaCobro;

                if (factura.FechaPagoFactura.HasValue)
                {
                    TieneFechaPagoSwitch.IsToggled = true;
                    FechaPagoFacturaPicker.IsEnabled = true;
                    FechaPagoFacturaPicker.Date = factura.FechaPagoFactura.Value;
                }
                else
                {
                    TieneFechaPagoSwitch.IsToggled = false;
                    FechaPagoFacturaPicker.IsEnabled = false;
                }

                ValorEntry.Text = factura.Valor.ToString("F2");
                IvaEntry.Text = (factura.Valor > 0 ? (factura.Iva / factura.Valor * 100).ToString("F2") : "0");
                TotalEntry.Text = factura.Total.ToString("F2");
            }
        }

        // Eliminar factura desde CollectionView
        private async void EliminarFactura_Clicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Factura factura)
            {
                bool confirm = await Application.Current.MainPage.DisplayAlert(
                    "Confirmar eliminación",
                    $"¿Seguro que deseas eliminar la factura {factura.NumeroFactura}?",
                    "Sí", "No");

                if (confirm)
                {
                    await _database.DeleteFacturaAsync(factura);
                    await CargarFacturas();
                }
            }
        }

        private void LimpiarCampos_Clicked(object sender, EventArgs e) => LimpiarCampos();

        private void LimpiarCampos()
        {
            ClientePicker.SelectedIndex = 0;
            NumeroFacturaEntry.Text = "";
            MesPicker.SelectedIndex = 0;
            AnioPicker.SelectedIndex = 0;
            FechaPicker.Date = DateTime.Today;
            ObjetoEntry.Text = "";
            DiasCreditoEntry.Text = "";
            FechaCobroPicker.Date = DateTime.Today;
            TieneFechaPagoSwitch.IsToggled = false;
            FechaPagoFacturaPicker.Date = DateTime.Today;
            FechaPagoFacturaPicker.IsEnabled = false;
            ValorEntry.Text = "";
            IvaEntry.Text = "";
            TotalEntry.Text = "";
            facturaEnEdicion = null;
        }
    }
}
