using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Equipment_Maintenance_Assistant.Views
{
    public partial class RecibosPage : ContentView
    {
        private AppDatabase _database;
        private List<Recibo> recibos;
        private List<Cliente> clientes;
        private Recibo reciboEditando;

        public RecibosPage()
        {
            InitializeComponent();
            _database = App.Database;

            MesPicker.ItemsSource = new List<string> { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" };
            AnioPicker.ItemsSource = Enumerable.Range(DateTime.Now.Year - 10, 21).Select(y => y.ToString()).ToList();

            FechaPicker.Date = DateTime.Today;
            FechaCobroPicker.Date = DateTime.Today;
            FechaPagoReciboPicker.Date = DateTime.Today;

            TieneFechaPagoSwitch.IsToggled = false;
            FechaPagoReciboPicker.IsEnabled = false;

            _ = CargarClientes();
            _ = CargarRecibos();

            EstadoFiltroPicker.Focused += (s, e) =>
            {
                EstadoFiltroPicker.Unfocus();
            };
        }

        private async Task CargarClientes()
        {
            clientes = await _database.GetClientesAsync();
            ClientePicker.ItemsSource = clientes.Select(c => c.Nombre).ToList();
        }

        private async Task CargarRecibos()
        {
            recibos = await _database.GetRecibosAsync();
            RecibosCollectionView.ItemsSource = recibos;
        }

        private void TieneFechaPagoSwitch_Toggled(object sender, ToggledEventArgs e)
        {
            FechaPagoReciboPicker.IsEnabled = TieneFechaPagoSwitch.IsToggled;
        }

        private void EstadoFiltroPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EstadoFiltroPicker.SelectedIndex == 0)
            {
                // Opción "Todos"
                RecibosCollectionView.ItemsSource = recibos;
            }
            else
            {
                string estadoSeleccionado = EstadoFiltroPicker.SelectedItem.ToString();

                if (estadoSeleccionado == "Pagadas")
                {
                    // Solo mostrar recibos con estado "Pagada"
                    RecibosCollectionView.ItemsSource = recibos
                        .Where(r => r.Estado == "Pagada")
                        .ToList();
                }
                else if (estadoSeleccionado == "No Pagadas")
                {
                    // Mostrar recibos con estado "Pendiente" o "Atrasada"
                    RecibosCollectionView.ItemsSource = recibos
                        .Where(f => f.Estado == "Pendiente" || f.Estado == "Atrasado")
                        .ToList();
                }
            }
        }

        private void Valor_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(ValorEntry.Text, out decimal valor))
                TotalEntry.Text = valor.ToString("F2");
            else
                TotalEntry.Text = "";
        }

        private void DiasCredito_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(DiasCreditoEntry.Text, out int diasCredito))
                FechaCobroPicker.Date = FechaPicker.Date.AddDays(diasCredito);
        }

        private void FechaPicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            if (int.TryParse(DiasCreditoEntry.Text, out int diasCredito))
                FechaCobroPicker.Date = FechaPicker.Date.AddDays(diasCredito);
        }

        private async void GuardarRecibo_Clicked(object sender, EventArgs e)
        {
            if (ClientePicker.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(NumeroReciboEntry.Text) ||
                MesPicker.SelectedIndex == -1 || AnioPicker.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(ObjetoEntry.Text) ||
                string.IsNullOrWhiteSpace(ValorEntry.Text) ||
                string.IsNullOrWhiteSpace(DiasCreditoEntry.Text))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Completa todos los campos.", "OK");
                return;
            }

            if (!decimal.TryParse(ValorEntry.Text, out decimal valor) ||
                !int.TryParse(DiasCreditoEntry.Text, out int diasCredito))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Datos numéricos inválidos.", "OK");
                return;
            }

            decimal total = valor;
            DateTime fechaCobro = FechaPicker.Date.AddDays(diasCredito);
            DateTime? fechaPago = TieneFechaPagoSwitch.IsToggled ? FechaPagoReciboPicker.Date : (DateTime?)null;

            string estado;
            if (!fechaPago.HasValue && fechaCobro < DateTime.Today)
                estado = "Atrasado";
            else if (fechaPago.HasValue)
                estado = "Pagada";
            else
                estado = "Pendiente";

            var clienteSeleccionado = clientes[ClientePicker.SelectedIndex];

            if (reciboEditando == null)
            {
                var nuevoRecibo = new Recibo
                {
                    ClienteId = clienteSeleccionado.Id,
                    ClienteNombre = clienteSeleccionado.Nombre,
                    NumeroRecibo = NumeroReciboEntry.Text.Trim(),
                    Periodo = $"{MesPicker.SelectedItem}/{AnioPicker.SelectedItem}",
                    Fecha = FechaPicker.Date,
                    Objeto = ObjetoEntry.Text.Trim(),
                    DiasCredito = diasCredito,
                    FechaCobro = fechaCobro,
                    FechaPagoRecibo = fechaPago,
                    Valor = valor,
                    Total = total,
                    Estado = estado
                };

                await _database.SaveReciboAsync(nuevoRecibo);
            }
            else
            {
                reciboEditando.ClienteId = clienteSeleccionado.Id;
                reciboEditando.ClienteNombre = clienteSeleccionado.Nombre;
                reciboEditando.NumeroRecibo = NumeroReciboEntry.Text.Trim();
                reciboEditando.Periodo = $"{MesPicker.SelectedItem}/{AnioPicker.SelectedItem}";
                reciboEditando.Fecha = FechaPicker.Date;
                reciboEditando.Objeto = ObjetoEntry.Text.Trim();
                reciboEditando.DiasCredito = diasCredito;
                reciboEditando.FechaCobro = fechaCobro;
                reciboEditando.FechaPagoRecibo = fechaPago;
                reciboEditando.Valor = valor;
                reciboEditando.Total = total;
                reciboEditando.Estado = estado;

                await _database.SaveReciboAsync(reciboEditando);
                reciboEditando = null;
            }

            LimpiarCampos();
            await CargarRecibos();
        }

        private void LimpiarCampos_Clicked(object sender, EventArgs e) => LimpiarCampos();

        private void LimpiarCampos()
        {
            ClientePicker.SelectedIndex = -1;
            NumeroReciboEntry.Text = "";
            MesPicker.SelectedIndex = -1;
            AnioPicker.SelectedIndex = -1;
            FechaPicker.Date = DateTime.Today;
            ObjetoEntry.Text = "";
            DiasCreditoEntry.Text = "";
            FechaCobroPicker.Date = DateTime.Today;
            TieneFechaPagoSwitch.IsToggled = false;
            FechaPagoReciboPicker.Date = DateTime.Today;
            FechaPagoReciboPicker.IsEnabled = false;
            ValorEntry.Text = "";
            TotalEntry.Text = "";
            reciboEditando = null;
        }

        private void EditarRecibo_Clicked(object sender, EventArgs e)
        {
            var recibo = (sender as Button).CommandParameter as Recibo;
            if (recibo == null) return;

            reciboEditando = recibo;

            ClientePicker.SelectedIndex = clientes.FindIndex(c => c.Id == recibo.ClienteId);
            NumeroReciboEntry.Text = recibo.NumeroRecibo;
            var periodo = recibo.Periodo.Split('/');
            MesPicker.SelectedItem = periodo[0];
            AnioPicker.SelectedItem = periodo[1];
            FechaPicker.Date = recibo.Fecha;
            ObjetoEntry.Text = recibo.Objeto;
            DiasCreditoEntry.Text = recibo.DiasCredito.ToString();
            FechaCobroPicker.Date = recibo.FechaCobro;
            if (recibo.FechaPagoRecibo.HasValue)
            {
                TieneFechaPagoSwitch.IsToggled = true;
                FechaPagoReciboPicker.IsEnabled = true;
                FechaPagoReciboPicker.Date = recibo.FechaPagoRecibo.Value;
            }
            else
            {
                TieneFechaPagoSwitch.IsToggled = false;
                FechaPagoReciboPicker.IsEnabled = false;
            }
            ValorEntry.Text = recibo.Valor.ToString("F2");
            TotalEntry.Text = recibo.Total.ToString("F2");
        }

        private async void EliminarRecibo_Clicked(object sender, EventArgs e)
        {
            var recibo = (sender as Button).CommandParameter as Recibo;
            if (recibo == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Eliminar el recibo {recibo.NumeroRecibo}?", "Sí", "No");
            if (confirm)
            {
                await _database.DeleteReciboAsync(recibo);
                await CargarRecibos();
            }
        }
    }
}
