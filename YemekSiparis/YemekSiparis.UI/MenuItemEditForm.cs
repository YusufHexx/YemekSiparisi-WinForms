using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using YemekSiparis.Business;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.UI;

public class MenuItemEditForm : XtraForm
{
    public record Secenek(int Id, string Ad);

    private readonly LookUpEdit _restoran = new();
    private readonly LookUpEdit _kategori = new();
    private readonly TextEdit _ad = new();
    private readonly SpinEdit _fiyat = new();
    private readonly MemoEdit _aciklama = new();
    private readonly PictureEdit _resim = new();
    private readonly SimpleButton _btnSec = new() { Text = "Fotoğraf Seç..." };
    private readonly SimpleButton _btnKaldir = new() { Text = "Kaldır" };
    private readonly CheckEdit _stokta = new() { Text = "Ürün stokta mevcut", Checked = true };
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
    private readonly SimpleButton _btnVazgec = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

    public int RestaurantId => _restoran.EditValue is int r ? r : 0;
    public int CategoryId => _kategori.EditValue is int k ? k : 0;
    public string Ad => _ad.Text;
    public decimal Fiyat => _fiyat.Value;
    public string? Aciklama => string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim();
    public bool Stokta => _stokta.Checked;

    public string? YeniResimYolu { get; private set; }
    public bool ResimKaldirildi { get; private set; }

