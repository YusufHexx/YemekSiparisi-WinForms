using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using YemekSiparis.Business;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class MenuManagementPage : XtraUserControl
    {
        private record MenuRow(int Id, string Restoran, string Kategori, string Ad, decimal Fiyat, string? Aciklama, bool Stokta);

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };
        private readonly SimpleButton _btnEkle = new() { Text = "+ Yeni Ürün" };
        private readonly SimpleButton _btnDuzenle = new() { Text = "Düzenle" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private List<MenuItem> _items = new();

        private RestaurantOwner Sahip => (RestaurantOwner)Session.CurrentUser!;

        public MenuManagementPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);
            _view.OptionsView.ShowAutoFilterRow = true;

            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.PageBg };
            var lblTitle = new LabelControl
            {
                Text = "Menü Yönetimi",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 8)
            };

            _btnEkle.SetBounds(header.Width - 410, 8, 120, 34);
            _btnDuzenle.SetBounds(header.Width - 282, 8, 100, 34);
            _btnSil.SetBounds(header.Width - 174, 8, 76, 34);
            _btnYenile.SetBounds(header.Width - 90, 8, 88, 34);

            foreach (var b in new[] { _btnEkle, _btnDuzenle, _btnSil, _btnYenile })
                b.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiTheme.StylePrimaryButton(_btnEkle);
            UiTheme.StyleSoftIconButton(_btnDuzenle);
            UiTheme.StyleSoftIconButton(_btnYenile);
            _btnSil.Appearance.BackColor = Color.FromArgb(253, 237, 237);
            _btnSil.Appearance.ForeColor = UiTheme.DangerRed;
            _btnSil.Appearance.Font = UiTheme.FontBodyBold;
            _btnSil.Appearance.Options.UseBackColor = true;
            _btnSil.Appearance.Options.UseForeColor = true;
            _btnSil.Appearance.Options.UseFont = true;
            _btnSil.ButtonStyle = BorderStyles.NoBorder;
            _btnSil.Cursor = Cursors.Hand;

            header.Controls.AddRange(new Control[] { lblTitle, _btnEkle, _btnDuzenle, _btnSil, _btnYenile });

            var gridCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            UiTheme.StyleCard(gridCard);
            gridCard.Controls.Add(_grid);

            Controls.Add(gridCard);
            Controls.Add(header);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnEkle.Click += async (_, _) => await EkleAsync();
            _btnDuzenle.Click += async (_, _) => await DuzenleAsync();
            _btnSil.Click += async (_, _) => await SilAsync();
            _view.DoubleClick += async (_, _) => await DuzenleAsync();
            Load += async (_, _) => await YukleAsync();
        }

        private async Task YukleAsync()
        {
            try
            {
                _items = await ServiceFactory.CreateMenuManagementService().GetByOwnerAsync(Sahip.Id);
                _grid.DataSource = _items.Select(m => new MenuRow(m.Id, m.Restaurant.Ad, m.Category.Ad, m.Ad, m.Fiyat, m.Aciklama, m.Stokta)).ToList();
                _view.Columns["Id"].Visible = false;
                _view.Columns["Aciklama"].Caption = "Açıklama";
                _view.Columns["Fiyat"].DisplayFormat.FormatType = FormatType.Numeric;
                _view.Columns["Fiyat"].DisplayFormat.FormatString = "C2";
                _view.BestFitColumns();
            }
            catch (Exception ex) { Hata("Menü yüklenemedi: " + ex.Message); }
        }

        private async Task EkleAsync()
        {
            try
            {
                var servis = ServiceFactory.CreateMenuManagementService();
                var restoranlar = await servis.GetOwnerRestaurantsAsync(Sahip.Id);
                if (restoranlar.Count == 0) { Bilgi("Size ait bir restoran bulunamadı."); return; }
                var kategoriler = await servis.GetCategoriesAsync();

                using var form = new MenuItemEditForm(restoranlar.Select(r => new MenuItemEditForm.Secenek(r.Id, r.Ad)), kategoriler.Select(k => new MenuItemEditForm.Secenek(k.Id, k.Ad)));
                if (form.ShowDialog(this) != DialogResult.OK) return;

                await servis.AddAsync(Sahip.Id, form.RestaurantId, form.CategoryId, form.Ad, form.Fiyat, form.Aciklama, form.Stokta, form.YeniResimYolu);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException or ArgumentException) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private async Task DuzenleAsync()
        {
            if (_view.GetFocusedRow() is not MenuRow satir) { Bilgi("Önce bir ürün seçin."); return; }
            try
            {
                var servis = ServiceFactory.CreateMenuManagementService();
                var urun = _items.First(m => m.Id == satir.Id);
                var restoranlar = await servis.GetOwnerRestaurantsAsync(Sahip.Id);
                var kategoriler = await servis.GetCategoriesAsync();

                using var form = new MenuItemEditForm(restoranlar.Select(r => new MenuItemEditForm.Secenek(r.Id, r.Ad)), kategoriler.Select(k => new MenuItemEditForm.Secenek(k.Id, k.Ad)), urun);
                if (form.ShowDialog(this) != DialogResult.OK) return;

                await servis.UpdateAsync(Sahip.Id, urun.Id, form.CategoryId, form.Ad, form.Fiyat, form.Aciklama, form.Stokta, form.YeniResimYolu, form.ResimKaldirildi);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException or ArgumentException) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private async Task SilAsync()
        {
            if (_view.GetFocusedRow() is not MenuRow satir) { Bilgi("Önce bir ürün seçin."); return; }
            if (XtraMessageBox.Show($"'{satir.Ad}' silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await ServiceFactory.CreateMenuManagementService().DeleteAsync(Sahip.Id, satir.Id);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private static void Bilgi(string m) => XtraMessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Uyari(string m) => XtraMessageBox.Show(m, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static void Hata(string m) => XtraMessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
