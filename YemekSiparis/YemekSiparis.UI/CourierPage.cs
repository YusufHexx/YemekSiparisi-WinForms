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
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;


namespace YemekSiparis.UI
{
    public class CourierPage : XtraUserControl
    {
        private record DeliveryRow(int Id, string Restoran, string Musteri, string TeslimatAdresi, DateTime Tarih, string Durum, decimal Tutar);

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };
        private readonly SimpleButton _btnYolda = new() { Text = "Yola Çık" };
        private readonly SimpleButton _btnTeslim = new() { Text = "Teslim Edildi" };

        private Courier Kurye => (Courier)Session.CurrentUser!;

        public CourierPage()
        {
            Dock = DockStyle.Fill;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _btnYenile.SetBounds(10, 10, 90, 30);
            _btnYolda.SetBounds(110, 10, 120, 30);
            _btnTeslim.SetBounds(240, 10, 140, 30);
            ust.Controls.AddRange(new Control[] { _btnYenile, _btnYolda, _btnTeslim });

            Controls.Add(_grid);
            Controls.Add(ust);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnYolda.Click += async (_, _) => await IslemAsync(OrderStatus.Yolda);
            _btnTeslim.Click += async (_, _) => await IslemAsync(OrderStatus.TeslimEdildi);
            Load += async (_, _) => await YukleAsync();
        }

        private async Task YukleAsync()
        {
            try
            {
                var seciliId = (_view.GetFocusedRow() as DeliveryRow)?.Id;
                var siparisler = await ServiceFactory.CreateOrderService().GetByCourierAsync(Kurye.Id);
                _grid.DataSource = siparisler.Select(o => new DeliveryRow(o.Id, o.Restaurant.Ad, o.Customer.Ad, o.Address.AcikAdres,o.Tarih, OrdersPage.DurumMetni(o.Durum), o.OdenecekTutar)).ToList();

                _view.Columns["Id"].Caption = "Sipariş No";
                _view.Columns["TeslimatAdresi"].Caption = "Teslimat Adresi";
                _view.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                _view.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                _view.Columns["Tutar"].DisplayFormat.FormatType = FormatType.Numeric;
                _view.Columns["Tutar"].DisplayFormat.FormatString = "C2";
                _view.BestFitColumns();

                if (seciliId != null)
                {
                    var handle = _view.LocateByValue("Id", seciliId.Value);
                    if (handle != GridControl.InvalidRowHandle) _view.FocusedRowHandle = handle;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Teslimatlar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task IslemAsync(OrderStatus yeni)
        {
            if (_view.GetFocusedRow() is not DeliveryRow satir)
            {
                XtraMessageBox.Show("Önce bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                await ServiceFactory.CreateOrderService().CourierChangeStatusAsync(Kurye.Id, satir.Id, yeni);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is GecersizDurumGecisiException or DogrulamaHatasiException or UnauthorizedAccessException)
            {
                XtraMessageBox.Show(ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
