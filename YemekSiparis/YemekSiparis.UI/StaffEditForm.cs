using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;

namespace YemekSiparis.UI
{
    public class StaffEditForm : XtraForm
    {
        private readonly TextEdit _ad = new();
        private readonly TextEdit _email = new();
        private readonly TextEdit _parola = new();
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
        private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        public string Ad => _ad.Text;
        public string Email => _email.Text;
        public string Parola => _parola.Text;

        public StaffEditForm(string baslik)
        {
            Text = baslik;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(400, 340);
            BackColor = UiTheme.CardBg;
            AcceptButton = _btnKaydet;
            CancelButton = _btnIptal;

            var lblTitle = new LabelControl
            {
                Text = baslik,
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(30, 24)
            };
            Controls.Add(lblTitle);

            _ad.Properties.NullValuePrompt = "Ad Soyad";
            _email.Properties.NullValuePrompt = "ornek@mail.com";
            _parola.Properties.NullValuePrompt = "En az 6 karakter";
            foreach (var t in new[] { _ad, _email, _parola })
            {
                t.Properties.NullValuePromptShowForEmptyValue = true;
                t.Properties.AutoHeight = false;
                t.Font = UiTheme.FontBody;
            }
            _parola.Properties.PasswordChar = '•';

            int y = 72;
            void Field(string label, Control ctrl)
            {
                Controls.Add(new LabelControl { Text = label, Font = UiTheme.FontBodyBold, ForeColor = UiTheme.TextDark, Location = new Point(30, y) });
                ctrl.SetBounds(30, y + 20, 340, 34);
                Controls.Add(ctrl);
                y += 62;
            }

            Field("Ad Soyad", _ad);
            Field("E-posta", _email);
            Field("Parola", _parola);

            _btnKaydet.SetBounds(30, y + 10, 210, 40);
            _btnIptal.SetBounds(250, y + 10, 120, 40);
            UiTheme.StylePrimaryButton(_btnKaydet);
            UiTheme.StyleSoftIconButton(_btnIptal);
            Controls.AddRange(new Control[] { _btnKaydet, _btnIptal });

            _btnKaydet.Click += (_, _) => DialogResult = DialogResult.OK;
        }
    }
}
