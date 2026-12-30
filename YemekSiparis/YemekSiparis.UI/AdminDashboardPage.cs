using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using YemekSiparis.Business;

namespace YemekSiparis.UI
{
    public class AdminDashboardPage : XtraUserControl
    {
        private record StatusRow(string Durum, int Adet);

        private readonly FlowLayoutPanel _kartlar = new() { Dock = DockStyle.Top, Height = 108, Padding = new Padding(0, 6, 0, 8), BackColor = UiTheme.PageBg };
        private readonly Dictionary<string, LabelControl> _degerler = new();
        private readonly GridControl _durumGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _restGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _durumView;
        private readonly GridView _restView;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile", Size = new Size(100, 34) };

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
            _btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnYenile.Location = new Point(header.Width - 102, 6);
            UiTheme.StylePrimaryButton(_btnYenile);
            header.Controls.AddRange(new Control[] { lblTitle, _btnYenile });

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
            leftCard.Controls.Add(_durumGrid);
            leftCard.Controls.Add(lblDurum);

            var rightCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(12) };
            UiTheme.StyleCard(rightCard);
            var lblRest = new LabelControl { Text = "Restoran Bazında Ciro", Font = UiTheme.FontSubtitle, ForeColor = UiTheme.TextDark, Dock = DockStyle.Top, Padding = new Padding(4, 0, 0, 8) };
            rightCard.Controls.Add(_restGrid);
            rightCard.Controls.Add(lblRest);

            split.Controls.Add(leftCard, 0, 0);
            split.Controls.Add(rightCard, 1, 0);

            Controls.Add(split);
            Controls.Add(_kartlar);
            Controls.Add(header);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            Load += async (_, _) => await YukleAsync();
        }

        private void KartEkle(string baslik)
        {
            var panel = new PanelControl { Width = 176, Height = 86, Margin = new Padding(0, 0, 12, 0), BackColor = Color.White };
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
