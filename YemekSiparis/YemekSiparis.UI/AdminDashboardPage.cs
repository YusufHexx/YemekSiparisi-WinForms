using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Business;

namespace YemekSiparis.UI
{
    public class AdminDashboardPage : XtraUserControl
    {
        private record StatusRow(string Durum, int Adet);

        private readonly FlowLayoutPanel _kartlar = new() { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10) };
        private readonly Dictionary<string, LabelControl> _degerler = new();
        private readonly GridControl _durumGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _restGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _durumView;
        private readonly GridView _restView;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };

        public AdminDashboardPage()
        {
            Dock = DockStyle.Fill;

            _durumView = new GridView(_durumGrid);
            _durumGrid.MainView = _durumView;
            _restView = new GridView(_restGrid);
            _restGrid.MainView = _restView;
            foreach (var v in new[] { _durumView, _restView })
            {
                v.OptionsBehavior.Editable = false;
                v.OptionsView.ShowGroupPanel = false;
            }

            foreach (var baslik in new[] { "Toplam sipariş", "Aktif sipariş", "Ciro", "Müşteri", "Kurye", "Restoran sahibi" })
                KartEkle(baslik);

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _btnYenile.SetBounds(10, 10, 90, 30);
            ust.Controls.Add(_btnYenile);

            var bolme = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = 350 };
            bolme.Panel1.Text = "Sipariş durumları";
            bolme.Panel1.Controls.Add(_durumGrid);
            bolme.Panel2.Text = "Restoran bazında ciro";
            bolme.Panel2.Controls.Add(_restGrid);

            Controls.Add(bolme);
            Controls.Add(_kartlar);
            Controls.Add(ust);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            Load += async (_, _) => await YukleAsync();
        }

        private void KartEkle(string baslik)
        {
            var panel = new PanelControl { Width = 170, Height = 75, Margin = new Padding(0, 0, 12, 0) };
            var etiket = new LabelControl { Text = baslik, Location = new Point(10, 8) };
            etiket.Appearance.ForeColor = Color.Gray;
            var deger = new LabelControl { Text = "-", Location = new Point(10, 32) };
            deger.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            panel.Controls.AddRange(new Control[] { etiket, deger });
            _kartlar.Controls.Add(panel);
            _degerler[baslik] = deger;
        }

        private async Task YukleAsync()
        {
            try
            {
                var s = await ServiceFactory.CreateAdminService().GetStatsAsync();

                _degerler["Toplam sipariş"].Text = s.ToplamSiparis.ToString();
                _degerler["Aktif sipariş"].Text = s.AktifSiparis.ToString();
                _degerler["Ciro"].Text = s.Ciro.ToString("C2");
                _degerler["Müşteri"].Text = s.MusteriSayisi.ToString();
                _degerler["Kurye"].Text = s.KuryeSayisi.ToString();
                _degerler["Restoran sahibi"].Text = s.SahipSayisi.ToString();

                _durumGrid.DataSource = s.DurumDagilimi.Select(kv => new StatusRow(OrdersPage.DurumMetni(kv.Key), kv.Value)).ToList();
                _durumView.BestFitColumns();

                _restGrid.DataSource = s.Restoranlar;
                _restView.Columns["SiparisSayisi"].Caption = "Sipariş Sayısı";
                _restView.Columns["Ciro"].DisplayFormat.FormatType = FormatType.Numeric;
                _restView.Columns["Ciro"].DisplayFormat.FormatString = "C2";
                _restView.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İstatistikler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
