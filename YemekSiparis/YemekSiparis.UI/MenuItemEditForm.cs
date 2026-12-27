using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;


namespace YemekSiparis.UI
{
    public class MenuItemEditForm : XtraForm
    {
        public record Secenek(int Id, string Ad);

        private readonly LookUpEdit _restoran = new();
        private readonly LookUpEdit _kategori = new();
        private readonly TextEdit _ad = new();
        private readonly SpinEdit _fiyat = new();
        private readonly MemoEdit _aciklama = new();
        private readonly CheckEdit _stokta = new() { Text = "Stokta", Checked = true };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnVazgec = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        public int RestaurantId => _restoran.EditValue is int r ? r : 0;
        public int CategoryId => _kategori.EditValue is int k ? k : 0;
        public string Ad => _ad.Text;
        public decimal Fiyat => _fiyat.Value;
        public string? Aciklama => string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim();
        public bool Stokta => _stokta.Checked;

        public MenuItemEditForm(IEnumerable<Secenek> restoranlar, IEnumerable<Secenek> kategoriler, MenuItem? mevcut = null)
        {
            Text = mevcut == null ? "Yeni Ürün" : "Ürünü Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 440);
            CancelButton = _btnVazgec;

            var restoranListesi = restoranlar.ToList();
            Ayarla(_restoran, restoranListesi, "Restoran seçin");
            Ayarla(_kategori, kategoriler.ToList(), "Kategori seçin");

            _fiyat.Properties.MinValue = 0;
            _fiyat.Properties.MaxValue = 100000;
            _fiyat.Properties.Increment = 5;
            _fiyat.Properties.Mask.EditMask = "n2";
            _fiyat.Properties.Mask.UseMaskAsDisplayFormat = true;

            int y = 15;
            void Satir(string etiket, Control kontrol, int yukseklik = 28)
            {
                Controls.Add(new LabelControl { Text = etiket, Location = new Point(20, y) });
                kontrol.SetBounds(20, y + 20, 340, yukseklik);
                Controls.Add(kontrol);
                y += yukseklik + 32;
            }

            Satir("Restoran", _restoran);
            Satir("Kategori", _kategori);
            Satir("Ürün adı", _ad);
            Satir("Fiyat (₺)", _fiyat);
            Satir("Açıklama", _aciklama, 60);
            _stokta.SetBounds(20, y, 200, 24);
            _btnKaydet.SetBounds(20, y + 40, 160, 34);
            _btnVazgec.SetBounds(200, y + 40, 160, 34);
            Controls.AddRange(new Control[] { _stokta, _btnKaydet, _btnVazgec });

            if (mevcut != null)
            {
                _restoran.EditValue = mevcut.RestaurantId;
                _restoran.Enabled = false;    
                _kategori.EditValue = mevcut.CategoryId;
                _ad.Text = mevcut.Ad;
                _fiyat.Value = mevcut.Fiyat;
                _aciklama.Text = mevcut.Aciklama ?? "";
                _stokta.Checked = mevcut.Stokta;
            }
            else if (restoranListesi.Count > 0)
            {
                _restoran.EditValue = restoranListesi[0].Id;
            }

            _btnKaydet.Click += (_, _) => Kaydet();
        }

        private static void Ayarla(LookUpEdit lookUp, List<Secenek> liste, string bosMetin)
        {
            lookUp.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ad"));
            lookUp.Properties.DisplayMember = "Ad";
            lookUp.Properties.ValueMember = "Id";
            lookUp.Properties.ShowHeader = false;
            lookUp.Properties.NullText = bosMetin;
            lookUp.Properties.DataSource = liste;
        }

        private void Kaydet()
        {
            if (RestaurantId == 0 || CategoryId == 0 || string.IsNullOrWhiteSpace(Ad))
            {
                XtraMessageBox.Show("Restoran, kategori ve ürün adı zorunludur.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
