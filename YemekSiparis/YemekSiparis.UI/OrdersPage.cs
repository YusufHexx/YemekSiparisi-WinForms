using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Business;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class OrdersPage : XtraUserControl
    {
        private record OrderRow(int Id, string Restoran, DateTime Tarih, string Durum,decimal AraToplam, decimal Indirim, decimal Odenen);
        private record ItemRow(string Urun, int Adet, decimal BirimFiyat, decimal AraToplam);

        private readonly GridControl _orderGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _itemGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _orderView;
        private readonly GridView _itemView;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile", Width = 100 };
        private readonly SimpleButton _btnIptal = new() { Text = "Siparişi İptal Et", Width = 160 };
        private List<Order> _orders = new();

        public static string DurumMetni(OrderStatus d) => d switch
        {
            OrderStatus.Alindi => "Alındı",
            OrderStatus.Hazirlaniyor => "Hazırlanıyor",
            OrderStatus.Yolda => "Yolda",
            OrderStatus.TeslimEdildi => "Teslim Edildi",
            OrderStatus.Iptal => "İptal",
            _ => d.ToString()
        };

        public OrdersPage()
        {
            Dock = DockStyle.Fill;

            _orderView = new GridView(_orderGrid);
            _orderGrid.MainView = _orderView;
            _itemView = new GridView(_itemGrid);
            _itemGrid.MainView = _itemView;
            foreach(var v in new[] {_orderView, _itemView })
            {
                v.OptionsBehavior.Editable = false;
                v.OptionsView.ShowGroupPanel = false;
            }

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _btnYenile.Location = new Point(10, 10);
            _btnIptal.Location = new Point(120, 10);
            ust.Controls.AddRange(new Control[] { _btnYenile, _btnIptal });

            var bolme = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                Horizontal = false,
                SplitterPosition = 300
            };
            bolme.Panel1.Controls.Add(_orderGrid);
            bolme.Panel2.Controls.Add(_itemGrid);

            Controls.Add(bolme);
            Controls.Add(ust);

            _orderView.FocusedRowChanged += (_, _) => KalemleriGoster();
            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnIptal.Click += async (_, _) => await IptalAsync();
            Load += async (_, _) => await YukleAsync();
        }

        private async Task YukleAsync()
        {
            try
            {
                _orders = await ServiceFactory.CreateOrderService().GetByCustomerAsync(Session.CurrentUser!.Id);
                _orderGrid.DataSource = _orders.Select(o => new OrderRow(o.Id, o.Restaurant.Ad, o.Tarih, DurumMetni(o.Durum), o.ToplamTutar, o.IndirimTutari,o.OdenecekTutar)).ToList();

                _orderView.Columns["Id"].Caption = "Sipariş No";
                _orderView.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                _orderView.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                foreach (var kolon in new[] { "AraToplam", "Indirim", "Odenen" })
                {
                    _orderView.Columns[kolon].DisplayFormat.FormatType = FormatType.Numeric;
                    _orderView.Columns[kolon].DisplayFormat.FormatString = "C2";
                }
                _orderView.Columns["AraToplam"].Caption = "Ara Toplam";
                _orderView.Columns["Indirim"].Caption = "İndirim";
                _orderView.Columns["Odenen"].Caption = "Ödenen Tutar";
                _orderView.BestFitColumns();
                KalemleriGoster();
            }
            catch(Exception ex)
            {
                XtraMessageBox.Show("Siparişler yüklenemedi: "+ex.Message,"Hata",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void KalemleriGoster()
        {
            if(_orderView.GetFocusedRow() is not OrderRow satir)
            {
                _itemGrid.DataSource = null;
                return;
            }
            var siparis = _orders.First(o => o.Id == satir.Id);
            _itemGrid.DataSource = siparis.Items.Select(i => new ItemRow(i.MenuItem.Ad, i.Adet, i.BirimFiyat, i.AraToplam)).ToList();

            foreach(var kolon in new[] {"BirimFiyat", "AraToplam" })
            {
                _itemView.Columns[kolon].DisplayFormat.FormatType = FormatType.Numeric;
                _itemView.Columns[kolon].DisplayFormat.FormatString = "C2";
            }
            _itemView.Columns["BirimFiyat"].Caption = "Birim Fiyat";
            _itemView.Columns["AraToplam"].Caption = "Ara Toplam";
            _itemView.BestFitColumns();
        }

        private async Task IptalAsync()
        {
            if(_orderView.GetFocusedRow() is not OrderRow satir)
            {
                XtraMessageBox.Show("Önce bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (XtraMessageBox.Show($"#{satir.Id} numaralı sipariş iptal edilsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                await ServiceFactory.CreateOrderService().ChangeStatusAsync(satir.Id, OrderStatus.Iptal);
                await YukleAsync();
            }
            catch(Exception ex) when (ex is GecersizDurumGecisiException or DogrulamaHatasiException)
            {
                XtraMessageBox.Show(ex.Message, "İptal edilemedi", MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            catch(Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
