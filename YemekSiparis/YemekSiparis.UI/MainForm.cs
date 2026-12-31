using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using System.IO;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.UI
{
    public partial class MainForm : FluentDesignForm
    {
        public bool LogoutRequested { get; private set; }
        private AccordionControlElement? _aktifOge;
        public MainForm()
        {
            InitializeComponent();
            var user = Session.CurrentUser!;
            TasarimiUygula(user);
            //Text = $"Yemek Sipariş - {user.Ad} ({user.Rol})";
            MenuKur(user);
        }
        private void TasarimiUygula(User user)
        {
            LogoUygula();
            Text = $"Yemek Sipariş  •  {user.Ad} ({user.Rol})";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1024, 640);
            Size = new Size(1240, 760);
        
            fluentDesignFormContainer1.BackColor = UiTheme.PageBg;
            fluentDesignFormContainer1.Padding = new Padding(16);

            accordionControl1.BackColor = UiTheme.SidebarBg;
            accordionControl1.Appearance.AccordionControl.BackColor = UiTheme.SidebarBg;
            accordionControl1.Appearance.AccordionControl.Options.UseBackColor = true;
            accordionControl1.AllowItemSelection = true;
            accordionControl1.ShowFilterControl = ShowFilterControl.Never;
            accordionControl1.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.True;

            accordionControl1.Appearance.Item.Normal.Font = UiTheme.FontBody;
            accordionControl1.Appearance.Item.Normal.ForeColor = UiTheme.TextDark;
            accordionControl1.Appearance.Item.Normal.Options.UseFont = true;
            accordionControl1.Appearance.Item.Normal.Options.UseForeColor = true;

            accordionControl1.Appearance.Item.Hovered.BackColor = UiTheme.SoftOrangeBg;
            accordionControl1.Appearance.Item.Hovered.ForeColor = UiTheme.PrimaryOrange;
            accordionControl1.Appearance.Item.Hovered.Options.UseBackColor = true;
            accordionControl1.Appearance.Item.Hovered.Options.UseForeColor = true;

            accordionControl1.Appearance.Item.Pressed.BackColor = UiTheme.SoftOrangeBg;
            accordionControl1.Appearance.Item.Pressed.ForeColor = UiTheme.PrimaryOrange;
            accordionControl1.Appearance.Item.Pressed.Font = UiTheme.FontBodyBold;
            accordionControl1.Appearance.Item.Pressed.Options.UseBackColor = true;
            accordionControl1.Appearance.Item.Pressed.Options.UseForeColor = true;
            accordionControl1.Appearance.Item.Pressed.Options.UseFont = true;
        }
        private void MenuKur(User user)
        {
            accordionControl1.Elements.Clear();

            var grup = new AccordionControlElement
            {
                Text = user.Rol.ToString().ToUpperInvariant(),
                Style = ElementStyle.Group,
                Expanded = true
            };
            grup.Appearance.Normal.Font = UiTheme.FontSmall;
            grup.Appearance.Normal.ForeColor = UiTheme.PrimaryOrange;
            grup.Appearance.Normal.Options.UseFont = true;
            grup.Appearance.Normal.Options.UseForeColor = true;
            accordionControl1.Elements.Add(grup);

            AccordionControlElement? ilkOge = null;
            Func<UserControl>? ilkSayfaUretici = null;

            void Ekle(string baslik, Func<UserControl> uret)
            {
                var oge = MenuOgesiOlustur(baslik, uret);
                grup.Elements.Add(oge);
                if (ilkOge == null)
                {
                    ilkOge = oge;
                    ilkSayfaUretici = uret;
                }
            }

            switch (user)
            {
                case Customer:
                    Ekle("Ana Sayfa", () => new CustomerHomePage());
                    Ekle("Restoranlar", () => new RestaurantsPage());
                    Ekle("Sepetim", () => new CartPage());
                    Ekle("Siparişlerim", () => new OrdersPage());
                    Ekle("Yorumlar", () => new ReviewsPage());
                    Ekle("Akıllı Arama", () => new AiSearchPage());
                    Ekle("Profilim", () => new ProfilePage());

                    break;
                case RestaurantOwner:
                    MenuOgesiEkle("Gelen Siparişler", () => new OwnerOrdersPage());
                    MenuOgesiEkle("Menü Yönetimi", () => new MenuManagementPage());
                    break;
                case Courier:
                    MenuOgesiEkle("Teslimatlarım", () => new CourierPage());
                    break;
                case Admin:
                    MenuOgesiEkle("Genel Bakış", () => new AdminDashboardPage());
                    MenuOgesiEkle("Tüm Siparişler", () => new AdminOrdersPage());
                    MenuOgesiEkle("Kullanıcılar", () => new UsersPage());
                    MenuOgesiEkle("Kampanyalar", () => new CampaignsPage());
                    break;
            }

            var ayirici = new AccordionControlSeparator();
            accordionControl1.Elements.Add(ayirici);

            var cikis = new AccordionControlElement
            {
                Text = "Çıkış Yap",
                Style = ElementStyle.Item,
                Height = 42
            };
            cikis.Appearance.Normal.ForeColor = UiTheme.DangerRed;
            cikis.Appearance.Normal.Font = UiTheme.FontBodyBold;
            cikis.Appearance.Normal.Options.UseForeColor = true;
            cikis.Appearance.Normal.Options.UseFont = true;
            cikis.Click += (_, _) =>
            {
                Session.CurrentUser = null;
                Session.Cart.Clear();
                LogoutRequested = true;
                Close();
            };
            accordionControl1.Elements.Add(cikis);

            if (ilkOge != null && ilkSayfaUretici != null)
            {
                AktifOgeyiGuncelle(ilkOge);
                SayfaGoster(ilkSayfaUretici());
            }
        }

        private void MenuOgesiEkle(string baslik, Func<UserControl> sayfaUret)
        {
            var oge = new AccordionControlElement { Text = baslik, Style = ElementStyle.Item };
            oge.Click += (_, _) => SayfaGoster(sayfaUret());
            accordionControl1.Elements.Add(oge);
        }

        private void SayfaGoster(UserControl sayfa)
        {
            fluentDesignFormContainer1.SuspendLayout();
            foreach (Control eski in fluentDesignFormContainer1.Controls)
                eski.Dispose();
            fluentDesignFormContainer1.Controls.Clear();

            sayfa.Dock = DockStyle.Fill;
            sayfa.BackColor = UiTheme.PageBg;
            fluentDesignFormContainer1.Controls.Add(sayfa);
            fluentDesignFormContainer1.ResumeLayout();
        }

        private AccordionControlElement MenuOgesiOlustur(string baslik, Func<UserControl> sayfaUret)
        {
            var oge = new AccordionControlElement
            {
                Text = baslik,
                Style = ElementStyle.Item,
                Height = 44
            };
            oge.Click += (_, _) =>
            {
                AktifOgeyiGuncelle(oge);
                SayfaGoster(sayfaUret());
            };
            return oge;
        }

        private void AktifOgeyiGuncelle(AccordionControlElement secilen)
        {
            if (_aktifOge != null)
            {
                _aktifOge.Appearance.Normal.BackColor = Color.Transparent;
                _aktifOge.Appearance.Normal.ForeColor = UiTheme.TextDark;
                _aktifOge.Appearance.Normal.Font = UiTheme.FontBody;
                _aktifOge.Appearance.Normal.Options.UseBackColor = true;
                _aktifOge.Appearance.Normal.Options.UseForeColor = true;
                _aktifOge.Appearance.Normal.Options.UseFont = true;
            }

            _aktifOge = secilen;
            _aktifOge.Appearance.Normal.BackColor = UiTheme.PrimaryOrange;
            _aktifOge.Appearance.Normal.ForeColor = Color.White;
            _aktifOge.Appearance.Normal.Font = UiTheme.FontBodyBold;
            _aktifOge.Appearance.Normal.Options.UseBackColor = true;
            _aktifOge.Appearance.Normal.Options.UseForeColor = true;
            _aktifOge.Appearance.Normal.Options.UseFont = true;
        }

        private void LogoUygula()
        {
            var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logohex.jpeg");
            if (!File.Exists(logoPath)) return;

            using var src = Image.FromFile(logoPath);
            using var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawImage(src, 0, 0, 32, 32);
            }

            IconOptions.Image = (Image)bmp.Clone();
            Icon = Icon.FromHandle(bmp.GetHicon());
        }

    }
}
