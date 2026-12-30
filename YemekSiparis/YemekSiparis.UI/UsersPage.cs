using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YemekSiparis.Business;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI;

public class UsersPage : XtraUserControl
{
    private record UserRow(int Id, string Ad, string Email, string Rol, bool SahipMi);

    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly SimpleButton _btnYenile = new() { Text = "Yenile", Size = new Size(90, 34) };
    private readonly SimpleButton _btnYeni = new() { Text = "Yeni Kullanıcı", Size = new Size(130, 34) };
    private readonly SimpleButton _btnRestoran = new() { Text = "Restoran Ekle", Size = new Size(130, 34) };
    private readonly SimpleButton _btnSil = new() { Text = "Sil", Size = new Size(80, 34) };

    public UsersPage()
    {
        Dock = DockStyle.Fill;
        BackColor = UiTheme.PageBg;

        _view = new GridView(_grid);
        _grid.MainView = _view;
        UiTheme.StyleGrid(_view);
        _view.OptionsView.ShowAutoFilterRow = true;

        var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = UiTheme.PageBg };
        var baslik = new LabelControl
        {
            Text = "Kullanıcılar",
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
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(0, 6, 0, 0),
            BackColor = UiTheme.PageBg
        };
     
        foreach (var b in new[] { _btnYenile, _btnSil, _btnRestoran, _btnYeni })
        {
            b.Margin = new Padding(8, 0, 0, 0);
            UiTheme.StylePrimaryButton(b);
            butonlar.Controls.Add(b);
        }
        header.Controls.AddRange(new Control[] { baslik, butonlar });

        var kart = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(12) };
        UiTheme.StyleCard(kart);
        kart.Controls.Add(_grid);

        Controls.Add(kart);
        Controls.Add(header);

        _btnYenile.Click += async (_, _) => await YukleAsync();
        _btnYeni.Click += async (_, _) => await KullaniciEkleAsync();
        _btnRestoran.Click += async (_, _) => await RestoranEkleAsync();
        _btnSil.Click += async (_, _) => await SilAsync();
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

    private async Task KullaniciEkleAsync()
    {
        using var form = new StaffEditForm();
        while (form.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                await ServiceFactory.CreateAdminService().AddStaffAsync(form.Rol, form.Ad, form.Email, form.Parola);
                await YukleAsync();
                return;
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); return; }
        }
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
            XtraMessageBox.Show($"'{ad}' restoranı {satir.Ad} adlı sahibe eklendi.", "Başarılı",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
        catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
    }

    private async Task SilAsync()
    {
        if (_view.GetFocusedRow() is not UserRow satir)
        {
            Uyari("Önce listeden bir kullanıcı seçin.");
            return;
        }
        if (XtraMessageBox.Show($"'{satir.Ad}' ({satir.Rol}) kullanıcısı kalıcı olarak silinsin mi?", "Onay",MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try
        {
            await ServiceFactory.CreateAdminService().DeleteUserAsync(Session.CurrentUser!.Id, satir.Id);
            await YukleAsync();
        }
        catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
        catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
    }

    private static void Uyari(string m) => XtraMessageBox.Show(m, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    private static void Hata(string m) => XtraMessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}