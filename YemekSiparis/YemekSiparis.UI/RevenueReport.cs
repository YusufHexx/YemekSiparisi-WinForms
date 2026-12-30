using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using YemekSiparis.Business.Services;

namespace YemekSiparis.UI
{
    public class RevenueReport : XtraReport
    {
        public RevenueReport(DashboardStats stats)
        {
            PaperKind = (DevExpress.Drawing.Printing.DXPaperKind)System.Drawing.Printing.PaperKind.A4;
            Margins = new System.Drawing.Printing.Margins(50, 50, 50, 50);
            DataSource = stats.Restoranlar;

            var baslik = new ReportHeaderBand { HeightF = 100 };
            baslik.Controls.Add(Etiket("Yemek Sipariş - Ciro Raporu", 0, 0, 700, 36, 18, true));
            baslik.Controls.Add(Etiket($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}", 0, 40, 700, 22));
            baslik.Controls.Add(Etiket($"Toplam sipariş: {stats.ToplamSiparis}    Aktif: {stats.AktifSiparis}    Müşteri: {stats.MusteriSayisi}",0, 64, 700, 22));

            var sayfaBasi = new PageHeaderBand { HeightF = 30 };
            sayfaBasi.Controls.Add(Etiket("Restoran", 0, 0, 350, 28, 10, true, arkaPlan: Color.Gainsboro));
            sayfaBasi.Controls.Add(Etiket("Sipariş Sayısı", 350, 0, 150, 28, 10, true, TextAlignment.MiddleRight, Color.Gainsboro));
            sayfaBasi.Controls.Add(Etiket("Ciro", 500, 0, 200, 28, 10, true, TextAlignment.MiddleRight, Color.Gainsboro));

            var detay = new DetailBand { HeightF = 26 };
            detay.Controls.Add(Bagli("[Restoran]", 0, 350, TextAlignment.MiddleLeft));
            detay.Controls.Add(Bagli("[SiparisSayisi]", 350, 150, TextAlignment.MiddleRight));
            detay.Controls.Add(Bagli("FormatString('{0:N2} ₺', [Ciro])", 500, 200, TextAlignment.MiddleRight));

            var ozet = new ReportFooterBand { HeightF = 50 };
            ozet.Controls.Add(Etiket($"Toplam ciro (iptaller hariç): {stats.Ciro:N2} ₺", 0, 10, 700, 28, 11, true, TextAlignment.MiddleRight));

            var sayfaSonu = new PageFooterBand { HeightF = 30 };
            sayfaSonu.Controls.Add(new XRPageInfo
            {
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Sayfa {0} / {1}",
                LocationF = new PointF(0, 0),
                SizeF = new SizeF(700, 22),
                TextAlignment = TextAlignment.MiddleCenter
            });

            Bands.AddRange(new Band[] { baslik, sayfaBasi, detay, ozet, sayfaSonu });
        }

        private static XRLabel Etiket(string metin, float x, float y, float w, float h, float punto = 10, bool kalin = false, TextAlignment hiza = TextAlignment.MiddleLeft, Color? arkaPlan = null)
        {
            var etiket = new XRLabel
            {
                Text = metin,
                LocationF = new PointF(x, y),
                SizeF = new SizeF(w, h),
                Font = new Font("Segoe UI", punto, kalin ? FontStyle.Bold : FontStyle.Regular),
                TextAlignment = hiza
            };
            if (arkaPlan != null) etiket.BackColor = arkaPlan.Value;
            return etiket;
        }

        private static XRLabel Bagli(string ifade, float x, float w, TextAlignment hiza)
        {
            var etiket = new XRLabel
            {
                LocationF = new PointF(x, 0),
                SizeF = new SizeF(w, 26),
                Font = new Font("Segoe UI", 10f),
                TextAlignment = hiza,
                Borders = BorderSide.Bottom,
                BorderColor = Color.LightGray
            };
            etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", ifade));
            return etiket;
        }
    }
}
