using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using YemekSiparis.Business;
using YemekSiparis.Domain.Entities;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class CampaignsPage : XtraUserControl
    {
        private record CampaignRow(int Id, string Kod, string Etiket, string Baslik, decimal Indirim, decimal MinTutar, string Bitis, string Durum);

        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SimpleButton _btnYenile = new() { Text = "Yenile", Size = new Size(90, 34) };
        private readonly SimpleButton _btnYeni = new() { Text = "Yeni Kampanya", Size = new Size(130, 34) };
        private readonly SimpleButton _btnDuzenle = new() { Text = "Düzenle", Size = new Size(100, 34) };
        private readonly SimpleButton _btnDurum = new() { Text = "Aktif / Pasif", Size = new Size(110, 34) };
        private readonly SimpleButton _btnSil = new() { Text = "Sil", Size = new Size(80, 34) };
        private List<Campaign> _items = new();

        public CampaignsPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);

            var header = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = UiTheme.PageBg };
            var baslik = new LabelControl
            {
                Text = "Kampanyalar",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(2, 8)
            };
            var butonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 6, 0, 0),
                BackColor = UiTheme.PageBg
            };

            foreach (var b in new[] { _btnYenile, _btnSil, _btnDurum, _btnDuzenle, _btnYeni })
            {
                b.Margin = new Padding(8, 0, 0, 0);
                UiTheme.StylePrimaryButton(b);
                butonlar.Controls.Add(b);
            }
            header.Controls.AddRange(new Control[] { baslik, butonlar });

            var kart = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(12) };
            UiTheme.StyleCard(kart);
            kart.Controls.Add(_grid);

            Controls.Add(kart);
            Controls.Add(header);

            _btnYenile.Click += async (_, _) => await YukleAsync();
            _btnYeni.Click += async (_, _) => await EkleAsync();
            _btnDuzenle.Click += async (_, _) => await DuzenleAsync();
            _view.DoubleClick += async (_, _) => await DuzenleAsync();
            _btnDurum.Click += async (_, _) => await DurumDegistirAsync();
            _btnSil.Click += async (_, _) => await SilAsync();
            Load += async (_, _) => await YukleAsync();
        }

        private static string DurumMetni(Campaign k)
        {
            if (!k.Aktif) return "Pasif";
            if (k.BitisTarihi != null && k.BitisTarihi.Value.Date < DateTime.Today) return "Süresi doldu";
            return "Aktif";
        }

        private async Task YukleAsync()
        {
            try
            {
                _items = await ServiceFactory.CreateCampaignService().GetAllAsync();
                _grid.DataSource = _items.Select(k => new CampaignRow(k.Id, k.Kod, k.Etiket, k.Baslik, k.IndirimOrani, k.MinSepetTutari, k.BitisTarihi?.ToString("dd.MM.yyyy") ?? "Süresiz", DurumMetni(k))).ToList();

                _view.Columns["Id"].Visible = false;
                _view.Columns["Indirim"].Caption = "İndirim %";
                _view.Columns["MinTutar"].Caption = "Min. Sepet";
                _view.Columns["MinTutar"].DisplayFormat.FormatType = FormatType.Numeric;
                _view.Columns["MinTutar"].DisplayFormat.FormatString = "C2";
                _view.Columns["Baslik"].Caption = "Başlık";
                _view.Columns["Bitis"].Caption = "Bitiş";
                _view.BestFitColumns();
            }
            catch (Exception ex)
            {
                Hata("Kampanyalar yüklenemedi: " + ex.Message);
            }
        }

        private Campaign? Secili() =>
            _view.GetFocusedRow() is CampaignRow satir ? _items.FirstOrDefault(k => k.Id == satir.Id) : null;

        private async Task EkleAsync()
        {
            using var form = new CampaignEditForm();
            while (form.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    await ServiceFactory.CreateCampaignService().AddAsync(form.Kod, form.Etiket, form.Baslik,
                        form.Aciklama, form.Oran, form.MinTutar, form.Bitis,
                        form.RenkBaslangic, form.RenkBitis, form.Aktif);
                    await YukleAsync();
                    return;
                }
                catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
                catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); return; }
            }
        }

        private async Task DuzenleAsync()
        {
            var kampanya = Secili();
            if (kampanya == null) { Uyari("Önce bir kampanya seçin."); return; }

            using var form = new CampaignEditForm(kampanya);
            while (form.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    await ServiceFactory.CreateCampaignService().UpdateAsync(kampanya.Id, form.Etiket, form.Baslik, form.Aciklama, form.Oran, form.MinTutar, form.Bitis, form.RenkBaslangic, form.RenkBitis, form.Aktif);
                    await YukleAsync();
                    return;
                }
                catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
                catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); return; }
            }
        }

        private async Task DurumDegistirAsync()
        {
            var kampanya = Secili();
            if (kampanya == null) { Uyari("Önce bir kampanya seçin."); return; }
            try
            {
                await ServiceFactory.CreateCampaignService().SetActiveAsync(kampanya.Id, !kampanya.Aktif);
                await YukleAsync();
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private async Task SilAsync()
        {
            var kampanya = Secili();
            if (kampanya == null) { Uyari("Önce bir kampanya seçin."); return; }
            if (XtraMessageBox.Show($"'{kampanya.Kod}' kampanyası silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await ServiceFactory.CreateCampaignService().DeleteAsync(kampanya.Id);
                await YukleAsync();
            }
            catch (DogrulamaHatasiException ex) { Uyari(ex.Message); }
            catch (Exception ex) { Hata("Beklenmeyen hata: " + ex.Message); }
        }

        private static void Uyari(string m) => XtraMessageBox.Show(m, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static void Hata(string m) => XtraMessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
