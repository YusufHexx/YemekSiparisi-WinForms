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
using YemekSiparis.Business.Services;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class AdminOrdersPage : XtraUserControl
    {
        private record OrderRow(int Id, string Restoran, string Musteri, DateTime Tarih, string Durum, string Kurye, decimal AraToplam, decimal Indirim, decimal Odenen);
        private record CourierItem(int Id, string Ad);

        private static readonly OrderStatus[] Durumlar = Enum.GetValues<OrderStatus>();

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile" };
        private readonly ComboBoxEdit _durum = new();
        private readonly SimpleButton _btnDurum = new() { Text = "Durumu Değiştir" };
        private readonly LookUpEdit _kurye = new();
        private readonly SimpleButton _btnKurye = new() { Text = "Kurye Ata" };
        private readonly SimpleButton _btnExcel = new() { Text = "Excel'e Aktar" };
        private bool _kuryelerYuklendi;

        public AdminOrdersPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);
            _view.OptionsView.ShowAutoFilterRow = true;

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

            _durum.Properties.Items.AddRange(Durumlar.Select(OrdersPage.DurumMetni).ToArray());
            _durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _durum.SelectedIndex = 1;

            _kurye.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kurye"));
            _kurye.Properties.DisplayMember = "Ad";
            _kurye.Properties.ValueMember = "Id";
            _kurye.Properties.ShowHeader = false;
            _kurye.Properties.NullText = "Kurye seçin";

            var lblTitle = new LabelControl
            {
                Text = "Tüm Siparişler",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Padding = new Padding(2, 0, 0, 8)
            };

            var toolbarCard = new PanelControl { Dock = DockStyle.Top, Height = 58, Padding = new Padding(10) };
            UiTheme.StyleCard(toolbarCard);
            _btnYenile.SetBounds(12, 12, 86, 34);
            _durum.SetBounds(108, 14, 148, 30);
            _btnDurum.SetBounds(264, 12, 134, 34);
            _kurye.SetBounds(414, 14, 195, 30);
            _btnKurye.SetBounds(618, 12, 108, 34);
            _btnExcel.SetBounds(736, 12, 126, 34);

            UiTheme.StyleSoftIconButton(_btnYenile);
            UiTheme.StylePrimaryButton(_btnDurum);
            UiTheme.StyleSoftIconButton(_btnKurye);
            UiTheme.StyleSoftIconButton(_btnExcel);

            toolbarCard.Controls.AddRange(new Control[] { _btnYenile, _durum, _btnDurum, _kurye, _btnKurye, _btnExcel });

            var gridCard = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            UiTheme.StyleCard(gridCard);
            gridCard.Controls.Add(_grid);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = UiTheme.PageBg };

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(toolbarCard);
            Controls.Add(lblTitle);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnDurum.Click += async (_, _) =>
            {
                if (_durum.SelectedIndex < 0) return;
                var yeni = Durumlar[_durum.SelectedIndex];
                await IslemAsync((servis, satir) => servis.ChangeStatusAsync(satir.Id, yeni));
            };
            _btnKurye.Click += async (_, _) =>
            {
                if (_kurye.EditValue is not int kuryeId)
                {
                    XtraMessageBox.Show("Önce bir kurye seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                await IslemAsync((servis, satir) => servis.AssignCourierAsync(satir.Id, kuryeId));
            };
            _btnExcel.Click += (_, _) =>
            {
                using var dialog = new SaveFileDialog { Filter = "Excel dosyası|*.xlsx", FileName = "siparisler.xlsx" };
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    _view.ExportToXlsx(dialog.FileName);
                    XtraMessageBox.Show("Siparişler dışa aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Dışa aktarılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Load += async (_, _) => await YukleAsync();
        }

        private async Task YukleAsync()
        {
            try
            {
                var servis = ServiceFactory.CreateOrderService();
                var seciliId = (_view.GetFocusedRow() as OrderRow)?.Id;

                if (!_kuryelerYuklendi)
                {
                    var kuryeler = await servis.GetCouriersAsync();
                    _kurye.Properties.DataSource = kuryeler.Select(k => new CourierItem(k.Id, k.Ad)).ToList();
                    _kuryelerYuklendi = true;
                }

                var siparisler = await servis.GetAllAsync();
                _grid.DataSource = siparisler.Select(o => new OrderRow(o.Id, o.Restaurant.Ad, o.Customer.Ad, o.Tarih, OrdersPage.DurumMetni(o.Durum), o.Courier?.Ad ?? "-", o.ToplamTutar, o.IndirimTutari, o.OdenecekTutar)).ToList();

                _view.Columns["Id"].Caption = "Sipariş No";
                _view.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                _view.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                foreach (var kolon in new[] { "AraToplam", "Indirim", "Odenen" })
                {
                    _view.Columns[kolon].DisplayFormat.FormatType = FormatType.Numeric;
                    _view.Columns[kolon].DisplayFormat.FormatString = "C2";
                }
                _view.Columns["AraToplam"].Caption = "Ara Toplam";
                _view.Columns["Indirim"].Caption = "İndirim";
                _view.Columns["Odenen"].Caption = "Ödenen";
                _view.BestFitColumns();

                if (seciliId != null)
                {
                    var handle = _view.LocateByValue("Id", seciliId.Value);
                    if (handle != GridControl.InvalidRowHandle) _view.FocusedRowHandle = handle;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Siparişler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task IslemAsync(Func<OrderService, OrderRow, Task> islem)
        {
            if (_view.GetFocusedRow() is not OrderRow satir)
            {
                XtraMessageBox.Show("Önce bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                await islem(ServiceFactory.CreateOrderService(), satir);
                await YukleAsync();
            }
            catch (Exception ex) when (ex is GecersizDurumGecisiException or DogrulamaHatasiException)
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
