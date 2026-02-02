using System;
using System.Windows;

namespace JollibeeERP.Admin
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Initialize database connection
            try
            {
                using (var context = new Services.DatabaseContext())
                {
                    // Test connection
                    context.Database.CanConnect();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database connection failed. Please ensure XAMPP MySQL is running.\n\nError: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
