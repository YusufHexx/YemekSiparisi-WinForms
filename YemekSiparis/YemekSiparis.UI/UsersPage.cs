using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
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
        private readonly SimpleButton _btnKurye = new() { Text = "+ Yeni Kurye" };
        private readonly SimpleButton _btnSahip = new() { Text = "+ Restoran Sahibi" };
        private readonly SimpleButton _btnRestoran = new() { Text = "Sahibe Restoran Ekle" };

        public UsersPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);
            _view.OptionsView.ShowAutoFilterRow = true;

            _view.RowCellStyle += (_, e) =>
            {
                if (e.Column.FieldName != "Rol") return;
                e.Appearance.Font = UiTheme.FontBodyBold;
                e.Appearance.ForeColor = e.CellValue?.ToString() switch
                {
                    "Admin" => UiTheme.DangerRed,
                    "RestoranSahibi" or "Restoran Sahibi" => UiTheme.PrimaryOrange,
                    "Kurye" => Color.FromArgb(40, 155, 75),
                    _ => UiTheme.TextDark
                };
            };

            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.PageBg };
            var lblTitle = new LabelControl
            {
                Text = "Kullanıcılar",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 8)
            };

            _btnKurye.SetBounds(header.Width - 556, 8, 120, 34);
            _btnSahip.SetBounds(header.Width - 428, 8, 148, 34);
            _btnRestoran.SetBounds(header.Width - 272, 8, 170, 34);
            _btnYenile.SetBounds(header.Width - 94, 8, 92, 34);

            foreach (var b in new[] { _btnKurye, _btnSahip, _btnRestoran, _btnYenile })
                b.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiTheme.StylePrimaryButton(_btnKurye);
            UiTheme.StylePrimaryButton(_btnSahip);
            UiTheme.StyleSoftIconButton(_btnRestoran);
            UiTheme.StyleSoftIconButton(_btnYenile);

            header.Controls.AddRange(new Control[] { lblTitle, _btnKurye, _btnSahip, _btnRestoran, _btnYenile });

            var gridCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            UiTheme.StyleCard(gridCard);
            gridCard.Controls.Add(_grid);

            Controls.Add(gridCard);
            Controls.Add(header);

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
            catch (Exception ex) { Hata("Kullanıcılar yüklenemedi: " + ex.Message); }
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
