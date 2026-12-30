using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using DevExpress.XtraTab;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using YemekSiparis.Business;
using YemekSiparis.Business.Services;

namespace YemekSiparis.UI
{
    public class AdminDashboardPage : XtraUserControl
    {
        private record StatusRow(string Durum, int Adet);

        private const int KartSayisi = 6;

        private readonly TableLayoutPanel _kartlar = new()
        {
            Dock = DockStyle.Top,
            Height = 108,
            ColumnCount = KartSayisi,
            RowCount = 1,
            Padding = new Padding(0, 6, 0, 8),
            BackColor = UiTheme.PageBg
        };
        private readonly Dictionary<string, LabelControl> _degerler = new();
        private readonly GridControl _durumGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _restGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _durumView;
        private readonly GridView _restView;
        private readonly ChartControl _durumChart = new();
        private readonly ChartControl _restChart = new();
        private readonly ChartControl _gunlukChart = new();
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile", Size = new Size(100, 34) };
        private readonly SimpleButton _btnRapor = new() { Text = "Ciro Raporu", Size = new Size(120, 34) };
        private readonly SimpleButton _btnPdf = new() { Text = "PDF Kaydet", Size = new Size(110, 34) };
        private DashboardStats? _stats;

        public AdminDashboardPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _durumView = new GridView(_durumGrid);
            _durumGrid.MainView = _durumView;
            _restView = new GridView(_restGrid);
            _restGrid.MainView = _restView;

            UiTheme.StyleGrid(_durumView);
            UiTheme.StyleGrid(_restView);

            foreach (var chart in new[] { _durumChart, _restChart, _gunlukChart })
            {
                chart.BorderOptions.Visibility = DefaultBoolean.False;
                chart.BackColor = Color.White;
            }

