using System;
using System.IO;
using System.Windows.Forms;

namespace InventoryApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string dbPath = Path.Combine(AppContext.BaseDirectory, "inventory.db");
            var repository = new ProductRepository(dbPath);

            Application.Run(new MainForm(repository));
        }
    }
}
