using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public static string DbPath
        {
            get
            {
                var klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YemekSiparis");
                Directory.CreateDirectory(klasor);
                return Path.Combine(klasor, "yemeksiparis.db");
            }
        }

        public static AppDbContext Create()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={DbPath}").Options;
            return new AppDbContext(options);
        }

        // Database ekleme güncelleme komutları bunu kullanıyor, kullandığımız interface de tanımlı arabirim üyesi.
        public AppDbContext CreateDbContext(string[] args) => Create();
    }
}
