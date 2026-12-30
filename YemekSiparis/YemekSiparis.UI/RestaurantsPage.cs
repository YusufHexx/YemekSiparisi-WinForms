using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YemekSiparis.Business;
using YemekSiparis.Business.Services;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class RestaurantsPage : XtraUserControl
    {
        private record RestaurantRow(int Id, string Ad, string Adres, double Puan);

        private readonly CatalogService _catalog = ServiceFactory.CreateCatalogService();
        private readonly GridControl _restGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _restView;
        private readonly FlowLayoutPanel _categoryBar = new();
        private readonly FlowLayoutPanel _menuFlow = new();
        private readonly LabelControl _lblSelectedRest = new();

        private List<MenuItem> _menuItems = new();
        private string _selectedCategory = "Tümü";

        public RestaurantsPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _restView = new GridView(_restGrid);
            _restGrid.MainView = _restView;
            UiTheme.StyleGrid(_restView);
            _restView.OptionsView.ShowAutoFilterRow = true;

            BuildUi();

            _restView.FocusedRowChanged += async (_, _) => await MenuYukleAsync();
            Load += async (_, _) => await RestoranlariYukleAsync();
        }

        private void BuildUi()
        {
            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.PageBg
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var leftCard = new PanelControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0)
            };
            UiTheme.StyleCard(leftCard);
            leftCard.Padding = new Padding(10);

            var lblRestTitle = new LabelControl
            {
                Text = "Restoranlar",
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Padding = new Padding(4, 2, 0, 10)
            };

            leftCard.Controls.Add(_restGrid);
            leftCard.Controls.Add(lblRestTitle);

            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.PageBg
            };

            _lblSelectedRest.Text = "Bir restoran seçin";
            _lblSelectedRest.Font = UiTheme.FontTitle;
            _lblSelectedRest.ForeColor = UiTheme.TextDark;
            _lblSelectedRest.Dock = DockStyle.Top;
            _lblSelectedRest.Padding = new Padding(2, 0, 0, 6);

            _categoryBar.Dock = DockStyle.Top;
            _categoryBar.Height = 46;
            _categoryBar.FlowDirection = FlowDirection.LeftToRight;
            _categoryBar.WrapContents = false;
            _categoryBar.AutoScroll = true;
            _categoryBar.BackColor = UiTheme.PageBg;
            _categoryBar.Padding = new Padding(0, 4, 0, 4);

            var scrollHost = new XtraScrollableControl
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.PageBg
            };

            _menuFlow.Dock = DockStyle.Top;
            _menuFlow.AutoSize = true;
            _menuFlow.WrapContents = true;
            _menuFlow.BackColor = UiTheme.PageBg;
            _menuFlow.Padding = new Padding(0, 8, 0, 16);
            scrollHost.Controls.Add(_menuFlow);

            rightPanel.Controls.Add(scrollHost);
            rightPanel.Controls.Add(_categoryBar);
            rightPanel.Controls.Add(_lblSelectedRest);

            mainSplit.Controls.Add(leftCard, 0, 0);
            mainSplit.Controls.Add(rightPanel, 1, 0);
            Controls.Add(mainSplit);
        }

        private async Task RestoranlariYukleAsync()
        {
            try
            {
                var liste = await _catalog.GetRestaurantsAsync();
                _restGrid.DataSource = liste.Select(r => new RestaurantRow(r.Id, r.Ad, r.Adres, r.Puan)).ToList();
                if (_restView.Columns["Id"] != null) _restView.Columns["Id"].Visible = false;
                if (_restView.Columns["Adres"] != null) _restView.Columns["Adres"].Caption = "Adres";
                if (_restView.Columns["Puan"] != null) _restView.Columns["Puan"].Caption = "★";
                _restView.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Restoranlar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task MenuYukleAsync()
        {
            if (_restView.GetFocusedRow() is not RestaurantRow secili) return;
            _lblSelectedRest.Text = $"{secili.Ad}  •  ★ {secili.Puan:0.0}";
            _selectedCategory = "Tümü";

            try
            {
                _menuItems = await _catalog.GetMenuAsync(secili.Id);
                KategorileriCiz();
                KartlariCiz();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Menü yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KategorileriCiz()
        {
            _categoryBar.Controls.Clear();
            var kategoriler = new List<string> { "Tümü" };
            kategoriler.AddRange(_menuItems.Select(m => m.Category.Ad).Distinct().OrderBy(x => x));

            foreach (var kat in kategoriler)
            {
                bool aktif = kat == _selectedCategory;
                var pill = new SimpleButton
                {
                    Text = kat,
                    AutoSize = false,
                    Size = new Size(Math.Max(78, TextRenderer.MeasureText(kat, UiTheme.FontBodyBold).Width + 28), 32),
                    Margin = new Padding(0, 0, 8, 0),
                    ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                    Cursor = Cursors.Hand
                };
                pill.Appearance.BackColor = aktif ? UiTheme.PrimaryOrange : Color.White;
                pill.Appearance.ForeColor = aktif ? Color.White : UiTheme.TextDark;
                pill.Appearance.Font = aktif ? UiTheme.FontBodyBold : UiTheme.FontBody;
                pill.Appearance.Options.UseBackColor = true;
                pill.Appearance.Options.UseForeColor = true;
                pill.Appearance.Options.UseFont = true;
                pill.Click += (_, _) =>
                {
                    _selectedCategory = kat;
                    KategorileriCiz();
                    KartlariCiz();
                };
                _categoryBar.Controls.Add(pill);
            }
        }

        private void KartlariCiz()
        {
            _menuFlow.SuspendLayout();
            foreach (Control old in _menuFlow.Controls) old.Dispose();
            _menuFlow.Controls.Clear();

            var filtreli = _selectedCategory == "Tümü" ? _menuItems : _menuItems.Where(m => m.Category.Ad == _selectedCategory).ToList();

            foreach (var urun in filtreli)
            {
                _menuFlow.Controls.Add(UrunKartiOlustur(urun));
            }
            _menuFlow.ResumeLayout();
        }

        private PanelControl UrunKartiOlustur(MenuItem urun)
        {
            var card = new PanelControl
            {
                Size = new Size(206, 272),
                Margin = new Padding(0, 0, 14, 14),
                BackColor = Color.White
            };
            UiTheme.StyleCard(card);

            var resim = ProductImages.Getir(urun.ResimDosyasi);

            card.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = UiTheme.RoundedRect(rect, 12);
                using var bg = new SolidBrush(Color.White);
                using var pen = new Pen(UiTheme.BorderColor, 1);
                e.Graphics.FillPath(bg, path);
                e.Graphics.DrawPath(pen, path);

                if (resim != null)
                {
                    ProductImages.DrawCover(e.Graphics, resim, new Rectangle(10, 10, card.Width - 21, 118), 10);
                }
                else
                {
                    var circleRect = new Rectangle((card.Width - 112) / 2, 16, 112, 112);
                    var harf = string.IsNullOrWhiteSpace(urun.Ad) ? "?" : urun.Ad.Substring(0, 1).ToUpperInvariant();
                    UiTheme.DrawCircularImage(e.Graphics, null, circleRect, harf);
                }
            };

            var lblName = new LabelControl
            {
                Text = urun.Ad,
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(14, 140),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(178, 22),
                BackColor = Color.Transparent
            };

            var lblDesc = new LabelControl
            {
                Text = string.IsNullOrWhiteSpace(urun.Aciklama) ? urun.Category.Ad : urun.Aciklama,
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(14, 163),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(178, 34),
                BackColor = Color.Transparent
            };

            var lblPrice = new LabelControl
            {
                Text = $"{urun.Fiyat:C2}",
                Font = UiTheme.FontPrice,
                ForeColor = UiTheme.TextDark,
                Location = new Point(14, 204),
                BackColor = Color.Transparent
            };

            var lblStatus = new LabelControl
            {
                Text = urun.Stokta ? "★★★★★" : "Tükendi",
                Font = new Font("Segoe UI", 9F, urun.Stokta ? FontStyle.Regular : FontStyle.Bold),
                ForeColor = urun.Stokta ? UiTheme.StarColor : UiTheme.DangerRed,
                Location = new Point(14, 234),
                BackColor = Color.Transparent
            };

            var btnAdd = new SimpleButton
            {
                Text = "+",
                Size = new Size(34, 34),
                Location = new Point(158, 222),
                Enabled = urun.Stokta
            };
            UiTheme.StyleSoftIconButton(btnAdd);
            btnAdd.Click += (_, _) => SepeteEkle(urun);

            card.Controls.AddRange(new Control[] { lblName, lblDesc, lblPrice, lblStatus, btnAdd });
            return card;
        }

        private void SepeteEkle(MenuItem urun)
        {
            try
            {
                Session.Cart.Add(urun, 1);
                XtraMessageBox.Show($"{urun.Ad} sepete eklendi.", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is StokYetersizException or DogrulamaHatasiException or ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Sepete eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
