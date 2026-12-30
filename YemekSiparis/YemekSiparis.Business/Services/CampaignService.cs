using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using YemekSiparis.Business.Discounts;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Services
{
    public class CampaignService
    {
        private static readonly Regex KodDeseni = new("^[A-Z0-9]{3,20}$");
        private static readonly Regex RenkDeseni = new("^#[0-9A-Fa-f]{6}$");

        private readonly IRepository<Campaign> _campaigns;

        public CampaignService(IRepository<Campaign> campaigns) => _campaigns = campaigns;

        public async Task<List<Campaign>> GetAllAsync() =>
            (await _campaigns.GetAllAsync()).OrderByDescending(c => c.Id).ToList();

        public async Task<List<Campaign>> GetActiveAsync() =>
            (await GetAllAsync()).Where(c => c.GecerliMi(DateTime.Now)).ToList();

        public async Task<IDiscountStrategy> GetDiscountAsync(string? kod, decimal sepetTutari)
        {
            kod = (kod ?? "").Trim().ToUpperInvariant();
            if (kod.Length == 0) throw new DogrulamaHatasiException("Kupon kodunu girin.");

            var kampanya = (await _campaigns.GetAllAsync()).FirstOrDefault(c => c.Kod == kod);
            if (kampanya == null || !kampanya.GecerliMi(DateTime.Now)) throw new DogrulamaHatasiException("Geçersiz veya süresi dolmuş kupon kodu.");
            if (sepetTutari < kampanya.MinSepetTutari) throw new DogrulamaHatasiException( $"Bu kupon en az {kampanya.MinSepetTutari:N0} ₺ tutarındaki sepetlerde geçerlidir.");

            return new CouponDiscount(kampanya);
        }

        public async Task<Campaign> AddAsync(string kod, string etiket, string baslik, string? aciklama, decimal oran, decimal minTutar, DateTime? bitis, string renkBas, string renkBit, bool aktif)
        {
            kod = (kod ?? "").Trim().ToUpperInvariant();
            if (!KodDeseni.IsMatch(kod)) throw new DogrulamaHatasiException("Kupon kodu 3-20 karakter olmalı ve yalnızca harf (A-Z) ile rakam içermelidir.");
            if ((await _campaigns.GetAllAsync()).Any(c => c.Kod == kod)) throw new DogrulamaHatasiException("Bu kupon kodu zaten kullanılıyor.");

            var kampanya = new Campaign { Kod = kod };
            Doldur(kampanya, etiket, baslik, aciklama, oran, minTutar, bitis, renkBas, renkBit, aktif);
            await _campaigns.AddAsync(kampanya);
            await _campaigns.SaveChangesAsync();
            return kampanya;
        }

        public async Task UpdateAsync(int id, string etiket, string baslik, string? aciklama, decimal oran, decimal minTutar, DateTime? bitis, string renkBas, string renkBit, bool aktif)
        {
            var kampanya = await _campaigns.GetByIdAsync(id) ?? throw new DogrulamaHatasiException("Kampanya bulunamadı.");
            Doldur(kampanya, etiket, baslik, aciklama, oran, minTutar, bitis, renkBas, renkBit, aktif);
            await _campaigns.SaveChangesAsync();
        }

        public async Task SetActiveAsync(int id, bool aktif)
        {
            var kampanya = await _campaigns.GetByIdAsync(id) ?? throw new DogrulamaHatasiException("Kampanya bulunamadı.");
            kampanya.Aktif = aktif;
            await _campaigns.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var kampanya = await _campaigns.GetByIdAsync(id) ?? throw new DogrulamaHatasiException("Kampanya bulunamadı.");
            _campaigns.Delete(kampanya);   
            await _campaigns.SaveChangesAsync();
        }

        private static void Doldur(Campaign k, string etiket, string baslik, string? aciklama,
            decimal oran, decimal minTutar, DateTime? bitis, string renkBas, string renkBit, bool aktif)
        {
            if (string.IsNullOrWhiteSpace(etiket) || etiket.Trim().Length > 30)
                throw new DogrulamaHatasiException("Etiket boş olamaz ve en fazla 30 karakter olabilir.");
            if (string.IsNullOrWhiteSpace(baslik) || baslik.Trim().Length > 100)
                throw new DogrulamaHatasiException("Başlık boş olamaz ve en fazla 100 karakter olabilir.");
            if (aciklama != null && aciklama.Trim().Length > 200)
                throw new DogrulamaHatasiException("Açıklama en fazla 200 karakter olabilir.");
            if (oran <= 0 || oran > 90)
                throw new DogrulamaHatasiException("İndirim oranı %1 ile %90 arasında olmalıdır.");
            if (minTutar < 0)
                throw new DogrulamaHatasiException("Minimum sepet tutarı negatif olamaz.");
            if (aktif && bitis != null && bitis.Value.Date < DateTime.Today)
                throw new DogrulamaHatasiException("Aktif bir kampanyanın bitiş tarihi geçmişte olamaz.");
            if (!RenkDeseni.IsMatch(renkBas) || !RenkDeseni.IsMatch(renkBit))
                throw new DogrulamaHatasiException("Renk değerleri geçersiz.");

            k.Etiket = etiket.Trim();
            k.Baslik = baslik.Trim();
            k.Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();
            k.IndirimOrani = oran;
            k.MinSepetTutari = minTutar;
            k.BitisTarihi = bitis?.Date;
            k.RenkBaslangic = renkBas;
            k.RenkBitis = renkBit;
            k.Aktif = aktif;
        }
    }
}
