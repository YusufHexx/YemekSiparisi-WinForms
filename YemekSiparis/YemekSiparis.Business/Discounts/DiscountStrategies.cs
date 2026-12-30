using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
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
        private readonly decimal _oran;
        private readonly decimal _minTutar;
        public string Ad { get; }

        public CouponDiscount(Campaign kampanya)
        {
            _oran = kampanya.IndirimOrani;
            _minTutar = kampanya.MinSepetTutari;
            Ad = $"Kupon: {kampanya.Kod} (%{_oran:0.##})";
        }

        public decimal IndirimUygula(decimal tutar) => tutar < _minTutar ? tutar : Math.Round(tutar * (1 - _oran / 100m), 2);
    }
}
