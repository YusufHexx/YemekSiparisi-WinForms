using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Data.Security;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {   // Burada aktif kullanıcı var mı onu kontrol ettik
            if (db.Users.Any()) return; 

            var admin = new Admin { Ad = "Yönetici", Email = "admin@demo.com", ParolaHash = PasswordHasher.Hash("Admin123!") };
            var sahip = new RestaurantOwner { Ad = "Ahmet Usta", Email = "sahip@demo.com", ParolaHash = PasswordHasher.Hash("Sahip123!") };
            var kurye = new Courier { Ad = "Mehmet Kurye", Email = "kurye@demo.com", ParolaHash = PasswordHasher.Hash("Kurye123!") };
            var musteri = new Customer { Ad = "Ayşe Yılmaz", Email = "musteri@demo.com", ParolaHash = PasswordHasher.Hash("Musteri123!") };
            musteri.Addresses.Add(new Address { Baslik = "Ev", AcikAdres = "Abdullahpaşa Mah. 1. Sok. No:44 Elazığ" });

            var ana = new Category { Ad = "Ana Yemek" };
            var icecek = new Category { Ad = "İçeçek" };
            var tatli = new Category { Ad = "Tatlı" };

            var restoran = new Restaurant { Ad = "Lezzet Durağı", Adres = "Merkez, Elazığ", Puan = 4.5, Owner = sahip};
            restoran.MenuItems.Add(new MenuItem { Ad = "Acılı Tavuk Döner", Aciklama = "Acılı soslu tavuk", Fiyat = 95m, Category = ana });
            restoran.MenuItems.Add(new MenuItem { Ad = "Adana Kebap", Aciklama = "Közlenmiş biberle", Fiyat = 180m, Category = ana });
            restoran.MenuItems.Add(new MenuItem { Ad = "Ayran", Fiyat = 20m, Category = icecek });
            restoran.MenuItems.Add(new MenuItem { Ad = "Küfene", Fiyat = 85m, Category = tatli });

            db.AddRange(admin, kurye, musteri, restoran, icecek, tatli);
            db.SaveChanges();



        }

        public static void SeedDemoReviews(AppDbContext db)
        {
            if (db.Reviews.Any()) return;
            var restoran = db.Restaurants.FirstOrDefault();
            if (restoran == null) return;

            var ornekler = new[]
            {
             ("Can Demir", "can@demo.com", 5, "Sipariş sıcak ve hızlı geldi, acılı tavuk döner çok lezzetliydi."),
             ("Elif Kaya", "elif@demo.com", 4, "Künefe harikaydı ama paketleme biraz özensizdi."),
             ("Burak Şen", "burak@demo.com", 2, "Teslimat yarım saat gecikti, yemek ılık geldi."),
             ("Zeynep Acar", "zeynep@demo.com", 5, "Adana kebap tam kıvamında, porsiyonlar doyurucu.")
            };

            foreach (var (ad, email, puan, yorum) in ornekler)
            {
                var musteri = db.Users.OfType<Customer>().FirstOrDefault(u => u.Email == email) ?? new Customer { Ad = ad, Email = email, ParolaHash = PasswordHasher.Hash("Demo123!") };
                db.Reviews.Add(new Review { Customer = musteri, Restaurant = restoran, Puan = puan, Yorum = yorum });
            }

            restoran.Puan = Math.Round(ornekler.Average(o => o.Item3), 1);
            db.SaveChanges();
        }

        public static void SeedCampaigns(AppDbContext db)
        {
            if (db.Campaigns.Any()) return;
            db.Campaigns.AddRange(
                new Campaign
                {
                    Kod = "HOSGELDIN",
                    Etiket = "FIRSAT",
                    Baslik = "İlk Siparişe Özel %15 İndirim",
                    Aciklama = "Tüm restoranlarda geçerli, kodu sepette kullan.",
                    IndirimOrani = 15,
                    RenkBaslangic = "#FF5C00",
                    RenkBitis = "#FF914D"
                },
                new Campaign
                {
                    Kod = "YEMEK10",
                    Etiket = "KUPON",
                    Baslik = "Her Siparişte %10 İndirim",
                    Aciklama = "Seçili restoranlarda bugüne özel.",
                    IndirimOrani = 10,
                    RenkBaslangic = "#E64A19",
                    RenkBitis = "#FF7043"
                },
                new Campaign
                {
                    Kod = "HAFTASONU20",
                    Etiket = "HAFTA SONU",
                    Baslik = "200 TL Üzeri Siparişlerde %20 İndirim",
                    Aciklama = "200 TL ve üzeri sepetlerde geçerlidir.",
                    IndirimOrani = 20,
                    MinSepetTutari = 200,
                    RenkBaslangic = "#F57C00",
                    RenkBitis = "#FFB74D"
                });
            db.SaveChanges();
        }
    }
}
