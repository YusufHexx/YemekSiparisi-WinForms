using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.UI
{
    public class CustomerHomePage : XtraUserControl
    {
        // Örnek kampanya verisi (dilersen DB'den çekebilirsin)
        private record CampaignBanner(string Tag, string Title, string Subtitle, string Code, Color BgStart, Color BgEnd);

        private readonly List<CampaignBanner> _banners =
        [
            new("FIRSAT", "İlk Siparişe Özel %30 İndirim", "Tüm restoranlarda geçerli, hemen sepetine ekle.", "HOSGELDIN30", Color.FromArgb(255, 92, 0), Color.FromArgb(255, 145, 77)),
            new("KARGO BEDAVA", "Gece Acıkanlara Ücretsiz Teslimat", "21:00 - 02:00 arası 150 TL ve üzeri siparişlerde.", "GECEBEDAVA", Color.FromArgb(230, 74, 25), Color.FromArgb(255, 112, 67)),
            new("COMBO", "Burger + İçecek Menülerinde 75 TL İndirim", "Seçili popüler restoranlarda bugüne özel.", "BURGER75", Color.FromArgb(245, 124, 0), Color.FromArgb(255, 183, 77))
        ];

        private int _aktifBannerIndex;
        private readonly System.Windows.Forms.Timer _sliderTimer;

        private PanelControl _bannerCard = null!;
        private LabelControl _lblTag = null!;
        private LabelControl _lblBannerTitle = null!;
        private LabelControl _lblBannerSub = null!;
        private SimpleButton _btnCopyCode = null!;
        private FlowLayoutPanel _dotsPanel = null!;
        private FlowLayoutPanel _bestSellersFlow = null!;

        public CustomerHomePage()
        {
            BackColor = UiTheme.PageBg;
            Dock = DockStyle.Fill;

            BuildUi();
            BannerGuncelle(0);
            EnCokSatanlariYukle();

            _sliderTimer = new System.Windows.Forms.Timer { Interval = 4500 };
            _sliderTimer.Tick += (_, _) =>
            {
                _aktifBannerIndex = (_aktifBannerIndex + 1) % _banners.Count;
                BannerGuncelle(_aktifBannerIndex);
            };
            _sliderTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _sliderTimer?.Dispose();
            base.Dispose(disposing);
        }

        private void BuildUi()
        {
            var scrollHost = new XtraScrollableControl
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.PageBg
            };
            Controls.Add(scrollHost);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                Padding = new Padding(4),
                BackColor = UiTheme.PageBg
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            scrollHost.Controls.Add(root);

            // 1. Karşılama Başlığı
            var headerPanel = new Panel { Height = 58, Dock = DockStyle.Top, BackColor = Color.Transparent };
            var lblWelcome = new LabelControl
            {
                Text = $"Merhaba {Session.CurrentUser?.Ad ?? "Misafir"}, bugün ne yemek istersin?",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 2)
            };
            var lblSub = new LabelControl
            {
                Text = "Sana özel kampanyalar ve en çok tercih edilen lezzetler",
                Font = UiTheme.FontBody,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(4, 34)
            };
            headerPanel.Controls.Add(lblWelcome);
            headerPanel.Controls.Add(lblSub);
            root.Controls.Add(headerPanel);

            // 2. Kampanya Slider Banner
            _bannerCard = new PanelControl
            {
                Height = 190,
                Dock = DockStyle.Top,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Margin = new Padding(0, 8, 0, 8)
            };
            _bannerCard.Paint += BannerCard_Paint;

            _lblTag = new LabelControl
            {
                Location = new Point(28, 22),
                Font = UiTheme.FontSmall,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(60, 0, 0, 0),
                Padding = new Padding(8, 3, 8, 3),
                AutoSizeMode = LabelAutoSizeMode.Default
            };
            _lblBannerTitle = new LabelControl
            {
                Location = new Point(28, 54),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White
            };
            _lblBannerSub = new LabelControl
            {
                Location = new Point(28, 96),
                Font = UiTheme.FontBody,
                ForeColor = Color.FromArgb(255, 245, 235)
            };

            _btnCopyCode = new SimpleButton
            {
                Location = new Point(28, 130),
                Size = new Size(195, 38),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            _btnCopyCode.Appearance.BackColor = Color.White;
            _btnCopyCode.Appearance.ForeColor = UiTheme.PrimaryOrange;
            _btnCopyCode.Appearance.Font = UiTheme.FontBodyBold;
            _btnCopyCode.Appearance.Options.UseBackColor = true;
            _btnCopyCode.Appearance.Options.UseForeColor = true;
            _btnCopyCode.Appearance.Options.UseFont = true;
            _btnCopyCode.Click += (_, _) =>
            {
                var kod = _banners[_aktifBannerIndex].Code;
                Clipboard.SetText(kod);
                XtraMessageBox.Show($"İndirim kodu kopyalandı: {kod}", "Kampanya", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Sağda Önceki / Sonraki okları
            var btnPrev = NavArrowButton("<", -1);
            var btnNext = NavArrowButton(">", 1);
            btnNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrev.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNext.Location = new Point(_bannerCard.Width - 52, 76);
            btnPrev.Location = new Point(_bannerCard.Width - 96, 76);

            _bannerCard.Controls.AddRange([_lblTag, _lblBannerTitle, _lblBannerSub, _btnCopyCode, btnPrev, btnNext]);
            root.Controls.Add(_bannerCard);

            // Slider nokta göstergeleri
            _dotsPanel = new FlowLayoutPanel
            {
                Height = 22,
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(4, 2, 0, 0),
                BackColor = Color.Transparent
            };
            root.Controls.Add(_dotsPanel);

            // 3. En Çok Satan Ürünler Başlığı
            var lblBestTitle = new LabelControl
            {
                Text = "En Çok Satan Ürünler",
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextDark,
                Margin = new Padding(2, 16, 0, 10)
            };
            root.Controls.Add(lblBestTitle);

            // Kart Grid (Responsive FlowLayoutPanel)
            _bestSellersFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 20)
            };
            root.Controls.Add(_bestSellersFlow);
        }

        private SimpleButton NavArrowButton(string text, int direction)
        {
            var btn = new SimpleButton
            {
                Text = text,
                Size = new Size(36, 36),
                ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Cursor = Cursors.Hand
            };
            btn.Appearance.BackColor = Color.FromArgb(70, 255, 255, 255);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = UiTheme.FontBodyBold;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.Click += (_, _) =>
            {
                _aktifBannerIndex = (_aktifBannerIndex + direction + _banners.Count) % _banners.Count;
                BannerGuncelle(_aktifBannerIndex);
            };
            return btn;
        }

        private void BannerCard_Paint(object? sender, PaintEventArgs e)
        {
            var b = _banners[_aktifBannerIndex];
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = _bannerCard.ClientRectangle;

            using var path = RoundedRect(rect, 16);
            using var brush = new LinearGradientBrush(rect, b.BgStart, b.BgEnd, LinearGradientMode.Horizontal);
            e.Graphics.FillPath(brush, path);
        }

        private void BannerGuncelle(int index)
        {
            var b = _banners[index];
            _lblTag.Text = b.Tag;
            _lblBannerTitle.Text = b.Title;
            _lblBannerSub.Text = b.Subtitle;
            _btnCopyCode.Text = $"Kodu Kopyala: {b.Code}";
            _bannerCard.Invalidate();

            // Alt noktaları yenile
            _dotsPanel.Controls.Clear();
            for (int i = 0; i < _banners.Count; i++)
            {
                int hedef = i;
                var dot = new Panel
                {
                    Size = new Size(i == index ? 26 : 10, 8),
                    Margin = new Padding(0, 4, 6, 0),
                    BackColor = i == index ? UiTheme.PrimaryOrange : UiTheme.BorderColor,
                    Cursor = Cursors.Hand
                };
                dot.Click += (_, _) =>
                {
                    _aktifBannerIndex = hedef;
                    BannerGuncelle(hedef);
                };
                _dotsPanel.Controls.Add(dot);
            }
        }

        private void EnCokSatanlariYukle()
        {
            _bestSellersFlow.Controls.Clear();

            // Burayı kendi DB/Business servisinden en çok satanları çekecek şekilde bağlayabilirsin.
            // Şimdilik tasarımın hemen görünmesi için örnek ürünler eklendi:
            var ornekler = new[]
            {
                ("Double Cheese Burger", "Burger House", 245.00m, 5),
                ("Margherita Pizza", "Napoli Pizza", 290.00m, 4),
                ("Tavuk Dürüm", "Usta Döner", 155.00m, 3),
                ("Adana Kebap Porsiyon", "Kebapçı Selim", 340.00m, 5),
                ("Crispy Chicken Menü", "Chick&Go", 225.00m, 5),
                ("Sütlaç", "Tatlıcı Baba", 110.00m, 4)
            };

            foreach (var (ad, restoran, fiyat, puan) in ornekler)
            {
                _bestSellersFlow.Controls.Add(UrunKartiOlustur(ad, restoran, fiyat, puan));
            }
        }

        private PanelControl UrunKartiOlustur(string urunAdi, string aciklama, decimal fiyat, int yildiz)
        {
            var card = new PanelControl
            {
                Size = new Size(210, 275),
                Margin = new Padding(0, 0, 14, 14),
                BackColor = Color.White
            };
            UiTheme.StyleCard(card);

            card.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = UiTheme.RoundedRect(rect, 12);
                using var bg = new SolidBrush(Color.White);
                using var pen = new Pen(UiTheme.BorderColor, 1);
                e.Graphics.FillPath(bg, path);
                e.Graphics.DrawPath(pen, path);

                // Görseldeki daire yemek görseli (İstersen MenuItem.ImagePath ile Image.FromFile ver)
                var circleRect = new Rectangle((card.Width - 116) / 2, 16, 116, 116);
                UiTheme.DrawCircularImage(e.Graphics, null, circleRect, urunAdi.Substring(0, 1).ToUpperInvariant());
            };

            var lblName = new LabelControl
            {
                Text = urunAdi,
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(14, 144),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(182, 22),
                BackColor = Color.Transparent
            };

            var lblDesc = new LabelControl
            {
                Text = aciklama,
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(14, 168),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(182, 34),
                BackColor = Color.Transparent
            };

            var lblPrice = new LabelControl
            {
                Text = $"{fiyat:N0} ₺",
                Font = UiTheme.FontPrice,
                ForeColor = UiTheme.TextDark,
                Location = new Point(14, 208),
                BackColor = Color.Transparent
            };

            var lblStars = new LabelControl
            {
                Text = new string('★', yildiz) + new string('☆', 5 - yildiz),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.StarColor,
                Location = new Point(14, 238),
                BackColor = Color.Transparent
            };

            var btnAdd = new SimpleButton
            {
                Text = "+",
                Size = new Size(34, 34),
                Location = new Point(162, 226)
            };
            UiTheme.StyleSoftIconButton(btnAdd);
            btnAdd.Click += (_, _) =>
                XtraMessageBox.Show($"{urunAdi} sepete eklendi!", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);

            card.Controls.AddRange([lblName, lblDesc, lblPrice, lblStars, btnAdd]);
            return card;
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
