using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public record ReviewSummary(string Metin, string Kaynak, int YorumSayisi);
    public class ReviewService
    {
        private readonly IReviewRepository _reviews;
        private readonly IOrderRepository _orders;
        private readonly IRepository<Restaurant> _restaurants;
        private readonly IReviewSummarizer? _ozetleyici;

        public ReviewService(IReviewRepository reviews, IOrderRepository orders, IRepository<Restaurant> restaurants, IReviewSummarizer? ozetleyici = null)
        {
            _reviews = reviews;
            _orders = orders;
            _restaurants = restaurants;
            _ozetleyici = ozetleyici;
        }

        public Task<List<Review>> GetByRestaurantAsync(int restaurantId) => _reviews.GetByRestaurantAsync(restaurantId);

        public async Task SubmitAsync(int customerId, int restaurantId, int puan, string? yorum)
        {
            if (puan < 1 || puan > 5) throw new DogrulamaHatasiException("Puan 1 ile 5 arasında olmalıdır.");
            if (yorum != null && yorum.Trim().Length > 500) throw new DogrulamaHatasiException("Yorum en fazla 500 karakter olabilir.");

            var restoran = await _restaurants.GetByIdAsync(restaurantId) ?? throw new DogrulamaHatasiException("Restoran bulunamadı.");

            var siparisler = await _orders.GetByCustomerAsync(customerId);
            if (!siparisler.Any(o => o.RestaurantId == restaurantId && o.Durum == OrderStatus.TeslimEdildi)) throw new DogrulamaHatasiException("Yalnızca siparişi teslim edilmiş restoranlara yorum yapabilirsiniz.");

            var temizYorum = string.IsNullOrWhiteSpace(yorum) ? null : yorum.Trim();
            var tumYorumlar = await _reviews.GetByRestaurantAsync(restaurantId);
            var mevcut = tumYorumlar.FirstOrDefault(r => r.CustomerId == customerId);

            if (mevcut == null)
            {
                await _reviews.AddAsync(new Review
                {
                    CustomerId = customerId,
                    RestaurantId = restaurantId,
                    Puan = puan,
                    Yorum = temizYorum
                });
            }
            else
            {
                mevcut.Puan = puan;
                mevcut.Yorum = temizYorum;
                mevcut.Tarih = DateTime.Now;
            }

            var puanlar = tumYorumlar.Where(r => r.CustomerId != customerId).Select(r => r.Puan).Append(puan);
            restoran.Puan = Math.Round(puanlar.Average(), 1);

            await _reviews.SaveChangesAsync();  
        }

        public async Task<ReviewSummary> SummarizeAsync(int restaurantId)
        {
            if (_ozetleyici == null) throw new DogrulamaHatasiException("Yorum özeti için Gemini API anahtarı yapılandırılmalıdır.");

            var restoran = await _restaurants.GetByIdAsync(restaurantId) ?? throw new DogrulamaHatasiException("Restoran bulunamadı.");

            var yorumlar = (await _reviews.GetByRestaurantAsync(restaurantId)).Where(r => !string.IsNullOrWhiteSpace(r.Yorum)).ToList();
            if (yorumlar.Count < 3) throw new DogrulamaHatasiException("Özet için en az 3 yazılı yorum gerekir.");

            var metin = await _ozetleyici.OzetleAsync(restoran.Ad, yorumlar);
            return new ReviewSummary(metin.Trim(), _ozetleyici.Ad, yorumlar.Count);
        }
    }
}
