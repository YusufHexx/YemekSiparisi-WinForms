using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.UI
{
    public partial class MainForm : FluentDesignForm
    {
        public bool LogoutRequested { get; private set; }
        public MainForm()
        {
            InitializeComponent();
            var user = Session.CurrentUser!;
            Text = $"Yemek Sipariş - {user.Ad} ({user.Rol})";
            MenuKur(user);
        }
        private void MenuKur(User user)
        {
            accordionControl1.Elements.Clear();

            switch (user)
            {
                case Customer:
                    MenuOgesiEkle("Restoranlar", () => new RestaurantsPage());
                    MenuOgesiEkle("Sepetim", () => new CartPage());
                    MenuOgesiEkle("Siparişlerim", () => new OrdersPage());
                    MenuOgesiEkle("Akıllı Arama", () => new AiSearchPage());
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
                    break;
            }

            SayfaGoster(new RestaurantsPage());

            var cikis = new AccordionControlElement { Text = "Çıkış Yap", Style = ElementStyle.Item };
            cikis.Click += (_, _) =>
            {
                Session.CurrentUser = null;
                Session.Cart.Clear();
                LogoutRequested = true;
                Close();
            };
            accordionControl1.Elements.Add(cikis);
        }

        private void MenuOgesiEkle(string baslik, Func<UserControl> sayfaUret)
        {
            var oge = new AccordionControlElement { Text = baslik, Style = ElementStyle.Item };
            oge.Click += (_, _) => SayfaGoster(sayfaUret());
            accordionControl1.Elements.Add(oge);
        }

        private void SayfaGoster(UserControl sayfa)
        {
            foreach (Control eski in fluentDesignFormContainer1.Controls)
                eski.Dispose();
            fluentDesignFormContainer1.Controls.Clear();
            sayfa.Dock = DockStyle.Fill;
            fluentDesignFormContainer1.Controls.Add(sayfa);
        }
    }
}
