using DevExpress.Utils;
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
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);

            _view.RowCellStyle += (_, e) =>
            {
                if (e.Column.FieldName != "Durum") return;
                e.Appearance.Font = UiTheme.FontBodyBold;
                e.Appearance.ForeColor = e.CellValue?.ToString() switch
                {
                    "Teslim Edildi" => Color.FromArgb(40, 155, 75),
                    "İptal" => UiTheme.DangerRed,
                    "Hazırlanıyor" or "Yolda" => UiTheme.PrimaryOrange,
                    _ => UiTheme.TextDark
                };
            };

            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.PageBg };
            var lblTitle = new LabelControl
            {
                Text = "Teslimatlarım",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 8)
            };

            _btnYolda.SetBounds(header.Width - 364, 8, 118, 34);
            _btnTeslim.SetBounds(header.Width - 238, 8, 136, 34);
            _btnYenile.SetBounds(header.Width - 94, 8, 92, 34);

            foreach (var b in new[] { _btnYolda, _btnTeslim, _btnYenile })
                b.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiTheme.StyleSoftIconButton(_btnYenile);
            UiTheme.StyleSoftIconButton(_btnYolda);
            UiTheme.StylePrimaryButton(_btnTeslim);

            header.Controls.AddRange(new Control[] { lblTitle, _btnYolda, _btnTeslim, _btnYenile });

            var gridCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            UiTheme.StyleCard(gridCard);
            gridCard.Controls.Add(_grid);

            Controls.Add(gridCard);
            Controls.Add(header);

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
                _grid.DataSource = siparisler.Select(o => new DeliveryRow(o.Id, o.Restaurant.Ad, o.Customer.Ad, o.Address.AcikAdres, o.Tarih, OrdersPage.DurumMetni(o.Durum), o.OdenecekTutar)).ToList();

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
