using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.UI
{
    public class StaffEditForm : XtraForm
    {
        private readonly TextEdit _ad = new();
        private readonly TextEdit _email = new();
        private readonly TextEdit _parola = new();
        private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };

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
            ClientSize = new Size(360, 230);
            AcceptButton = _btnKaydet;

            _ad.Properties.NullValuePrompt = "Ad Soyad";
            _email.Properties.NullValuePrompt = "E-posta";
            _parola.Properties.NullValuePrompt = "Parola (en az 6 karakter)";
            foreach (var t in new[] { _ad, _email, _parola })
                t.Properties.NullValuePromptShowForEmptyValue = true;
            _parola.Properties.PasswordChar = '*';

            _ad.SetBounds(30, 25, 300, 28);
            _email.SetBounds(30, 65, 300, 28);
            _parola.SetBounds(30, 105, 300, 28);
            _btnKaydet.SetBounds(30, 155, 300, 36);
            Controls.AddRange(new Control[] { _ad, _email, _parola, _btnKaydet });

            _btnKaydet.Click += (_, _) => DialogResult = DialogResult.OK;
        }
    }
}
