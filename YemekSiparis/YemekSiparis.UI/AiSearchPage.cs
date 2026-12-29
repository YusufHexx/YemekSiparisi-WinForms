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

            _view = new GridView(_grid);
            _grid.MainView = _view;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;

            _sorgu.Properties.NullValuePrompt = "Ne yemek istersin? Örn: 100 TL altı acılı tavuk";
            _sorgu.Properties.NullValuePromptShowForEmptyValue = true;
            _sorgu.Properties.MaxLength = 200;
            _adet.Properties.MinValue = 1;
            _adet.Properties.MaxValue = 50;
            _adet.Value = 1;
            _ozet.Appearance.ForeColor = Color.Gray;

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 80 };
            _sorgu.SetBounds(10, 10, 560, 28);
            _btnAra.SetBounds(580, 8, 100, 32);
            _ozet.SetBounds(10, 48, 900, 24);
            ust.Controls.AddRange(new Control[] { _sorgu, _btnAra, _ozet });

            var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 50 };
            _adet.SetBounds(10, 12, 70, 28);
            _btnEkle.SetBounds(90, 10, 140, 30);
            alt.Controls.AddRange(new Control[] { _adet, _btnEkle });

            Controls.Add(_grid);
            Controls.Add(ust);
            Controls.Add(alt);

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

                _ozet.Text = $"{sonuc.Urunler.Count} sonuç  |  Yorumlayan: {sonuc.Yorumlayici}  |  {sonuc.Filtre.Ozet()}" + (sonuc.Uyari != null ? $"  |  {sonuc.Uyari}" : "");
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
