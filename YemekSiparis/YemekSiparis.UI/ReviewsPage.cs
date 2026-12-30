using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YemekSiparis.Business;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class ReviewsPage : XtraUserControl
    {
        private record RestaurantItem(int Id, string Ad);
        private record ReviewRow(string Musteri, int Puan, string? Yorum, DateTime Tarih);

        private readonly LookUpEdit _restoran = new();
        private readonly LabelControl _ortalama = new() { AutoSizeMode = LabelAutoSizeMode.None };
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SpinEdit _puan = new();
        private readonly MemoEdit _yorum = new();
        private readonly SimpleButton _btnGonder = new() { Text = "Yorumu Gönder / Güncelle" };

        public ReviewsPage()
        {
            Dock = DockStyle.Fill;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;

            _restoran.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Restoran"));
            _restoran.Properties.DisplayMember = "Ad";
            _restoran.Properties.ValueMember = "Id";
            _restoran.Properties.ShowHeader = false;
            _restoran.Properties.NullText = "Restoran seçin";

            _puan.Properties.MinValue = 1;
            _puan.Properties.MaxValue = 5;
            _puan.Properties.IsFloatValue = false;
            _puan.Properties.Mask.EditMask = "N0";
            _puan.Value = 5;
            _yorum.Properties.MaxLength = 500;
            _ortalama.Appearance.Font = new Font("Segoe UI", 11f, FontStyle.Bold);

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            _restoran.SetBounds(10, 11, 300, 28);
            _ortalama.SetBounds(330, 14, 500, 24);
            ust.Controls.AddRange(new Control[] { _restoran, _ortalama });

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 160 };
            var etiket = new LabelControl { Text = "Puan (1-5):", Location = new Point(10, 14) };
            _puan.SetBounds(85, 10, 70, 28);
            _yorum.SetBounds(10, 48, 560, 60);
            _btnGonder.SetBounds(10, 116, 200, 32);
            alt.Controls.AddRange(new Control[] { etiket, _puan, _yorum, _btnGonder });

            Controls.Add(_grid);
            Controls.Add(ust);
            Controls.Add(alt);

            _restoran.EditValueChanged += async (_, _) => await YorumlariYukleAsync();
            _btnGonder.Click += async (_, _) => await GonderAsync();
            Load += async (_, _) => await RestoranlariYukleAsync();
        }

        private async Task RestoranlariYukleAsync()
        {
            try
            {
                var liste = await ServiceFactory.CreateCatalogService().GetRestaurantsAsync();
                _restoran.Properties.DataSource = liste.Select(r => new RestaurantItem(r.Id, r.Ad)).ToList();
                if (liste.Count > 0) _restoran.EditValue = liste[0].Id;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Restoranlar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task YorumlariYukleAsync()
        {
            if (_restoran.EditValue is not int restoranId) return;
            try
            {
                var yorumlar = await ServiceFactory.CreateReviewService().GetByRestaurantAsync(restoranId);
                _grid.DataSource = yorumlar.Select(r => new ReviewRow(r.Customer.Ad, r.Puan, r.Yorum, r.Tarih)).ToList();

                _view.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                _view.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                _view.Columns["Musteri"].Caption = "Müşteri";
                _view.BestFitColumns();

                _ortalama.Text = yorumlar.Count == 0 ? "Henüz yorum yok" : $"Ortalama puan: {yorumlar.Average(r => r.Puan):0.0} / 5  ({yorumlar.Count} yorum)";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Yorumlar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task GonderAsync()
        {
            if (_restoran.EditValue is not int restoranId)
            {
                XtraMessageBox.Show("Önce bir restoran seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _btnGonder.Enabled = false;
            try
            {
                await ServiceFactory.CreateReviewService().SubmitAsync(Session.CurrentUser!.Id, restoranId, (int)_puan.Value, _yorum.Text);
                _yorum.Text = "";
                await YorumlariYukleAsync();
                XtraMessageBox.Show("Yorumunuz kaydedildi.", "Teşekkürler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Yorum gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnGonder.Enabled = true;
            }
        }
    }
}
