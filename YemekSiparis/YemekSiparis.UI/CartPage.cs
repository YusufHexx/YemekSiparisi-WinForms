using DevExpress.Mvvm.POCO;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        private readonly SimpleButton _btnAdresEkle = new() { Text = "Yeni Adres" };
        private readonly ComboBoxEdit _odeme = new();
        private readonly TextEdit _kart = new();
        private readonly TextEdit _kupon = new();
        private readonly SimpleButton _btnKupon = new() { Text = "Kuponu Uygula" };
        private readonly LabelControl _toplam = new();
        private readonly SimpleButton _btnSiparis = new() { Text = "Siparişi Ver" };
        private IDiscountStrategy? _indirim;

        private Customer Musteri => (Customer)Session.CurrentUser!;

        public CartPage()
        {
            Dock = DockStyle.Fill;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;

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

            _kupon.Properties.NullValuePrompt = "Kupon kodu (HOSGELDIN, YEMEK10)";
            _kupon.Properties.NullValuePromptShowForEmptyValue = true;

            _toplam.Appearance.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            _toplam.AutoSizeMode = LabelAutoSizeMode.None;

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 250 };
            _adet.SetBounds(10, 12, 70, 28);
            _btnGuncelle.SetBounds(90, 10, 130, 30);
            _btnSil.SetBounds(230, 10, 120, 30);
            _btnBosalt.SetBounds(360, 10, 120, 30);
            _adres.SetBounds(10, 55, 340, 28);
            _btnAdresEkle.SetBounds(360, 53, 120, 30);
            _odeme.SetBounds(10, 100, 200, 28);
            _kart.SetBounds(220, 100, 260, 28);
            _kupon.SetBounds(10, 145, 200, 28);
            _btnKupon.SetBounds(220, 143, 140, 30);
            _toplam.SetBounds(10, 185, 700, 24);
            _btnSiparis.SetBounds(10, 212, 200, 32);
            alt.Controls.AddRange(new Control[]
            {
                _adet,_btnGuncelle,_btnSil,_btnBosalt,_adres,_btnAdresEkle,_odeme,_kart,_kupon,_btnKupon,_toplam,_btnSiparis
            });

            Controls.Add(_grid);
            Controls.Add(alt);

            _odeme.SelectedIndexChanged += (_, _) => _kart.Enabled = _odeme.SelectedIndex == 1;
            _btnGuncelle.Click += (_, _) => Guvenli(() =>
            {
                if (_view.GetFocusedRow() is CartRow s) { Session.Cart.SetQuantity(s.Id, (int)_adet.Value); Yenile(); }
            });
            _btnSil.Click += (_, _) => Guvenli(() => { if (_view.GetFocusedRow() is CartRow s) { Session.Cart.Remove(s.Id); Yenile(); } });
            _btnBosalt.Click += (_, _) => { Session.Cart.Clear(); Yenile(); };
            _btnKupon.Click += (_, _) => KuponUygula();
            _btnAdresEkle.Click += async (_, _) => await AdresEkleAsync();
            _btnSiparis.Click += async (_, _) => await SiparisVerAsync();

            Load += async (_, _) => { Yenile(); await AdresleriYukleAsync(); };
        }

        private static void Guvenli(Action islem)
        {
            try { islem();  }
            catch (Exception ex) when (ex is DogrulamaHatasiException or ArgumentException){
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Yenile()
        {
            _grid.DataSource = Session.Cart.Items.Select(kv => new CartRow(kv.Key.Id, kv.Key.Ad, kv.Value, kv.Key.Fiyat, kv.Key.Fiyat * kv.Value)).ToList();

            if (_view.Columns["Id"] != null)
            {
                _view.Columns["Id"].Visible = false;
                foreach(var kolon in new[] {"Fiyat", "AraToplam"})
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
            _toplam.Text = _indirim == null ? $"Toplam: {t:C2}" : $"Ara toplam: {t:C2}   ➜   {_indirim.Ad}: {_indirim.IndirimUygula(t):C2}";
        }

        private void KuponUygula()
        {
            try
            {
                _indirim = new CouponDiscount(_kupon.Text);
                ToplamGuncelle();
            }
            catch (DogrulamaHatasiException ex)
            {
                _indirim = null;
                ToplamGuncelle();
                XtraMessageBox.Show(ex.Message, "Kupon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            catch(Exception ex)
            {
                XtraMessageBox.Show("Adresler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AdresEkleAsync()
        {
            var baslik = XtraInputBox.Show("Adres başlığı(Ev, İş...):", "Yeni Adres", "Ev");
            if (string.IsNullOrWhiteSpace(baslik)) return;
            var acik = XtraInputBox.Show("Açık adres:", "Yeni Adres", "");
            if (acik == null) return;

            try
            {
                var yeni = await ServiceFactory.CreateAddressService().AddAsync(Musteri.Id, baslik, acik);
                await AdresleriYukleAsync();
                _adres.EditValue = yeni.Id;
            }
            catch(DogrulamaHatasiException ex)
            {
                XtraMessageBox.Show(ex.Message, "Adres eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message , "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SiparisVerAsync()
        {
            if (Session.Cart.IsEmpty) { XtraMessageBox.Show("Sepetiniz boş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return; }
            if(_adres.EditValue is not int adresId)
            {
                XtraMessageBox.Show("Lütfen bir teslimat adresi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _btnSiparis.Enabled = false;
            try
            {
                IPaymentMethod odeme = _odeme.SelectedIndex == 1 ? new CardPayment(_kart.Text) : new CashPayment();
                var siparis = await ServiceFactory.CreateOrderService().SiparisVerAsync(Musteri.Id, adresId, Session.Cart, odeme, _indirim);

                XtraMessageBox.Show($"Siparişiniz alındı. Sipariş no: #{siparis.Id}", "Başarılı", MessageBoxButtons.OK,MessageBoxIcon.Information);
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
