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
using YemekSiparis.Business.Services;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class RestaurantsPage : XtraUserControl
    {
        private record RestaurantRow(int Id, string Ad, string Adres, double Puan);
        private record MenuRow(int Id, string Ad, string Kategori, decimal Fiyat, string? Aciklama, bool Stokta);

        private readonly CatalogService _catalog = ServiceFactory.CreateCatalogService();
        private readonly GridControl _restGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _menuGrid = new() { Dock= DockStyle.Fill };
        private readonly GridView _restView;
        private readonly GridView _menuView;
        private readonly SpinEdit _adet = new() { Width = 70 };
        private readonly SimpleButton _btnEkle = new() { Text = "Sepete Ekle", Width = 140 };
        private List<MenuItem> _menuItems = new();

        public RestaurantsPage()
        {
            Dock = DockStyle.Fill;

            _restView = new GridView(_restGrid);
            _restGrid.MainView = _restView;
            _menuView = new GridView(_menuGrid);
            _menuGrid.MainView = _menuView;

            foreach (var v in new[] { _restView, _menuView })
            {
                v.OptionsBehavior.Editable = false;
                v.OptionsView.ShowGroupPanel = false;
                v.OptionsView.ShowAutoFilterRow = true;
            }

            _adet.Properties.MinValue = 1;
            _adet.Properties.MaxValue = 50;
            _adet.Value = 1;

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 50 };
            _adet.Location = new Point(10, 12);
            _btnEkle.Location = new Point(90, 10);
            alt.Controls.AddRange(new Control[] { _adet, _btnEkle });

            var bolme = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = 420 };
            bolme.Panel1.Text = "Restoranlar";
            bolme.Panel1.Controls.Add(_restGrid);
            bolme.Panel2.Text = "Menü";
            bolme.Panel2.Controls.Add(_menuGrid);

            Controls.Add(bolme);
            Controls.Add(alt);

            _restView.FocusedRowChanged += async (_, _) => await MenuYukleAsync();
            _btnEkle.Click += (_, _) => SepeteEkle();
            Load += async (_, _) => await RestoranlariYukleAsync();
        }

        private async Task RestoranlariYukleAsync()
        {
            try
            {
                var liste = await _catalog.GetRestaurantsAsync();
                _restGrid.DataSource = liste.Select(r => new RestaurantRow(r.Id, r.Ad, r.Adres, r.Puan)).ToList();
                _restView.Columns["Id"].Visible = false;
                _restView.Columns["Puan"].Caption = "Puan";
                _restView.BestFitColumns();
            }
            catch(Exception ex)
            {
                XtraMessageBox.Show("Restoranlar yüklenemedi: "+ ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task MenuYukleAsync()
        {
            if (_restView.GetFocusedRow() is not RestaurantRow secili) return;
            try
            {
                _menuItems = await _catalog.GetMenuAsync(secili.Id);
                _menuGrid.DataSource = _menuItems.Select(m => new MenuRow(m.Id, m.Ad, m.Category.Ad, m.Fiyat, m.Aciklama, m.Stokta)).ToList();
                _menuView.Columns["Id"].Visible = false;
                _menuView.Columns["Aciklama"].Caption = "Açıklama";
                var fiyat = _menuView.Columns["Fiyat"];
                fiyat.DisplayFormat.FormatType = FormatType.Numeric;
                fiyat.DisplayFormat.FormatString = "C2";
                _menuView.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Menü yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SepeteEkle()
        {
            if(_menuView.GetFocusedRow() is not MenuRow satir)
            {
                XtraMessageBox.Show("Önce menüden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var urun = _menuItems.First(m => m.Id == satir.Id);
                Session.Cart.Add(urun, (int)_adet.Value);
                XtraMessageBox.Show($"{urun.Ad} sepete eklendi.", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex) when (ex is StokYetersizException or DogrulamaHatasiException or ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Sepete eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
