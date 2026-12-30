using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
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
    public class OrdersPage : XtraUserControl
    {
        private record OrderRow(int Id, string Restoran, DateTime Tarih, string Durum, decimal AraToplam, decimal Indirim, decimal Odenen);
        private record ItemRow(string Urun, int Adet, decimal BirimFiyat, decimal AraToplam);

        private readonly GridControl _orderGrid = new() { Dock = DockStyle.Fill };
        private readonly GridControl _itemGrid = new() { Dock = DockStyle.Fill };
        private readonly GridView _orderView;
        private readonly GridView _itemView;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile", Size = new Size(100, 34) };
        private readonly SimpleButton _btnIptal = new() { Text = "Siparişi İptal Et", Size = new Size(150, 34) };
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
            BackColor = UiTheme.PageBg;

            _orderView = new GridView(_orderGrid);
            _orderGrid.MainView = _orderView;
            _itemView = new GridView(_itemGrid);
            _itemGrid.MainView = _itemView;

            UiTheme.StyleGrid(_orderView);
            UiTheme.StyleGrid(_itemView);

            // Durum sütunu renklendirme
            _orderView.RowCellStyle += (_, e) =>
            {
                if (e.Column.FieldName != "Durum") return;
                var val = e.CellValue?.ToString();
                e.Appearance.Font = UiTheme.FontBodyBold;
                e.Appearance.ForeColor = val switch
                {
                    "Teslim Edildi" => Color.FromArgb(40, 155, 75),
                    "İptal" => UiTheme.DangerRed,
                    "Hazırlanıyor" or "Yolda" => UiTheme.PrimaryOrange,
                    _ => UiTheme.TextDark
                };
            };

            var header = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = UiTheme.PageBg };
            var lblTitle = new LabelControl
            {
                Text = "Siparişlerim",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 10)
            };
            _btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnYenile.Location = new Point(header.Width - 262, 10);
            _btnIptal.Location = new Point(header.Width - 152, 10);
            UiTheme.StyleSoftIconButton(_btnYenile);
            _btnIptal.Appearance.BackColor = Color.FromArgb(253, 237, 237);
            _btnIptal.Appearance.ForeColor = UiTheme.DangerRed;
            _btnIptal.Appearance.Font = UiTheme.FontBodyBold;
            _btnIptal.Appearance.Options.UseBackColor = true;
            _btnIptal.Appearance.Options.UseForeColor = true;
            _btnIptal.Appearance.Options.UseFont = true;
            _btnIptal.ButtonStyle = BorderStyles.NoBorder;
            _btnIptal.Cursor = Cursors.Hand;

            header.Controls.AddRange(new Control[] { lblTitle, _btnYenile, _btnIptal });

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UiTheme.PageBg
            };
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

            var topCard = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12), Padding = new Padding(10) };
            UiTheme.StyleCard(topCard);
            topCard.Controls.Add(_orderGrid);

            var bottomCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            UiTheme.StyleCard(bottomCard);
            var lblItems = new LabelControl
            {
                Text = "Sipariş Detayı",
                Font = UiTheme.FontSubtitle,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Padding = new Padding(4, 0, 0, 8)
            };
            bottomCard.Controls.Add(_itemGrid);
            bottomCard.Controls.Add(lblItems);

            split.Controls.Add(topCard, 0, 0);
            split.Controls.Add(bottomCard, 0, 1);

            Controls.Add(split);
            Controls.Add(header);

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
                _orderGrid.DataSource = _orders.Select(o => new OrderRow(o.Id, o.Restaurant.Ad, o.Tarih, DurumMetni(o.Durum), o.ToplamTutar, o.IndirimTutari, o.OdenecekTutar)).ToList();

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

        private async Task IptalAsync()
        {
            if (_orderView.GetFocusedRow() is not OrderRow satir)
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
            catch (Exception ex) when (ex is GecersizDurumGecisiException or DogrulamaHatasiException)
            {
                XtraMessageBox.Show(ex.Message, "İptal edilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
