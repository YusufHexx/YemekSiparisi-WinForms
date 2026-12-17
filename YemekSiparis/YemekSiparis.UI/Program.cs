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

            using var db = YemekSiparis.Data.AppDbContextFactory.Create();
            db.Database.Migrate();
            YemekSiparis.Data.DbSeeder.Seed(db);
            
            ApplicationConfiguration.Initialize();


            Application.Run(new Form1());
        }
    }
}
