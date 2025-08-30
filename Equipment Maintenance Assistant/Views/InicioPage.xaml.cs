using Equipment_Maintenance_Assistant.Data;
using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Equipment_Maintenance_Assistant.Views
{
    public partial class InicioPage : ContentView
    {
        private float metaMes;
        private float valorProducido;
        private float valorFacturadoNeto;
        private float valorRecibos;
        private float valorTotalGenerado;

        public InicioPage()
        {
            InitializeComponent();
            CargarDatos();
        }

        private async void CargarDatos()
        {
            var ahora = DateTime.Now;
            lblMes.Text = ahora.ToString("MMMM");
            lblAnio.Text = ahora.Year.ToString();

            // Meta del mes (guardada o default)
            metaMes = Preferences.Get("MetaMes", 6000f);

            // Calcular valores desde BD
            valorFacturadoNeto = (float)await App.Database.GetFacturadoNetoMesAsync(ahora.Month, ahora.Year);
            valorRecibos = (float)await App.Database.GetRecibosMesAsync(ahora.Month, ahora.Year);
            valorProducido = (float)await App.Database.GetProducidoMesAsync(ahora.Month, ahora.Year);

            valorTotalGenerado = valorFacturadoNeto + valorRecibos;

            ActualizarUI();
            progressCircle.Invalidate();
        }

        private void ActualizarUI()
        {
            lblMeta.Text = $"Meta del Mes: {metaMes:N0}$";
            lblProducido.Text = $"Valor Producido: {valorProducido:N0}$";
            lblFacturado.Text = $"Valor Facturado (Neto): {valorFacturadoNeto:N0}$";
            lblRecibos.Text = $"Valor de Recibos: {valorRecibos:N0}$";
            lblTotalGenerado.Text = $"Valor Total Generado: {valorTotalGenerado:N0}$";

            progressCircle.Drawable = new ProgressCircleDrawable(metaMes, valorTotalGenerado);
            progressCircle.Invalidate();
        }

        private async void OnMetaTapped(object sender, EventArgs e)
        {
            string result = await Application.Current.MainPage.DisplayPromptAsync(
                "Editar Meta",
                "Ingrese la nueva meta del mes:",
                initialValue: metaMes.ToString("N0"),
                keyboard: Keyboard.Numeric
            );

            if (float.TryParse(result, out float nuevaMeta) && nuevaMeta > 0)
            {
                metaMes = nuevaMeta;
                Preferences.Set("MetaMes", metaMes);
                ActualizarUI();
            }
        }
    }

    public class ProgressCircleDrawable : IDrawable
    {
        private readonly float meta;
        private readonly float valorTotalGenerado;

        public ProgressCircleDrawable(float meta, float valorTotalGenerado)
        {
            this.meta = meta;
            this.valorTotalGenerado = valorTotalGenerado;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.SaveState();
            try
            {
                float porcentaje = (meta <= 0) ? 0f : Math.Min(valorTotalGenerado / meta, 1f);
                porcentaje = (float)Math.Round(porcentaje, 4);

                float minSide = Math.Min(dirtyRect.Width, dirtyRect.Height);
                float strokeWidth = Math.Max(8f, minSide * 0.08f);
                float radius = minSide / 2f - strokeWidth;
                var center = dirtyRect.Center;

                // Fondo gris
                canvas.StrokeColor = Colors.LightGray;
                canvas.StrokeSize = strokeWidth;
                canvas.DrawCircle(center.X, center.Y, radius);

                // Progreso verde
                canvas.StrokeColor = Colors.Green;
                canvas.StrokeSize = strokeWidth;
                canvas.DrawArc(center.X - radius, center.Y - radius, radius * 2, radius * 2, -90, 360 * porcentaje, false, true);

                // Texto centrado (Valor Total Generado)
                canvas.FontColor = Colors.Black;
                canvas.FontSize = Math.Min(32f, radius * 0.5f);
                canvas.DrawString($"{valorTotalGenerado:N0}$", dirtyRect, HorizontalAlignment.Center, VerticalAlignment.Center);
            }
            finally
            {
                canvas.RestoreState();
            }
        }
    }
}
