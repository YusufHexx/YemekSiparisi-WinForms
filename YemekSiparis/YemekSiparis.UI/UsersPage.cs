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
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class UsersPage : XtraUserControl
    {
        private record UserRow(int Id, string Ad, string Email, string Rol, bool SahipMi);

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };
        private readonly SimpleButton _btnKurye = new() { Text = "Yeni Kurye" };
        private readonly SimpleButton _btnSahip = new() { Text = "Yeni Restoran Sahibi" };
        private readonly SimpleButton _btnRestoran = new() { Text = "Seçili Sahibe Restoran Ekle" };

        public UsersPage()
        {
            Dock = DockStyle.Fill;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowAutoFilterRow = true;

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _btnYenile.SetBounds(10, 10, 90, 30);
            _btnKurye.SetBounds(110, 10, 110, 30);
            _btnSahip.SetBounds(230, 10, 170, 30);
            _btnRestoran.SetBounds(410, 10, 210, 30);
            ust.Controls.AddRange(new Control[] { _btnYenile, _btnKurye, _btnSahip, _btnRestoran });

            Controls.Add(_grid);
            Controls.Add(ust);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnKurye.Click += async (_, _) => await PersonelEkleAsync(StaffRole.Kurye, "Yeni Kurye");
            _btnSahip.Click += async (_, _) => await PersonelEkleAsync(StaffRole.RestoranSahibi, "Yeni Restoran Sahibi");
            _btnRestoran.Click += async (_, _) => await RestoranEkleAsync();
            Load += async (_, _) => await YukleAsync();
        }

        private async Task YukleAsync()
        {
            try
            {
                var liste = await ServiceFactory.CreateAdminService().GetUsersAsync();
                _grid.DataSource = liste.Select(u => new UserRow(u.Id, u.Ad, u.Email, u.Rol, u is RestaurantOwner)).ToList();
                _view.Columns["Id"].Visible = false;
                _view.Columns["SahipMi"].Visible = false;
                _view.Columns["Email"].Caption = "E-posta";
                _view.BestFitColumns();
            }
            catch (Exception ex)
            {
                Hata("Kullanıcılar yüklenemedi: " + ex.Message);
            }
        }

        private async Task PersonelEkleAsync(StaffRole rol, string baslik)
        {
            using var form = new StaffEditForm(baslik);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                await ServiceFactory.CreateAdminService().AddStaffAsync(rol, form.Ad, form.Email, form.Parola);
                await YukleAsync();
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private async Task RestoranEkleAsync()
        {
            if (_view.GetFocusedRow() is not UserRow satir || !satir.SahipMi)
            {
                Uyari("Önce listeden bir restoran sahibi seçin.");
                return;
            }
            var ad = XtraInputBox.Show("Restoran adı:", "Yeni Restoran", "");
            if (string.IsNullOrWhiteSpace(ad)) return;
            var adres = XtraInputBox.Show("Restoran adresi:", "Yeni Restoran", "");
            if (adres == null) return;

            try
            {
                await ServiceFactory.CreateAdminService().AddRestaurantAsync(satir.Id, ad, adres);
                XtraMessageBox.Show($"'{ad}' restoranı {satir.Ad} adlı sahibe eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private static void Uyari(string m) => XtraMessageBox.Show(m, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static void Hata(string m) => XtraMessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
