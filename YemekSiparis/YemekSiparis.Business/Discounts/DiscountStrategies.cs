using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Discounts
{
    public class PercentageDiscount : IDiscountStrategy
    {
        private readonly decimal _oran;

        public PercentageDiscount(decimal oran)
        {
            if (oran <= 0 || oran >= 100) throw new ArgumentException("İndirim oranı 0 ile 100 arasında olmalıdır.");
            _oran = oran;
        }

        public string Ad => $"%{_oran} indirim";
        public decimal IndirimUygula(decimal tutar) => Math.Round(tutar * (1 - _oran / 100m), 2);
    }

    public class CouponDiscount : IDiscountStrategy
    {
        private static readonly Dictionary<string, decimal> Kuponlar = new(StringComparer.OrdinalIgnoreCase)
        {
            ["HOSGELDIN"] = 15m,
            ["YEMEK10"] = 10m
        };

        private readonly decimal _oran;
        public string Ad { get; }

        public CouponDiscount(string kod)
        {
            if (!Kuponlar.TryGetValue(kod?.Trim() ?? "", out _oran)) throw new DogrulamaHatasiException("Geçersiz kupon kodu.");
            Ad = $"Kupon: {kod!.Trim().ToUpper()} (%{_oran})";
        }

        public decimal IndirimUygula(decimal tutar) => Math.Round(tutar * (1 - _oran / 100m), 2);
    }
}
