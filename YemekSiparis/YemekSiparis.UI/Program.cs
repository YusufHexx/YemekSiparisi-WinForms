using DevExpress.XtraMap.Drawing.Direct2D11;
using Microsoft.EntityFrameworkCore;

namespace YemekSiparis.UI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var db = YemekSiparis.Data.AppDbContextFactory.Create())
            {
                db.Database.Migrate();
                YemekSiparis.Data.DbSeeder.Seed(db);
            }
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                bool cikisYapildi;
                using (var main = new MainForm())
                {
                    Application.Run(main);
                    cikisYapildi = main.LogoutRequested;
                }
                if (!cikisYapildi) break;  
            }
        }
    }
}
