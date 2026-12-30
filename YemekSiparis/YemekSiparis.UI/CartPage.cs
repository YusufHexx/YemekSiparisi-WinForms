using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using YemekSiparis.Business;
using YemekSiparis.Business.Discounts;
using YemekSiparis.Business.Payments;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.UI
{
    public class CartPage : XtraUserControl
    {
        private record CartRow(int Id, string Urun, int Adet, decimal Fiyat, decimal AraToplam);
        private record AddressItem(int Id, string Metin);

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SpinEdit _adet = new();
        private readonly SimpleButton _btnGuncelle = new() { Text = "Adedi Güncelle" };
        private readonly SimpleButton _btnSil = new() { Text = "Ürünü Çıkar" };
        private readonly SimpleButton _btnBosalt = new() { Text = "Sepeti Boşalt" };
        private readonly LookUpEdit _adres = new();
        private readonly SimpleButton _btnAdresEkle = new() { Text = "+ Yeni Adres" };
        private readonly ComboBoxEdit _odeme = new();
        private readonly TextEdit _kart = new();
        private readonly TextEdit _kupon = new();
        private readonly SimpleButton _btnKupon = new() { Text = "Uygula" };
        private readonly LabelControl _toplam = new();
        private readonly SimpleButton _btnSiparis = new() { Text = "Siparişi Ver" };
        private IDiscountStrategy? _indirim;

        private Customer Musteri => (Customer)Session.CurrentUser!;

        public CartPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);

            _adet.Properties.MinValue = 1;
            _adet.Properties.MaxValue = 50;
            _adet.Value = 1;

            _adres.Properties.Columns.Add(new LookUpColumnInfo("Metin", "Adres"));
            _adres.Properties.DisplayMember = "Metin";
            _adres.Properties.ValueMember = "Id";
            _adres.Properties.ShowHeader = false;
            _adres.Properties.NullText = "Teslimat adresi seçin";

            _odeme.Properties.Items.AddRange(new[] { "Kapıda Nakit", "Kart" });
            _odeme.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _odeme.SelectedIndex = 0;

            _kart.Properties.NullValuePrompt = "16 haneli kart numarası";
            _kart.Properties.NullValuePromptShowForEmptyValue = true;
            _kart.Properties.MaxLength = 19;
            _kart.Enabled = false;

            _kupon.Properties.NullValuePrompt = "Kupon kodu";
            _kupon.Properties.NullValuePromptShowForEmptyValue = true;

            _toplam.Appearance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _toplam.Appearance.ForeColor = UiTheme.TextDark;
            _toplam.AutoSizeMode = LabelAutoSizeMode.Vertical;

            BuildUi();

            _odeme.SelectedIndexChanged += (_, _) => _kart.Enabled = _odeme.SelectedIndex == 1;
            _btnGuncelle.Click += (_, _) => Guvenli(() =>
            {
                if (_view.GetFocusedRow() is CartRow s) { Session.Cart.SetQuantity(s.Id, (int)_adet.Value); Yenile(); }
            });
            _btnSil.Click += (_, _) => Guvenli(() =>
            {
                if (_view.GetFocusedRow() is CartRow s) { Session.Cart.Remove(s.Id); Yenile(); }
            });
            _btnBosalt.Click += (_, _) => { Session.Cart.Clear(); Yenile(); };
            _btnKupon.Click += async (_, _) => await KuponUygulaAsync();
            _btnAdresEkle.Click += async (_, _) => await AdresEkleAsync();
            _btnSiparis.Click += async (_, _) => await SiparisVerAsync();

            Load += async (_, _) => { Yenile(); await AdresleriYukleAsync(); };
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.PageBg
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));

            var leftCard = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0) };
            UiTheme.StyleCard(leftCard);
            leftCard.Padding = new Padding(12);

            var lblTitle = new LabelControl
            {
                Text = "Sepetim",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Padding = new Padding(4, 2, 0, 10)
            };

            var toolbar = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(0, 8, 0, 0) };
            _adet.SetBounds(0, 10, 68, 30);
            _btnGuncelle.SetBounds(76, 8, 128, 32);
            UiTheme.StyleSoftIconButton(_btnGuncelle);
            _btnSil.SetBounds(212, 8, 110, 32);
            UiTheme.StyleSoftIconButton(_btnSil);
            _btnBosalt.SetBounds(330, 8, 116, 32);
            _btnBosalt.Appearance.BackColor = Color.FromArgb(253, 237, 237);
            _btnBosalt.Appearance.ForeColor = UiTheme.DangerRed;
            _btnBosalt.Appearance.Font = UiTheme.FontBodyBold;
            _btnBosalt.Appearance.Options.UseBackColor = true;
            _btnBosalt.Appearance.Options.UseForeColor = true;
            _btnBosalt.Appearance.Options.UseFont = true;
            _btnBosalt.ButtonStyle = BorderStyles.NoBorder;
            _btnBosalt.Cursor = Cursors.Hand;

            toolbar.Controls.AddRange(new Control[] { _adet, _btnGuncelle, _btnSil, _btnBosalt });
            leftCard.Controls.Add(_grid);
            leftCard.Controls.Add(toolbar);
            leftCard.Controls.Add(lblTitle);

            var rightCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(18) };
            UiTheme.StyleCard(rightCard);

            var lblOzet = new LabelControl
            {
                Text = "Sipariş Özeti",
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(18, 18)
            };

            var lblAdres = new LabelControl { Text = "Teslimat Adresi", Font = UiTheme.FontBodyBold, ForeColor = UiTheme.TextDark, Location = new Point(18, 56) };
            _adres.SetBounds(18, 78, 320, 32);
            _btnAdresEkle.SetBounds(18, 116, 120, 30);
            UiTheme.StyleSoftIconButton(_btnAdresEkle);

            var lblOdeme = new LabelControl { Text = "Ödeme Yöntemi", Font = UiTheme.FontBodyBold, ForeColor = UiTheme.TextDark, Location = new Point(18, 162) };
            _odeme.SetBounds(18, 184, 320, 32);
            _kart.SetBounds(18, 224, 320, 32);

            var lblKupon = new LabelControl { Text = "İndirim Kuponu", Font = UiTheme.FontBodyBold, ForeColor = UiTheme.TextDark, Location = new Point(18, 272) };
            _kupon.SetBounds(18, 294, 222, 32);
            _btnKupon.SetBounds(248, 293, 90, 32);
            UiTheme.StyleSoftIconButton(_btnKupon);

            var divider = new Panel { BackColor = UiTheme.BorderColor, Location = new Point(18, 348), Size = new Size(320, 1) };

            _toplam.SetBounds(18, 364, 320, 50);

            _btnSiparis.SetBounds(18, 424, 320, 44);
            UiTheme.StylePrimaryButton(_btnSiparis);

            rightCard.Controls.AddRange(new Control[]
            {
                lblOzet, lblAdres, _adres, _btnAdresEkle,
                lblOdeme, _odeme, _kart,
                lblKupon, _kupon, _btnKupon,
                divider, _toplam, _btnSiparis
            });

            layout.Controls.Add(leftCard, 0, 0);
            layout.Controls.Add(rightCard, 1, 0);
            Controls.Add(layout);
        }

        private static void Guvenli(Action islem)
        {
            try { islem(); }
            catch (Exception ex) when (ex is DogrulamaHatasiException or ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Yenile()
        {
            _grid.DataSource = Session.Cart.Items.Select(kv => new CartRow(kv.Key.Id, kv.Key.Ad, kv.Value, kv.Key.Fiyat, kv.Key.Fiyat * kv.Value)).ToList();

            if (_view.Columns["Id"] != null)
            {
                _view.Columns["Id"].Visible = false;
                foreach (var kolon in new[] { "Fiyat", "AraToplam" })
                {
                    _view.Columns[kolon].DisplayFormat.FormatType = FormatType.Numeric;
                    _view.Columns[kolon].DisplayFormat.FormatString = "C2";
                }
                _view.Columns["AraToplam"].Caption = "Ara Toplam";
                _view.BestFitColumns();
            }
            ToplamGuncelle();
        }

        private void ToplamGuncelle()
        {
            var t = Session.Cart.Toplam;
            _toplam.Text = _indirim == null
                ? $"Toplam: {t:C2}"
                : $"Ara toplam: {t:C2}\n{_indirim.Ad}: {_indirim.IndirimUygula(t):C2}";
        }

        private async Task KuponUygulaAsync()
        {
            _btnKupon.Enabled = false;
            try
            {
                _indirim = await ServiceFactory.CreateCampaignService().GetDiscountAsync(_kupon.Text, Session.Cart.Toplam);
                ToplamGuncelle();
            }
            catch (DogrulamaHatasiException ex)
            {
                _indirim = null;
                ToplamGuncelle();
                XtraMessageBox.Show(ex.Message, "Kupon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _indirim = null;
                ToplamGuncelle();
                XtraMessageBox.Show("Kupon doğrulanamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnKupon.Enabled = true;
            }
        }

        private async Task AdresleriYukleAsync()
        {
            try
            {
                var liste = await ServiceFactory.CreateAddressService().GetByCustomerAsync(Musteri.Id);
                _adres.Properties.DataSource = liste.Select(a => new AddressItem(a.Id, $"{a.Baslik} - {a.AcikAdres}")).ToList();
                if (liste.Count > 0) _adres.EditValue = liste[0].Id;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Adresler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AdresEkleAsync()
        {
            var baslik = XtraInputBox.Show("Adres başlığı (Ev, İş...):", "Yeni Adres", "Ev");
            if (string.IsNullOrWhiteSpace(baslik)) return;
            var acik = XtraInputBox.Show("Açık adres:", "Yeni Adres", "");
            if (acik == null) return;

            try
            {
                var yeni = await ServiceFactory.CreateAddressService().AddAsync(Musteri.Id, baslik, acik);
                await AdresleriYukleAsync();
                _adres.EditValue = yeni.Id;
            }
            catch (DogrulamaHatasiException ex)
            {
                XtraMessageBox.Show(ex.Message, "Adres eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SiparisVerAsync()
        {
            if (Session.Cart.IsEmpty)
            {
                XtraMessageBox.Show("Sepetiniz boş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_adres.EditValue is not int adresId)
            {
                XtraMessageBox.Show("Lütfen bir teslimat adresi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _btnSiparis.Enabled = false;
            try
            {
                IPaymentMethod odeme = _odeme.SelectedIndex == 1 ? new CardPayment(_kart.Text) : new CashPayment();
                var siparis = await ServiceFactory.CreateOrderService().SiparisVerAsync(Musteri.Id, adresId, Session.Cart, odeme, _indirim);

                XtraMessageBox.Show($"Siparişiniz alındı. Sipariş no: #{siparis.Id}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _indirim = null;
                _kupon.Text = "";
                _kart.Text = "";
                Yenile();
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or OdemeHatasiException or StokYetersizException or ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Sipariş verilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnSiparis.Enabled = true;
            }
        }
    }
}
