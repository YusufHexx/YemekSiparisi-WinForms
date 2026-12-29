using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using YemekSiparis.Domain.Interfaces;
using YemekSiparis.Domain.Models;

namespace YemekSiparis.Business.AI
{   //Bu sınıf internet olmassa Gemini çalışmaz diye yedek.
    public class KeywordQueryInterpreter : IQueryInterpreter
    {
        private static readonly Regex FiyatAlti = new(@"(\d+)\s*(?:tl|₺|lira)?\s*(?:altı|altında|den az|dan az)", RegexOptions.IgnoreCase);

        private static readonly HashSet<string> Gereksiz = new(StringComparer.OrdinalIgnoreCase)
        { "ve", "bir", "için", "olan", "tl", "lira", "₺", "istiyorum", "var", "mı", "mi" };

        public string Ad => "Anahtar kelime araması (yedek)";

        public Task<MenuSearchFilter> YorumlaAsync(string sorgu, IReadOnlyList<string> kategoriler)
        {
            var filtre = new MenuSearchFilter();

            var eslesme = FiyatAlti.Match(sorgu);
            if (eslesme.Success)
            {
                filtre.MaxFiyat = decimal.Parse(eslesme.Groups[1].Value);
                sorgu = sorgu.Remove(eslesme.Index, eslesme.Length);
            }

            filtre.AnahtarKelimeler = sorgu.Split(new[] { ' ', ',', '.', ';' }, StringSplitOptions.RemoveEmptyEntries).Where(k => k.Length > 1 && !Gereksiz.Contains(k)).ToList();

            return Task.FromResult(filtre);
        }
    }
}
