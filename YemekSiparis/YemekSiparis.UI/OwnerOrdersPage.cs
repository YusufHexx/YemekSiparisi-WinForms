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
using YemekSiparis.Business.Services;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class OwnerOrdersPage : XtraUserControl
    {
        private record OrderRow(int Id, string Musteri, DateTime Tarih, string Durum, string Kurye, decimal Tutar);
        private record ItemRow(string Urun, int Adet, decimal BirimFiyat, decimal AraToplam);
        private record CourierItem(int Id, string Ad);

        private readonly GridControl _orderGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _itemGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _orderView;
        private readonly GridView _itemView;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };
        private readonly SimpleButton _btnHazirla = new() { Text = "Hazırlanıyor'a Al" };
        private readonly LookUpEdit _kurye = new();
        private readonly SimpleButton _btnKurye = new() { Text = "Kurye Ata" };
        private readonly SimpleButton _btnIptal = new() { Text = "Siparişi İptal Et" };
        private List<Order> _orders = new();
        private bool _kuryelerYuklendi;

        private RestaurantOwner Sahip => (RestaurantOwner)Session.CurrentUser!;

        public OwnerOrdersPage()
        {
            Dock = DockStyle.Fill;

            _orderView = new GridView(_orderGrid);
            _orderGrid.MainView = _orderView;
            _itemView = new GridView(_itemGrid);
            _itemGrid.MainView = _itemView;
            foreach (var v in new[] { _orderView, _itemView })
            {
                v.OptionsBehavior.Editable = false;
                v.OptionsView.ShowGroupPanel = false;
            }

            _kurye.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kurye"));
            _kurye.Properties.DisplayMember = "Ad";
            _kurye.Properties.ValueMember = "Id";
            _kurye.Properties.ShowHeader = false;
            _kurye.Properties.NullText = "Kurye seçin";
            
            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _btnYenile.SetBounds(10, 10, 90, 30);
            _btnHazirla.SetBounds(110, 10, 150, 30);
            _kurye.SetBounds(280, 11, 200, 28);
            _btnKurye.SetBounds(490, 10, 110, 30);
            _btnIptal.SetBounds(620, 10, 150, 30);
            ust.Controls.AddRange(new Control[] { _btnYenile, _btnHazirla, _kurye, _btnKurye, _btnIptal });

            var bolme = new SplitContainerControl { Dock = DockStyle.Fill, Horizontal = false, SplitterPosition = 300 };
            bolme.Panel1.Controls.Add(_orderGrid);
            bolme.Panel2.Controls.Add(_itemGrid);

            Controls.Add(bolme);
            Controls.Add(ust);

            _orderView.FocusedRowChanged += (_, _) => KalemleriGoster();
            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnHazirla.Click += async (_, _) => await IslemAsync((servis, satir) => servis.OwnerChangeStatusAsync(Sahip.Id, satir.Id, OrderStatus.Hazirlaniyor));
            _btnKurye.Click += async (_, _) =>
            {
                if (_kurye.EditValue is not int kuryeId)
                {
                    XtraMessageBox.Show("Önce bir kurye seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                await IslemAsync((servis, satir) => servis.OwnerAssignCourierAsync(Sahip.Id, satir.Id, kuryeId));
            };
            _btnIptal.Click += async (_, _) =>
            {
                if (_orderView.GetFocusedRow() is not OrderRow s) return;
                if (XtraMessageBox.Show($"#{s.Id} numaralı sipariş iptal edilsin mi?", "Onay",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                await IslemAsync((servis, satir) => servis.OwnerChangeStatusAsync(Sahip.Id, satir.Id, OrderStatus.Iptal));
            };
            Load += async (_, _) => await YukleAsync();
        }

        private async Task YukleAsync()
        {
            try
            {
                var servis = ServiceFactory.CreateOrderService();
                var seciliId = (_orderView.GetFocusedRow() as OrderRow)?.Id;

                if (!_kuryelerYuklendi)
                {
                    var kuryeler = await servis.GetCouriersAsync();
                    _kurye.Properties.DataSource = kuryeler.Select(k => new CourierItem(k.Id, k.Ad)).ToList();
                    _kuryelerYuklendi = true;
                }

                _orders = await servis.GetByOwnerAsync(Sahip.Id);
                _orderGrid.DataSource = _orders.Select(o => new OrderRow(o.Id, o.Customer.Ad, o.Tarih, OrdersPage.DurumMetni(o.Durum), o.Courier?.Ad ?? "-", o.OdenecekTutar)).ToList();

                _orderView.Columns["Id"].Caption = "Sipariş No";
                _orderView.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                _orderView.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                _orderView.Columns["Tutar"].DisplayFormat.FormatType = FormatType.Numeric;
                _orderView.Columns["Tutar"].DisplayFormat.FormatString = "C2";
                _orderView.BestFitColumns();

                if (seciliId != null)
                {
                    var handle = _orderView.LocateByValue("Id", seciliId.Value);
                    if (handle != GridControl.InvalidRowHandle) _orderView.FocusedRowHandle = handle;
                }
                KalemleriGoster();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Siparişler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KalemleriGoster()
        {
            if (_orderView.GetFocusedRow() is not OrderRow satir)
            {
                _itemGrid.DataSource = null;
                return;
            }
            var siparis = _orders.First(o => o.Id == satir.Id);
            _itemGrid.DataSource = siparis.Items.Select(i => new ItemRow(i.MenuItem.Ad, i.Adet, i.BirimFiyat, i.AraToplam)).ToList();

            foreach (var kolon in new[] { "BirimFiyat", "AraToplam" })
            {
                _itemView.Columns[kolon].DisplayFormat.FormatType = FormatType.Numeric;
                _itemView.Columns[kolon].DisplayFormat.FormatString = "C2";
            }
            _itemView.Columns["BirimFiyat"].Caption = "Birim Fiyat";
            _itemView.Columns["AraToplam"].Caption = "Ara Toplam";
            _itemView.BestFitColumns();
        }

        private async Task IslemAsync(Func<OrderService, OrderRow, Task> islem)
        {
            if (_orderView.GetFocusedRow() is not OrderRow satir)
            {
                XtraMessageBox.Show("Önce bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                await islem(ServiceFactory.CreateOrderService(), satir);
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
