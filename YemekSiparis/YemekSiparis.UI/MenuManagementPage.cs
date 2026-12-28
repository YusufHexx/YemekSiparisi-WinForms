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
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class MenuManagementPage : XtraUserControl
    {
        private record MenuRow(int Id, string Restoran, string Kategori, string Ad,
                          decimal Fiyat, string? Aciklama, bool Stokta);

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };
        private readonly SimpleButton _btnEkle = new() { Text = "Yeni Ürün" };
        private readonly SimpleButton _btnDuzenle = new() { Text = "Düzenle" };
        private readonly SimpleButton _btnSil = new() { Text = "Sil" };
        private List<MenuItem> _items = new();

        private RestaurantOwner Sahip => (RestaurantOwner)Session.CurrentUser!;

        public MenuManagementPage()
        {
            Dock = DockStyle.Fill;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowAutoFilterRow = true;

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _btnYenile.SetBounds(10, 10, 90, 30);
            _btnEkle.SetBounds(110, 10, 110, 30);
            _btnDuzenle.SetBounds(230, 10, 100, 30);
            _btnSil.SetBounds(340, 10, 80, 30);
            ust.Controls.AddRange(new Control[] { _btnYenile, _btnEkle, _btnDuzenle, _btnSil });

            Controls.Add(_grid);
            Controls.Add(ust);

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
            catch (Exception ex)
            {
                Hata("Menü yüklenemedi: " + ex.Message);
            }
        }

        private async Task EkleAsync()
        {
            try
            {
                var servis = ServiceFactory.CreateMenuManagementService();
                var restoranlar = await servis.GetOwnerRestaurantsAsync(Sahip.Id);
                if (restoranlar.Count == 0)
                {
                    Bilgi("Size ait bir restoran bulunamadı.");
                    return;
                }
                var kategoriler = await servis.GetCategoriesAsync();

                using var form = new MenuItemEditForm(restoranlar.Select(r => new MenuItemEditForm.Secenek(r.Id, r.Ad)), kategoriler.Select(k => new MenuItemEditForm.Secenek(k.Id, k.Ad)));
                if (form.ShowDialog(this) != DialogResult.OK) return;

                await servis.AddAsync(Sahip.Id, form.RestaurantId, form.CategoryId,form.Ad, form.Fiyat, form.Aciklama, form.Stokta);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException or ArgumentException)
            {
                Uyari(ex.Message);
            }
            catch (Exception ex)
            {
                Hata("Beklenmeyen hata: " + ex.Message);
            }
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

                await servis.UpdateAsync(Sahip.Id, urun.Id, form.CategoryId, form.Ad, form.Fiyat, form.Aciklama, form.Stokta);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException or ArgumentException)
            {
                Uyari(ex.Message);
            }
            catch (Exception ex)
            {
                Hata("Beklenmeyen hata: " + ex.Message);
            }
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
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException)
            {
                Uyari(ex.Message);
            }
            catch (Exception ex)
            {
                Hata("Beklenmeyen hata: " + ex.Message);
            }
        }

        private static void Bilgi(string m) => XtraMessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Uyari(string m) => XtraMessageBox.Show(m, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static void Hata(string m) => XtraMessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