    public MenuItemEditForm(IEnumerable<Secenek> restoranlar, IEnumerable<Secenek> kategoriler,
        MenuItem? mevcut = null)
    {
        Text = mevcut == null ? "Yeni Ürün" : "Ürünü Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(700, 460);
        BackColor = UiTheme.PageBg;
        CancelButton = _btnVazgec;

        var restoranListesi = restoranlar.ToList();
        Ayarla(_restoran, restoranListesi, "Restoran seçin");
        Ayarla(_kategori, kategoriler.ToList(), "Kategori seçin");

        _ad.Properties.AutoHeight = false;
        _ad.Font = UiTheme.FontBody;
        _ad.Properties.NullValuePrompt = "Örn: Margherita Pizza";
        _ad.Properties.NullValuePromptShowForEmptyValue = true;

        _fiyat.Properties.MinValue = 0;
        _fiyat.Properties.MaxValue = 100000;
        _fiyat.Properties.Increment = 5;
        _fiyat.Properties.Mask.EditMask = "n2";
        _fiyat.Properties.Mask.UseMaskAsDisplayFormat = true;
        _fiyat.Properties.AutoHeight = false;
        _fiyat.Font = UiTheme.FontBody;

        _aciklama.Font = UiTheme.FontBody;

        _resim.Properties.SizeMode = PictureSizeMode.Zoom;
        _resim.Properties.ShowMenu = false;
        _resim.Properties.NullText = "Fotoğraf yok";
        _resim.Properties.Appearance.BackColor = UiTheme.PageBg;
        _resim.Properties.Appearance.ForeColor = UiTheme.TextMuted;
        _resim.Properties.Appearance.Options.UseBackColor = true;
        _resim.Properties.Appearance.Options.UseForeColor = true;
        _resim.BorderStyle = BorderStyles.Simple;

        _stokta.Font = UiTheme.FontBodyBold;
        _stokta.ForeColor = UiTheme.TextDark;

        var lblTitle = new LabelControl
        {
            Text = mevcut == null ? "Yeni Ürün Ekle" : "Ürünü Düzenle",
            Font = UiTheme.FontTitle,
            ForeColor = UiTheme.TextDark,
            Location = new Point(24, 18)
        };
        Controls.Add(lblTitle);


        var leftCard = new PanelControl
        {
            Location = new Point(24, 58),
            Size = new Size(376, 330)
        };
        UiTheme.StyleCard(leftCard);
        Controls.Add(leftCard);

        int y = 16;
        void Satir(string etiket, Control kontrol, int yukseklik = 32)
        {
            leftCard.Controls.Add(new LabelControl
            {
                Text = etiket,
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(18, y)
            });
            kontrol.SetBounds(18, y + 19, 340, yukseklik);
            leftCard.Controls.Add(kontrol);
            y += yukseklik + 26;
        }

        Satir("Restoran", _restoran);
        Satir("Kategori", _kategori);
        Satir("Ürün Adı", _ad);
        Satir("Fiyat (₺)", _fiyat);
        Satir("Açıklama", _aciklama, 64);

        var rightCard = new PanelControl
        {
            Location = new Point(416, 58),
            Size = new Size(260, 330)
        };
        UiTheme.StyleCard(rightCard);
        Controls.Add(rightCard);

        var lblFoto = new LabelControl
        {
            Text = "Ürün Fotoğrafı",
            Font = UiTheme.FontBodyBold,
            ForeColor = UiTheme.TextDark,
            Location = new Point(18, 16)
        };
        var lblFotoInfo = new LabelControl
        {
            Text = "JPG / PNG, en fazla 5 MB",
            Font = UiTheme.FontSmall,
            ForeColor = UiTheme.TextMuted,
            Location = new Point(18, 36)
        };

        _resim.SetBounds(18, 58, 224, 170);

        _btnSec.SetBounds(18, 238, 134, 34);
        UiTheme.StyleSoftIconButton(_btnSec);

        _btnKaldir.SetBounds(160, 238, 82, 34);
        _btnKaldir.Appearance.BackColor = Color.FromArgb(253, 237, 237);
        _btnKaldir.Appearance.ForeColor = UiTheme.DangerRed;
        _btnKaldir.Appearance.Font = UiTheme.FontBodyBold;
        _btnKaldir.Appearance.Options.UseBackColor = true;
        _btnKaldir.Appearance.Options.UseForeColor = true;
        _btnKaldir.Appearance.Options.UseFont = true;
        _btnKaldir.ButtonStyle = BorderStyles.NoBorder;
        _btnKaldir.Cursor = Cursors.Hand;

        _stokta.SetBounds(18, 288, 224, 26);

        rightCard.Controls.AddRange(new Control[] { lblFoto, lblFotoInfo, _resim, _btnSec, _btnKaldir, _stokta });

        // Alt Aksiyon Butonları
        _btnVazgec.SetBounds(416, 404, 114, 38);
        _btnKaydet.SetBounds(540, 404, 136, 38);
        UiTheme.StyleSoftIconButton(_btnVazgec);
        UiTheme.StylePrimaryButton(_btnKaydet);
        Controls.AddRange(new Control[] { _btnVazgec, _btnKaydet });

        if (mevcut != null)
        {
            _restoran.EditValue = mevcut.RestaurantId;
            _restoran.Enabled = false;        
            _kategori.EditValue = mevcut.CategoryId;
            _ad.Text = mevcut.Ad;
            _fiyat.Value = mevcut.Fiyat;
            _aciklama.Text = mevcut.Aciklama ?? "";
            _stokta.Checked = mevcut.Stokta;
            _resim.Image = ProductImages.Oku(ServiceFactory.Images.TamYol(mevcut.ResimDosyasi), 600);
        }
        else if (restoranListesi.Count > 0)
        {
            _restoran.EditValue = restoranListesi[0].Id;
        }

        _btnSec.Click += (_, _) => FotografSec();
        _btnKaldir.Click += (_, _) =>
        {
            YeniResimYolu = null;
            ResimKaldirildi = true;
            _resim.Image = null;
        };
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
        lookUp.Properties.AutoHeight = false;
        lookUp.Font = UiTheme.FontBody;
    }

    private void FotografSec()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Ürün fotoğrafı seç",
            Filter = "Fotoğraf dosyaları|*.jpg;*.jpeg;*.png"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var onizleme = ProductImages.Oku(dialog.FileName, 600);
        if (onizleme == null)
        {
            XtraMessageBox.Show("Seçilen dosya geçerli bir fotoğraf değil.", "Fotoğraf",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _resim.Image = onizleme;
        YeniResimYolu = dialog.FileName;     
        ResimKaldirildi = false;
    }

    private void Kaydet()
    {
        if (RestaurantId == 0 || CategoryId == 0 || string.IsNullOrWhiteSpace(Ad))
        {
            XtraMessageBox.Show("Restoran, kategori ve ürün adı zorunludur.", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
