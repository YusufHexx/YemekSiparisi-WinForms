using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;
using YemekSiparis.Domain.Models;

namespace YemekSiparis.Business.Services
{

    public record AiSearchResult(List<MenuItem> Urunler, MenuSearchFilter Filtre, string Yorumlayici, string? Uyari);

    public class AiSearchService
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        private readonly IQueryInterpreter _birincil;
        private readonly IQueryInterpreter _yedek;
        private readonly IMenuItemRepository _menu;
        private readonly IRepository<Category> _kategoriler;

        public AiSearchService(IQueryInterpreter birincil, IQueryInterpreter yedek, IMenuItemRepository menu, IRepository<Category> kategoriler)
        {
            _birincil = birincil;
            _yedek = yedek;
            _menu = menu;
            _kategoriler = kategoriler;
        }

        public async Task<AiSearchResult> SearchAsync(string sorgu)
        {
            if (string.IsNullOrWhiteSpace(sorgu) || sorgu.Trim().Length < 2) throw new DogrulamaHatasiException("Aramak için en az 2 karakter yazın.");
            if (sorgu.Length > 200) throw new DogrulamaHatasiException("Arama metni en fazla 200 karakter olabilir.");
            sorgu = sorgu.Trim();

            var kategoriAdlari = (await _kategoriler.GetAllAsync()).Select(c => c.Ad).ToList();

            MenuSearchFilter filtre;
            string yorumlayici;
            string? uyari = null;
            try
            {
                filtre = await _birincil.YorumlaAsync(sorgu, kategoriAdlari);
                yorumlayici = _birincil.Ad;
            }
            catch (YapayZekaHatasiException ex) when (!ReferenceEquals(_birincil, _yedek))
            {
                filtre = await _yedek.YorumlaAsync(sorgu, kategoriAdlari);
                yorumlayici = _yedek.Ad;
                uyari = ex.Message + " Yedek arama kullanıldı.";
            }

            var adaylar = await _menu.GetForSearchAsync(filtre.MinFiyat, filtre.MaxFiyat, filtre.SadeceStokta);

            if (!string.IsNullOrWhiteSpace(filtre.Kategori)) adaylar = adaylar.Where(m => Tr.CompareInfo.Compare(m.Category.Ad, filtre.Kategori, CompareOptions.IgnoreCase) == 0).ToList();

            var sonuc = adaylar.Where(m => filtre.AnahtarKelimeler.All(k => Eslesir(m, k))).ToList();
            if (sonuc.Count == 0 && filtre.AnahtarKelimeler.Count > 1)
            {
                sonuc = adaylar.Where(m => filtre.AnahtarKelimeler.Any(k => Eslesir(m, k))).ToList();
                if (sonuc.Count > 0) uyari = (uyari == null ? "" : uyari + " ") + "Tam eşleşme bulunamadı, kısmi eşleşmeler gösteriliyor.";
            }

            return new AiSearchResult(sonuc.OrderBy(m => m.Fiyat).ToList(), filtre, yorumlayici, uyari);
        }

        private static bool Icerir(string? metin, string aranan) => metin != null && Tr.CompareInfo.IndexOf(metin, aranan, CompareOptions.IgnoreCase) >= 0;

        private static bool Eslesir(MenuItem m, string kelime) => Icerir(m.Ad, kelime) || Icerir(m.Aciklama, kelime) || Icerir(m.Category.Ad, kelime);
    }
}
