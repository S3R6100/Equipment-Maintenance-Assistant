using Equipment_Maintenance_Assistant.Data;
using Equipment_Maintenance_Assistant.Views;

namespace Equipment_Maintenance_Assistant
{
    public partial class App : Application
    {
        public static AppDatabase Database { get; private set; }

        public App()
        {
            InitializeComponent();

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "MagnoDatabase.db3");
            Database = new AppDatabase(dbPath);

            MainPage = new NavigationPage(new MainPage());
        }
    }
}