            for (int i = 0; i < KartSayisi; i++)
                _kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / KartSayisi));
            _kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            foreach (var baslik in new[] { "Toplam sipariş", "Aktif sipariş", "Ciro", "Müşteri", "Kurye", "Restoran sahibi" })
                KartEkle(baslik);

            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = UiTheme.PageBg };
            var lblTitle = new LabelControl
            {
                Text = "Genel Bakış",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 8)
            };

            var butonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 6, 0, 0),
                BackColor = UiTheme.PageBg
            };
            foreach (var buton in new[] { _btnYenile, _btnPdf, _btnRapor })
            {
                buton.Margin = new Padding(8, 0, 0, 0);
                UiTheme.StylePrimaryButton(buton);
                butonlar.Controls.Add(buton);
            }
            header.Controls.AddRange(new Control[] { lblTitle, butonlar });

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.PageBg
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            var leftCard = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(12) };
            UiTheme.StyleCard(leftCard);
            var lblDurum = new LabelControl { Text = "Sipariş Durumları", Font = UiTheme.FontSubtitle, ForeColor = UiTheme.TextDark, Dock = DockStyle.Top, Padding = new Padding(4, 0, 0, 8) };
            leftCard.Controls.Add(TabKur(("Grafik", _durumChart), ("Tablo", _durumGrid)));
            leftCard.Controls.Add(lblDurum);

            var rightCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(12) };
            UiTheme.StyleCard(rightCard);
            var lblRest = new LabelControl { Text = "Ciro Analizi", Font = UiTheme.FontSubtitle, ForeColor = UiTheme.TextDark, Dock = DockStyle.Top, Padding = new Padding(4, 0, 0, 8) };
            rightCard.Controls.Add(TabKur(("Restoran Bazında", _restChart), ("Son 14 Gün", _gunlukChart), ("Tablo", _restGrid)));
            rightCard.Controls.Add(lblRest);

            split.Controls.Add(leftCard, 0, 0);
            split.Controls.Add(rightCard, 1, 0);

            Controls.Add(split);
            Controls.Add(_kartlar);
            Controls.Add(header);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnRapor.Click += (_, _) => RaporGoster();
            _btnPdf.Click += (_, _) => PdfKaydet();
            Load += async (_, _) => await YukleAsync();
        }

        private static XtraTabControl TabKur(params (string Baslik, Control Icerik)[] sayfalar)
        {
            var tab = new XtraTabControl { Dock = DockStyle.Fill };
            foreach (var (baslik, icerik) in sayfalar)
            {
                var sayfa = new XtraTabPage { Text = baslik };
                icerik.Dock = DockStyle.Fill;
                sayfa.Controls.Add(icerik);
                tab.TabPages.Add(sayfa);
            }
            return tab;
        }

        private void KartEkle(string baslik)
        {
            var kolon = _kartlar.Controls.Count;
            var panel = new PanelControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, kolon == KartSayisi - 1 ? 0 : 12, 0),
                BackColor = Color.White
            };
            UiTheme.StyleCard(panel);

            var serit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = baslik == "Ciro" || baslik == "Aktif sipariş" ? UiTheme.PrimaryOrange : Color.FromArgb(230, 224, 216)
            };

            var etiket = new LabelControl
            {
                Text = baslik,
                Location = new Point(16, 14),
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextMuted
            };
            var deger = new LabelControl
            {
                Text = "-",
                Location = new Point(16, 36),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = baslik == "Ciro" ? UiTheme.PrimaryOrange : UiTheme.TextDark
            };

            panel.Controls.AddRange(new Control[] { deger, etiket, serit });
            _kartlar.Controls.Add(panel, kolon, 0);
            _degerler[baslik] = deger;
        }

        private async Task YukleAsync()
        {
            try
            {
                var s = await ServiceFactory.CreateAdminService().GetStatsAsync();
                _stats = s;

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

                GrafikleriDoldur(s);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İstatistikler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GrafikleriDoldur(DashboardStats s)
        {
            var durum = new Series("Durum", ViewType.Doughnut);
            foreach (var kv in s.DurumDagilimi.Where(kv => kv.Value > 0))
                durum.Points.Add(new SeriesPoint(OrdersPage.DurumMetni(kv.Key), kv.Value));
            durum.Label.TextPattern = "{A}: {V}";
            _durumChart.Series.Clear();
            _durumChart.Series.Add(durum);
            _durumChart.Legend.Visibility = DefaultBoolean.True;

            var rest = new Series("Ciro", ViewType.Bar);
            foreach (var r in s.Restoranlar)
                rest.Points.Add(new SeriesPoint(r.Restoran, (double)r.Ciro));
            rest.View.Color = UiTheme.PrimaryOrange;
            rest.LabelsVisibility = DefaultBoolean.True;
            rest.Label.TextPattern = "{V:N0} ₺";
            _restChart.Series.Clear();
            _restChart.Series.Add(rest);
            _restChart.Legend.Visibility = DefaultBoolean.False;

            var gunluk = new Series("Günlük ciro", ViewType.Line);
            foreach (var g in s.Gunluk)
                gunluk.Points.Add(new SeriesPoint(g.Gun, (double)g.Ciro));
            gunluk.View.Color = UiTheme.PrimaryOrange;
            ((LineSeriesView)gunluk.View).MarkerVisibility = DefaultBoolean.True;
            _gunlukChart.Series.Clear();
            _gunlukChart.Series.Add(gunluk);
            _gunlukChart.Legend.Visibility = DefaultBoolean.False;
        }

        private void RaporGoster()
        {
            if (_stats == null)
            {
                XtraMessageBox.Show("Veriler henüz yüklenmedi. Önce 'Yenile'ye basın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var rapor = new RevenueReport(_stats);
            rapor.ShowPreviewDialog();
        }

        private void PdfKaydet()
        {
            if (_stats == null)
            {
                XtraMessageBox.Show("Veriler henüz yüklenmedi. Önce 'Yenile'ye basın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "PDF dosyası|*.pdf",
                FileName = $"ciro-raporu-{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var rapor = new RevenueReport(_stats);
                rapor.ExportToPdf(dialog.FileName);
                XtraMessageBox.Show("Rapor kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Rapor kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}