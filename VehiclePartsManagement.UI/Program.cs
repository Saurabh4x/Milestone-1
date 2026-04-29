using VehiclePartsManagement.Data;

namespace VehiclePartsManagement.UI;

static class Program
{
    /// <summary>
    /// Main entry point for the Vehicle Parts Management app.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            // Ensure LocalDB and all tables are created the first time app starts.
            using var context = new ApplicationDbContext();
            context.Database.EnsureCreated();
            Application.Run(new DashboardForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Application startup failed.\n{ex.Message}",
                "Startup Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}