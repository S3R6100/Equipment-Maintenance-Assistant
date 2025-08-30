namespace Equipment_Maintenance_Assistant
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            MainContent.Content = new Views.InicioPage();
            PageTitle.Text = "Inicio";
        }

        private void OnMenuClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            switch (button.Text)
            {
                case "Inicio":
                    MainContent.Content = new Views.InicioPage();
                    PageTitle.Text = "Inicio";
                    break;
                case "Clientes":
                    MainContent.Content = new Views.ClientesPage();
                    PageTitle.Text = "Clientes";
                    break;
                case "Proveedores":
                    MainContent.Content = new Views.ProveedoresPage();
                    PageTitle.Text = "Proveedores";
                    break;
                case "Proformas":
                    MainContent.Content = new Views.ProformasPage();
                    PageTitle.Text = "Proformas";
                    break;
                case "Ordenes de Trabajo":
                    MainContent.Content = new Views.OrdenesTrabajoPage();
                    PageTitle.Text = "Órdenes de Trabajo";
                    break;
                case "Facturas":
                    MainContent.Content = new Views.FacturasPage();
                    PageTitle.Text = "Facturas";
                    break;
                case "Gastos":
                    MainContent.Content = new Views.GastosPage();
                    PageTitle.Text = "Gastos";
                    break;
                case "Pagos":
                    MainContent.Content = new Views.PagosPage();
                    PageTitle.Text = "Pagos";
                    break;
                case "Recibos":
                    MainContent.Content = new Views.RecibosPage();
                    PageTitle.Text = "Recibos";
                    break;
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            // Abrir ventana modal para agregar cliente
            var modal = new Views.ClientesPageWrapperPage();
            await Navigation.PushModalAsync(modal);
        }
    }
}
