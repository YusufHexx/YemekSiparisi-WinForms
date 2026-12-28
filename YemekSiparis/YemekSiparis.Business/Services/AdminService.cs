using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Data.Security;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public record RestaurantStat(string Restoran, int SiparisSayisi, decimal Ciro);

    public record DashboardStats(int ToplamSiparis, int AktifSiparis, decimal Ciro,int MusteriSayisi, int KuryeSayisi, int SahipSayisi,Dictionary<OrderStatus, int> DurumDagilimi, List<RestaurantStat> Restoranlar);
    public class AdminService
    {
        private readonly IOrderRepository _orders;
        private readonly IUserRepository _users;
        private readonly IRepository<Restaurant> _restaurants;

        public AdminService(IOrderRepository orders, IUserRepository users, IRepository<Restaurant> restaurants)
        {
            _orders = orders;
            _users = users;
            _restaurants = restaurants;
        }

        public async Task<DashboardStats> GetStatsAsync()
        {
            var siparisler = await _orders.GetAllAsync();
            var kullanicilar = await _users.GetAllAsync();
            var gecerli = siparisler.Where(o => o.Durum != OrderStatus.Iptal).ToList();

            var durumlar = Enum.GetValues<OrderStatus>().ToDictionary(d => d, d => siparisler.Count(o => o.Durum == d));

            var restoranlar = gecerli.GroupBy(o => o.Restaurant.Ad).Select(g => new RestaurantStat(g.Key, g.Count(), g.Sum(o => o.OdenecekTutar))).OrderByDescending(r => r.Ciro).ToList();

            return new DashboardStats(
                siparisler.Count,
                siparisler.Count(o => o.Durum is OrderStatus.Alindi or OrderStatus.Hazirlaniyor or OrderStatus.Yolda),
                gecerli.Sum(o => o.OdenecekTutar),
                kullanicilar.OfType<Customer>().Count(),
                kullanicilar.OfType<Courier>().Count(),
                kullanicilar.OfType<RestaurantOwner>().Count(),
                durumlar,
                restoranlar);
        }

        public async Task<List<User>> GetUsersAsync() => (await _users.GetAllAsync()).OrderBy(u => u.Rol).ThenBy(u => u.Ad).ToList();

        public async Task<User> AddStaffAsync(StaffRole rol, string ad, string email, string parola)
        {
            if (string.IsNullOrWhiteSpace(ad)) throw new DogrulamaHatasiException("Ad boş olamaz.");
            if (!MailAddress.TryCreate(email, out _)) throw new DogrulamaHatasiException("Geçerli bir e-posta adresi girin.");
            if (parola is null || parola.Length < 6) throw new DogrulamaHatasiException("Parola en az 6 karakter olmalıdır.");

            email = email.Trim().ToLower();
            if (await _users.GetByEmailAsync(email) != null) throw new DogrulamaHatasiException("Bu e-posta ile kayıtlı bir kullanıcı var.");

            var hash = PasswordHasher.Hash(parola);
            User kullanici = rol == StaffRole.Kurye ? new Courier { Ad = ad, Email = email, ParolaHash = hash } : new RestaurantOwner { Ad = ad, Email = email, ParolaHash = hash };

            await _users.AddAsync(kullanici);
            await _users.SaveChangesAsync();
            return kullanici;
        }

        public async Task<Restaurant> AddRestaurantAsync(int ownerId, string ad, string adres)
        {
            if (await _users.GetByIdAsync(ownerId) is not RestaurantOwner) throw new DogrulamaHatasiException("Restoran yalnızca bir restoran sahibine eklenebilir.");
            if (string.IsNullOrWhiteSpace(ad)) throw new DogrulamaHatasiException("Restoran adı boş olamaz.");
            if (string.IsNullOrWhiteSpace(adres)) throw new DogrulamaHatasiException("Restoran adresi boş olamaz.");

            var restoran = new Restaurant { Ad = ad.Trim(), Adres = adres.Trim(), OwnerId = ownerId };
            await _restaurants.AddAsync(restoran);
            await _restaurants.SaveChangesAsync();
            return restoran;
        }
    }
}
