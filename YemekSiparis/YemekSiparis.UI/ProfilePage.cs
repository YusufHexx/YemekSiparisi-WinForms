using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YemekSiparis.Business;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class ProfilePage : XtraUserControl
    {
        private record AddressRow(int Id, string Baslik, string AcikAdres);

        private readonly TextEdit _ad = new();
        private readonly TextEdit _email = new();
        private readonly TextEdit _emailParola = new();
        private readonly SimpleButton _btnProfil = new() { Text = "Bilgileri Kaydet", Size = new Size(180, 34) };

        private readonly TextEdit _mevcut = new();
        private readonly TextEdit _yeni = new();
        private readonly TextEdit _tekrar = new();
        private readonly SimpleButton _btnParola = new() { Text = "Parolayı Değiştir", Size = new Size(180, 34) };

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnEkle = new() { Text = "Yeni Adres", Size = new Size(110, 32) };
        private readonly SimpleButton _btnDuzenle = new() { Text = "Düzenle", Size = new Size(100, 32) };
        private readonly SimpleButton _btnSil = new() { Text = "Sil", Size = new Size(80, 32) };

        private int KullaniciId => Session.CurrentUser!.Id;

        public ProfilePage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);

            BuildUi();

            _ad.Text = Session.CurrentUser!.Ad;
            _email.Text = Session.CurrentUser.Email;

            _btnProfil.Click += async (_, _) => await ProfilKaydetAsync();
            _btnParola.Click += async (_, _) => await ParolaDegistirAsync();
            _btnEkle.Click += async (_, _) => await AdresEkleAsync();
            _btnDuzenle.Click += async (_, _) => await AdresDuzenleAsync();
            _btnSil.Click += async (_, _) => await AdresSilAsync();
            Load += async (_, _) => await AdresleriYukleAsync();
        }

        private void BuildUi()
        {
            var kok = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.PageBg
            };
            kok.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400));
            kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var sol = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.PageBg, Margin = new Padding(0, 0, 14, 0) };

            var profilKart = KartOlustur("Hesap Bilgileri", 280);
            Alan(profilKart, "Ad Soyad", _ad, 48);
            Alan(profilKart, "E-posta", _email, 108);
            Alan(profilKart, "Mevcut parola (yalnızca e-posta değişirse gerekli)", _emailParola, 168, parola: true);
            _btnProfil.Location = new Point(16, 232);
            UiTheme.StylePrimaryButton(_btnProfil);
            profilKart.Controls.Add(_btnProfil);

            var parolaKart = KartOlustur("Parola Değiştir", 280);
            Alan(parolaKart, "Mevcut parola", _mevcut, 48, parola: true);
            Alan(parolaKart, "Yeni parola (en az 6 karakter)", _yeni, 108, parola: true);
            Alan(parolaKart, "Yeni parola (tekrar)", _tekrar, 168, parola: true);
            _btnParola.Location = new Point(16, 232);
            UiTheme.StylePrimaryButton(_btnParola);
            parolaKart.Controls.Add(_btnParola);

            sol.Controls.Add(parolaKart);
            sol.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 14, BackColor = UiTheme.PageBg });
            sol.Controls.Add(profilKart);

            var adresKart = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(12) };
            UiTheme.StyleCard(adresKart);
            var baslik = new LabelControl
            {
                Text = "Adreslerim",
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Padding = new Padding(4, 0, 0, 8)
            };
            var butonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };
            UiTheme.StylePrimaryButton(_btnEkle);
            _btnSil.Appearance.ForeColor = UiTheme.DangerRed;
            _btnSil.Appearance.Options.UseForeColor = true;
            foreach (var b in new[] { _btnEkle, _btnDuzenle, _btnSil }) b.Margin = new Padding(0, 0, 8, 0);
            butonlar.Controls.AddRange(new Control[] { _btnEkle, _btnDuzenle, _btnSil });

            adresKart.Controls.Add(_grid);
            adresKart.Controls.Add(butonlar);
            adresKart.Controls.Add(baslik);

            kok.Controls.Add(sol, 0, 0);
            kok.Controls.Add(adresKart, 1, 0);
            Controls.Add(kok);
        }

        private static PanelControl KartOlustur(string baslik, int yukseklik)
        {
            var kart = new PanelControl { Dock = DockStyle.Top, Height = yukseklik };
            UiTheme.StyleCard(kart);
            kart.Controls.Add(new LabelControl
            {
                Text = baslik,
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(16, 12)
            });
            return kart;
        }

        private static void Alan(PanelControl kart, string etiket, TextEdit kutu, int y, bool parola = false)
        {
            kart.Controls.Add(new LabelControl
            {
                Text = etiket,
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(16, y)
            });
            kutu.SetBounds(16, y + 20, 350, 28);
            if (parola) kutu.Properties.PasswordChar = '*';
            kart.Controls.Add(kutu);
        }

        private async Task ProfilKaydetAsync()
        {
            _btnProfil.Enabled = false;
            try
            {
                var guncel = await ServiceFactory.CreateAuthService().UpdateProfileAsync(KullaniciId, _ad.Text, _email.Text, _emailParola.Text);
                Session.CurrentUser = guncel;
                _emailParola.Text = "";
                Bilgi("Bilgileriniz güncellendi. Ad değişikliği ana sayfada bir sonraki girişte görünür.");
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or ArgumentException) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
            finally { _btnProfil.Enabled = true; }
        }

        private async Task ParolaDegistirAsync()
        {
            if (_yeni.Text != _tekrar.Text)
            {
                Uyari("Yeni parola ile tekrarı eşleşmiyor.");
                return;
            }

            _btnParola.Enabled = false;
            try
            {
                await ServiceFactory.CreateAuthService().ChangePasswordAsync(KullaniciId, _mevcut.Text, _yeni.Text);
                _mevcut.Text = _yeni.Text = _tekrar.Text = "";
                Bilgi("Parolanız değiştirildi.");
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
            finally { _btnParola.Enabled = true; }
        }

        private async Task AdresleriYukleAsync()
        {
            try
            {
                var liste = await ServiceFactory.CreateAddressService().GetByCustomerAsync(KullaniciId);
                _grid.DataSource = liste.Select(a => new AddressRow(a.Id, a.Baslik, a.AcikAdres)).ToList();
                _view.Columns["Id"].Visible = false;
                _view.Columns["Baslik"].Caption = "Başlık";
                _view.Columns["AcikAdres"].Caption = "Adres";
                _view.BestFitColumns();
            }
            catch (Exception ex) { Hata("Adresler yüklenemedi: " + ex.Message); }
        }

        private async Task AdresEkleAsync()
        {
            var baslik = XtraInputBox.Show("Adres başlığı (Ev, İş...):", "Yeni Adres", "Ev");
            if (string.IsNullOrWhiteSpace(baslik)) return;
            var acik = XtraInputBox.Show("Açık adres:", "Yeni Adres", "");
            if (acik == null) return;

            try
            {
                await ServiceFactory.CreateAddressService().AddAsync(KullaniciId, baslik, acik);
                await AdresleriYukleAsync();
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private async Task AdresDuzenleAsync()
        {
            if (_view.GetFocusedRow() is not AddressRow satir) { Bilgi("Önce bir adres seçin."); return; }

            var baslik = XtraInputBox.Show("Adres başlığı:", "Adresi Düzenle", satir.Baslik);
            if (string.IsNullOrWhiteSpace(baslik)) return;
            var acik = XtraInputBox.Show("Açık adres:", "Adresi Düzenle", satir.AcikAdres);
            if (acik == null) return;

            try
            {
                await ServiceFactory.CreateAddressService().UpdateAsync(KullaniciId, satir.Id, baslik, acik);
                await AdresleriYukleAsync();
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private async Task AdresSilAsync()
        {
            if (_view.GetFocusedRow() is not AddressRow satir) { Bilgi("Önce bir adres seçin."); return; }
            if (XtraMessageBox.Show($"'{satir.Baslik}' adresi silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await ServiceFactory.CreateAddressService().DeleteAsync(KullaniciId, satir.Id);
                await AdresleriYukleAsync();
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private static void Bilgi(string m) => XtraMessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private static void Uyari(string m) => XtraMessageBox.Show(m, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static void Hata(string m) => XtraMessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
