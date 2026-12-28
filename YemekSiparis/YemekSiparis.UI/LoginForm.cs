using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using YemekSiparis.Business;
using YemekSiparis.Domain.Exceptions;


namespace YemekSiparis.UI
{
    public partial class LoginForm : XtraForm
    {
        private readonly TextEdit _email = new();
        private readonly TextEdit _parola = new();
        private SimpleButton _btnGiris = new() { Text = "Giriş Yap" };
        private readonly SimpleButton _btnKayit = new() { Text = "Kayıt Ol" };

        public LoginForm()
        {
            Text = "Yemek Sipariş - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(360, 340);
            AcceptButton = _btnGiris;

            _email.Properties.NullValuePrompt = "E-posta";
            _email.Properties.NullValuePromptShowForEmptyValue = true;
            _parola.Properties.NullValuePrompt = "Parola";
            _parola.Properties.NullValuePromptShowForEmptyValue = true;
            _parola.Properties.PasswordChar = '*';

            var baslik = new LabelControl
            {
                Text = "Hoş geldiniz",
                Appearance = { Font = new Font("Segoe UI", 16f, FontStyle.Bold) }
            };

            var ipucu = new LabelControl
            {
                Text = "Demo: musteri@demo.com / Musteri123!\r\n" + "admin@demo.com / Admin123!\r\n" + "sahip@demo.com / Sahip123!\r\n" + "kurye@demo.com / Kurye123!",
                Appearance = { ForeColor = Color.Gray }
            };

            baslik.SetBounds(30, 20, 300, 30);
            _email.SetBounds(30, 65, 300, 28);
            _parola.SetBounds(30, 105, 300, 28);
            _btnGiris.SetBounds(30, 150, 300, 36);
            _btnKayit.SetBounds(30, 192, 300, 32);
            ipucu.SetBounds(30, 240, 300, 80);

            Controls.AddRange(new Control[] { baslik, _email, _parola, _btnGiris, _btnKayit, ipucu });
            _btnGiris.Click += async (_, _) => await GirisYapAsync();
            _btnKayit.Click += (_, _) =>
            {
                using var f = new RegisterForm();
                if (f.ShowDialog(this) == DialogResult.OK) _email.Text = f.Email;
            };
        }

        private async Task GirisYapAsync()
        {
            _btnGiris.Enabled = false;
            try
            {
                var auth = ServiceFactory.CreateAuthService();
                Session.CurrentUser = await auth.LoginAsync(_email.Text, _parola.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is DogrulamaHatasiException or UnauthorizedAccessException)
            {
                XtraMessageBox.Show(ex.Message, "Giriş başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally { _btnGiris.Enabled = true; }
        }
    }
}
