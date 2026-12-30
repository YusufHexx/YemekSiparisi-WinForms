using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using YemekSiparis.Domain.Enums;

namespace YemekSiparis.UI;

public class StaffEditForm : XtraForm
{
    private static readonly (string Ad, StaffRole Rol)[] Roller =
    {
        ("Müşteri", StaffRole.Musteri),
        ("Kurye", StaffRole.Kurye),
        ("Restoran Sahibi", StaffRole.RestoranSahibi),
        ("Yönetici", StaffRole.Yonetici)
    };

    private readonly ComboBoxEdit _rol = new();
    private readonly TextEdit _ad = new();
    private readonly TextEdit _email = new();
    private readonly TextEdit _parola = new();
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };

    public StaffRole Rol => Roller[Math.Max(0, _rol.SelectedIndex)].Rol;
    public string Ad => _ad.Text;
    public string Email => _email.Text;
    public string Parola => _parola.Text;

    public StaffEditForm()
    {
        Text = "Yeni Kullanıcı";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(360, 280);
        AcceptButton = _btnKaydet;

        _rol.Properties.Items.AddRange(Roller.Select(r => r.Ad).ToArray());
        _rol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _rol.SelectedIndex = 0;

        _ad.Properties.NullValuePrompt = "Ad Soyad";
        _email.Properties.NullValuePrompt = "E-posta";
        _parola.Properties.NullValuePrompt = "Parola (en az 6 karakter)";
        foreach (var t in new[] { _ad, _email, _parola })
            t.Properties.NullValuePromptShowForEmptyValue = true;
        _parola.Properties.PasswordChar = '*';

        _rol.SetBounds(30, 25, 300, 28);
        _ad.SetBounds(30, 65, 300, 28);
        _email.SetBounds(30, 105, 300, 28);
        _parola.SetBounds(30, 145, 300, 28);
        _btnKaydet.SetBounds(30, 195, 300, 36);
        Controls.AddRange(new Control[] { _rol, _ad, _email, _parola, _btnKaydet });

        _btnKaydet.Click += (_, _) => DialogResult = DialogResult.OK;
    }
}