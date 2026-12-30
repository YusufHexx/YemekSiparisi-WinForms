using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.UI
{
    public class CampaignEditForm : XtraForm
    {
        private static readonly (string Ad, string Bas, string Bit)[] Temalar =
        {
        ("Turuncu", "#FF5C00", "#FF914D"),
        ("Kırmızı", "#E64A19", "#FF7043"),
        ("Amber", "#F57C00", "#FFB74D"),
        ("Yeşil", "#2E7D32", "#66BB6A"),
        ("Mavi", "#1565C0", "#42A5F5"),
        ("Mor", "#6A1B9A", "#AB47BC")
    };

        private readonly TextEdit _kod = new();
        private readonly TextEdit _etiket = new();
        private readonly TextEdit _baslik = new();
        private readonly TextEdit _aciklama = new();
        private readonly SpinEdit _oran = new();
        private readonly SpinEdit _min = new();
        private readonly CheckEdit _bitisVar = new() { Text = "Bitiş tarihi var" };
        private readonly DateEdit _bitis = new();
        private readonly ComboBoxEdit _tema = new();
        private readonly CheckEdit _aktif = new() { Text = "Aktif", Checked = true };
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnVazgec = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        public string Kod => _kod.Text.Trim();
        public string Etiket => _etiket.Text;
        public string Baslik => _baslik.Text;
        public string? Aciklama => string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text;
        public decimal Oran => _oran.Value;
        public decimal MinTutar => _min.Value;
        public DateTime? Bitis => _bitisVar.Checked && _bitis.EditValue is DateTime d ? d : null;
        public string RenkBaslangic => Temalar[Math.Max(0, _tema.SelectedIndex)].Bas;
        public string RenkBitis => Temalar[Math.Max(0, _tema.SelectedIndex)].Bit;
        public bool Aktif => _aktif.Checked;

        public CampaignEditForm(Campaign? mevcut = null)
        {
            Text = mevcut == null ? "Yeni Kampanya" : "Kampanyayı Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 610);
            CancelButton = _btnVazgec;

            _kod.Properties.MaxLength = 20;
            _kod.Properties.CharacterCasing = CharacterCasing.Upper;
            _etiket.Properties.MaxLength = 30;
            _baslik.Properties.MaxLength = 100;
            _aciklama.Properties.MaxLength = 200;

            _oran.Properties.MinValue = 1;
            _oran.Properties.MaxValue = 90;
            _oran.Properties.Increment = 5;
            _oran.Properties.IsFloatValue = false;
            _oran.Value = 10;

            _min.Properties.MinValue = 0;
            _min.Properties.MaxValue = 100000;
            _min.Properties.Increment = 50;
            _min.Properties.IsFloatValue = false;

            _bitis.EditValue = DateTime.Today.AddDays(30);
            _bitis.Enabled = false;
            _bitisVar.CheckedChanged += (_, _) => _bitis.Enabled = _bitisVar.Checked;

            _tema.Properties.Items.AddRange(Temalar.Select(t => t.Ad).ToArray());
            _tema.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _tema.SelectedIndex = 0;
            _etiket.Text = "FIRSAT";

            int y = 15;
            void Satir(string etiket, Control kontrol)
            {
                Controls.Add(new LabelControl { Text = etiket, Location = new Point(20, y) });
                kontrol.SetBounds(20, y + 20, 340, 28);
                Controls.Add(kontrol);
                y += 60;
            }

            Satir("Kupon kodu (harf ve rakam)", _kod);
            Satir("Etiket (bannerda küçük yazı)", _etiket);
            Satir("Başlık", _baslik);
            Satir("Açıklama (isteğe bağlı)", _aciklama);
            Satir("İndirim oranı (%)", _oran);
            Satir("Minimum sepet tutarı (₺, 0 = sınır yok)", _min);

            _bitisVar.SetBounds(20, y, 200, 24);
            _bitis.SetBounds(20, y + 28, 340, 28);
            y += 70;
            Satir("Banner rengi", _tema);

            _aktif.SetBounds(20, y, 200, 24);
            _btnKaydet.SetBounds(20, y + 36, 160, 34);
            _btnVazgec.SetBounds(200, y + 36, 160, 34);
            Controls.AddRange(new Control[] { _bitisVar, _bitis, _aktif, _btnKaydet, _btnVazgec });

            if (mevcut != null)
            {
                _kod.Text = mevcut.Kod;
                _kod.Properties.ReadOnly = true;    
                _etiket.Text = mevcut.Etiket;
                _baslik.Text = mevcut.Baslik;
                _aciklama.Text = mevcut.Aciklama ?? "";
                _oran.Value = mevcut.IndirimOrani;
                _min.Value = mevcut.MinSepetTutari;
                if (mevcut.BitisTarihi != null)
                {
                    _bitisVar.Checked = true;
                    _bitis.EditValue = mevcut.BitisTarihi.Value;
                }
                _aktif.Checked = mevcut.Aktif;
                var index = Array.FindIndex(Temalar, t => t.Bas == mevcut.RenkBaslangic);
                _tema.SelectedIndex = index >= 0 ? index : 0;
            }

            _btnKaydet.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(Kod) || string.IsNullOrWhiteSpace(Baslik))
                {
                    XtraMessageBox.Show("Kupon kodu ve başlık zorunludur.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
            };
        }
    }
}
