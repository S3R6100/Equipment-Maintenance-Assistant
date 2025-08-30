using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Equipment_Maintenance_Assistant.Views;

public partial class ProformasPage : ContentView
{
    private Proforma proformaSeleccionada;
    private List<Cliente> clientes;

    public ProformasPage()
    {
        InitializeComponent();
        CargarClientes();
        LoadProformas();
    }

    private async void CargarClientes()
    {
        clientes = await App.Database.GetClientesAsync();
        ClientesPicker.ItemsSource = clientes.Select(c => c.Nombre).ToList();

        if (clientes.Count == 0)
        {
            bool agregar = await Application.Current.MainPage.DisplayAlert("Aviso", "No hay clientes registrados. ¿Quieres agregar uno ahora?", "Sí", "No");
            if (agregar)
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Por favor agrega clientes desde el módulo Clientes.", "OK");
            }
        }
    }

    private async void LoadProformas()
    {
        var proformas = await App.Database.GetProformasAsync();
        var clientes = await App.Database.GetClientesAsync();

        // Enriquecer con NombreCliente
        foreach (var p in proformas)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == p.ClienteId);
            p.NombreCliente = cliente?.Nombre ?? "(Sin cliente)";
        }

        ProformasListView.ItemsSource = proformas;
    }


    // -----------------------
    // Helper: parse robusto
    // -----------------------
    private bool TryParseDecimalFromString(string input, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // limpiezas básicas
        var s = input.Trim();
        s = s.Replace("$", "").Replace(" ", "").Replace("USD", "", StringComparison.OrdinalIgnoreCase);

        // intentos múltiples para soportar formatos: "1000.00", "1,000.00", "1000,00", "$1.000,00", etc.
        // 1) Try direct invariant
        if (decimal.TryParse(s, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.InvariantCulture, out value))
            return true;

        // 2) Try current culture
        if (decimal.TryParse(s, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.CurrentCulture, out value))
            return true;

        // 3) Reemplaza comas por puntos y reintenta (ej: "17,85" -> "17.85")
        var alt = s.Replace(",", ".");
        if (decimal.TryParse(alt, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.InvariantCulture, out value))
            return true;

        // 4) Elimina puntos (miles) y cambia coma por punto (ej: "1.234,56" -> "1234.56")
        alt = s.Replace(".", "").Replace(",", ".");
        if (decimal.TryParse(alt, NumberStyles.Number | NumberStyles.AllowCurrencySymbol, CultureInfo.InvariantCulture, out value))
            return true;

        // fallback
        return false;
    }

    // -----------------------
    // Guardar
    // -----------------------
    private async void GuardarButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NumeroProformaEntry.Text) ||
            ClientesPicker.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(ObjetoEntry.Text) ||
            string.IsNullOrWhiteSpace(ValorSinIVAEntry.Text))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Por favor completa todos los campos obligatorios", "OK");
            return;
        }

        if (!TryParseDecimalFromString(ValorSinIVAEntry.Text, out decimal valorSinIVA))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Valor sin IVA inválido", "OK");
            return;
        }

        // Porcentaje IVA opcional (si está vacío, se considera 0)
        decimal porcentajeIVA = 0m;
        if (!string.IsNullOrWhiteSpace(PorcentajeIVAEntry.Text))
        {
            if (!TryParseDecimalFromString(PorcentajeIVAEntry.Text, out porcentajeIVA))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Porcentaje de IVA inválido", "OK");
                return;
            }
        }

        // Calcula valor con IVA redondeado a 2 decimales
        decimal valorConIVA = Math.Round(valorSinIVA * (1 + (porcentajeIVA / 100m)), 2);

        var numeroCompleto = "PR" + NumeroProformaEntry.Text.Trim();
        var clienteSeleccionado = clientes[ClientesPicker.SelectedIndex];

        var nuevaProforma = new Proforma
        {
            NumeroProforma = numeroCompleto,
            ClienteId = clienteSeleccionado.Id,
            Objeto = ObjetoEntry.Text.Trim(),
            ValorSinIVA = valorSinIVA,
            ValorConIVA = valorConIVA
        };

        await App.Database.SaveProformaAsync(nuevaProforma);
        LimpiarCampos();
        LoadProformas();
    }

    private void LimpiarCampos()
    {
        NumeroProformaEntry.Text = "";
        ClientesPicker.SelectedIndex = -1;
        ObjetoEntry.Text = "";
        ValorSinIVAEntry.Text = "";
        PorcentajeIVAEntry.Text = "";
        ValorConIVAEntry.Text = "";
        proformaSeleccionada = null;
    }

    private void ProformasListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        proformaSeleccionada = e.SelectedItem as Proforma;
        if (proformaSeleccionada != null)
        {
            // Quitar "PR" para mostrar en el Entry editable
            if (proformaSeleccionada.NumeroProforma?.StartsWith("PR") == true)
                NumeroProformaEntry.Text = proformaSeleccionada.NumeroProforma.Substring(2);
            else
                NumeroProformaEntry.Text = proformaSeleccionada.NumeroProforma;

            // Buscar índice cliente en la lista para seleccionarlo en Picker
            var indiceCliente = clientes.FindIndex(c => c.Id == proformaSeleccionada.ClienteId);
            ClientesPicker.SelectedIndex = indiceCliente;

            ObjetoEntry.Text = proformaSeleccionada.Objeto;

            // Mostrar valores en formato N2 (sin símbolo $ en el Entry)
            ValorSinIVAEntry.Text = proformaSeleccionada.ValorSinIVA.ToString("N2", CultureInfo.CurrentCulture);
            ValorConIVAEntry.Text = proformaSeleccionada.ValorConIVA.ToString("N2", CultureInfo.CurrentCulture);

            // No tenemos el porcentaje guardado; lo dejamos vacío para permitir recalcular si el usuario lo ingresa
            PorcentajeIVAEntry.Text = "";
        }
    }

    private async void ActualizarButton_Clicked(object sender, EventArgs e)
    {
        if (proformaSeleccionada == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Selecciona una proforma para actualizar", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(NumeroProformaEntry.Text) ||
            ClientesPicker.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(ObjetoEntry.Text) ||
            string.IsNullOrWhiteSpace(ValorSinIVAEntry.Text))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Por favor completa todos los campos obligatorios", "OK");
            return;
        }

        if (!TryParseDecimalFromString(ValorSinIVAEntry.Text, out decimal valorSinIVA))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Valor sin IVA inválido", "OK");
            return;
        }

        decimal porcentajeIVA = 0m;
        if (!string.IsNullOrWhiteSpace(PorcentajeIVAEntry.Text))
        {
            if (!TryParseDecimalFromString(PorcentajeIVAEntry.Text, out porcentajeIVA))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Porcentaje de IVA inválido", "OK");
                return;
            }
        }

        decimal valorConIVA = Math.Round(valorSinIVA * (1 + (porcentajeIVA / 100m)), 2);

        proformaSeleccionada.NumeroProforma = "PR" + NumeroProformaEntry.Text.Trim();
        proformaSeleccionada.ClienteId = clientes[ClientesPicker.SelectedIndex].Id;
        proformaSeleccionada.Objeto = ObjetoEntry.Text.Trim();
        proformaSeleccionada.ValorSinIVA = valorSinIVA;
        proformaSeleccionada.ValorConIVA = valorConIVA;

        await App.Database.SaveProformaAsync(proformaSeleccionada);

        await Application.Current.MainPage.DisplayAlert("Éxito", "Proforma actualizada", "OK");

        LimpiarCampos();
        LoadProformas();
    }

    private async void EliminarButton_Clicked(object sender, EventArgs e)
    {
        if (proformaSeleccionada == null)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Selecciona una proforma para eliminar", "OK");
            return;
        }

        bool confirm = await Application.Current.MainPage.DisplayAlert("Confirmar", $"¿Eliminar la proforma {proformaSeleccionada.NumeroProforma}?", "Sí", "No");
        if (confirm)
        {
            await App.Database.DeleteProformaAsync(proformaSeleccionada);
            LimpiarCampos();
            LoadProformas();
        }
    }

    private async void AgregarCliente_Clicked(object sender, EventArgs e)
    {
        bool agregar = await Application.Current.MainPage.DisplayAlert("Agregar Cliente", "Quieres ir a la pantalla de Clientes para agregar uno?", "Sí", "No");
        if (agregar)
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.ClientesPageWrapperPage());
        }
    }

    // Cuando cambia Valor o % IVA recalcula ValorConIVA (muestra en Entry como N2)
    private void OnValorOrIVAChanged(object sender, TextChangedEventArgs e)
    {
        if (TryParseDecimalFromString(ValorSinIVAEntry.Text, out decimal valorSinIVA) &&
            TryParseDecimalFromString(PorcentajeIVAEntry.Text, out decimal porcentajeIVA))
        {
            var valorConIVA = Math.Round(valorSinIVA * (1 + (porcentajeIVA / 100m)), 2);
            ValorConIVAEntry.Text = valorConIVA.ToString("N2", CultureInfo.CurrentCulture);
        }
        else
        {
            ValorConIVAEntry.Text = "";
        }
    }


}
