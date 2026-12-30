using DevExpress.Utils;
using DevExpress.XtraEditors;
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
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class AiSearchPage : XtraUserControl
    {
        private record SearchRow(int Id, string Restoran, string Urun, string Kategori, decimal Fiyat, string? Aciklama, bool Stokta);

        private readonly TextEdit _sorgu = new();
        private readonly SimpleButton _btnAra = new() { Text = "Ara" };
        private readonly LabelControl _ozet = new() { AutoSizeMode = LabelAutoSizeMode.None };
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly SpinEdit _adet = new();
        private readonly SimpleButton _btnEkle = new() { Text = "Sepete Ekle" };
        private List<MenuItem> _sonuc = new();

        public AiSearchPage()
        {
            Dock = DockStyle.Fill;
            BackColor = UiTheme.PageBg;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            UiTheme.StyleGrid(_view);

            _sorgu.Properties.NullValuePrompt = "Ne yemek istersin? Örn: 100 TL altı acılı tavuk";
            _sorgu.Properties.NullValuePromptShowForEmptyValue = true;
            _sorgu.Properties.MaxLength = 200;
            _sorgu.Properties.AutoHeight = false;
            _sorgu.Font = UiTheme.FontBody;

            _adet.Properties.MinValue = 1;
            _adet.Properties.MaxValue = 50;
            _adet.Value = 1;

            _ozet.Appearance.ForeColor = UiTheme.TextMuted;
            _ozet.Appearance.Font = UiTheme.FontSmall;

            var lblTitle = new LabelControl
            {
                Text = "Akıllı Arama",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Padding = new Padding(2, 0, 0, 8)
            };

            var searchCard = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 96,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(14)
            };
            UiTheme.StyleCard(searchCard);

            _sorgu.SetBounds(14, 16, 560, 36);
            _sorgu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _btnAra.SetBounds(586, 16, 110, 36);
            _btnAra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UiTheme.StylePrimaryButton(_btnAra);
            _ozet.SetBounds(14, 60, 680, 22);
            _ozet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchCard.Controls.AddRange(new Control[] { _sorgu, _btnAra, _ozet });

            var gridCard = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Margin = new Padding(0, 12, 0, 0)
            };
            UiTheme.StyleCard(gridCard);

            var alt = new Panel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(0, 8, 0, 0) };
            _adet.SetBounds(0, 10, 72, 30);
            _btnEkle.SetBounds(82, 8, 140, 34);
            UiTheme.StylePrimaryButton(_btnEkle);
            alt.Controls.AddRange(new Control[] { _adet, _btnEkle });

            gridCard.Controls.Add(_grid);
            gridCard.Controls.Add(alt);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = UiTheme.PageBg };

            Controls.Add(gridCard);
            Controls.Add(spacer);
            Controls.Add(searchCard);
            Controls.Add(lblTitle);

            _btnAra.Click += async (_, _) => await AraAsync();
            _sorgu.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AraAsync(); }
            };
            _btnEkle.Click += (_, _) => SepeteEkle();
        }

        private async Task AraAsync()
        {
            _btnAra.Enabled = false;
            _ozet.Text = "Aranıyor...";
            try
            {
                var servis = ServiceFactory.CreateAiSearchService(AppConfig.GeminiApiKey, AppConfig.GeminiModel);
                var sonuc = await servis.SearchAsync(_sorgu.Text);
                _sonuc = sonuc.Urunler;

                _grid.DataSource = _sonuc.Select(m => new SearchRow(m.Id, m.Restaurant.Ad, m.Ad, m.Category.Ad, m.Fiyat, m.Aciklama, m.Stokta)).ToList();
                _view.Columns["Id"].Visible = false;
                _view.Columns["Aciklama"].Caption = "Açıklama";
                _view.Columns["Fiyat"].DisplayFormat.FormatType = FormatType.Numeric;
                _view.Columns["Fiyat"].DisplayFormat.FormatString = "C2";
                _view.BestFitColumns();

                _ozet.Text = $"{sonuc.Urunler.Count} sonuç  •  Yorumlayan: {sonuc.Yorumlayici}  •  {sonuc.Filtre.Ozet()}" + (sonuc.Uyari != null ? $"  •  {sonuc.Uyari}" : "");
            }
            catch (DogrulamaHatasiException ex)
            {
                _ozet.Text = "";
                XtraMessageBox.Show(ex.Message, "Arama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _ozet.Text = "";
                XtraMessageBox.Show("Arama başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnAra.Enabled = true;
            }
        }

        private void SepeteEkle()
        {
            if (_view.GetFocusedRow() is not SearchRow satir)
            {
                XtraMessageBox.Show("Önce listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var urun = _sonuc.First(m => m.Id == satir.Id);
                Session.Cart.Add(urun, (int)_adet.Value);
                XtraMessageBox.Show($"{urun.Ad} sepete eklendi.", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is StokYetersizException or DogrulamaHatasiException or ArgumentException)
            {
                XtraMessageBox.Show(ex.Message, "Sepete eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
