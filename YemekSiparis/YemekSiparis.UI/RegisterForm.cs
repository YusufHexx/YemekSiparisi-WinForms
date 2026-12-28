using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Business;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public class RegisterForm : XtraForm
    {
        private readonly TextEdit _ad = new();
        private readonly TextEdit _email = new();
        private readonly TextEdit _parola = new();
        private readonly TextEdit _tekrar = new();
        private readonly SimpleButton _btnKaydet = new() { Text = "Kayıt Ol" };

        public string Email => _email.Text.Trim().ToLower();

        public RegisterForm()
        {
            Text = "Yeni Müşteri Kaydı";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 290);
            AcceptButton = _btnKaydet;

            _ad.Properties.NullValuePrompt = "Ad Soyad";
            _email.Properties.NullValuePrompt = "E-posta";
            _parola.Properties.NullValuePrompt = "Parola (en az 6 karakter)";
            _tekrar.Properties.NullValuePrompt = "Parola tekrar";
            foreach (var t in new[] { _ad, _email, _parola, _tekrar })
                t.Properties.NullValuePromptShowForEmptyValue = true;
            _parola.Properties.PasswordChar = '*';
            _tekrar.Properties.PasswordChar = '*';

            _ad.SetBounds(30, 25, 300, 28);
            _email.SetBounds(30, 65, 300, 28);
            _parola.SetBounds(30, 105, 300, 28);
            _tekrar.SetBounds(30, 145, 300, 28);
            _btnKaydet.SetBounds(30, 195, 300, 36);
            Controls.AddRange(new Control[] { _ad, _email, _parola, _tekrar, _btnKaydet });

            _btnKaydet.Click += async (_, _) => await KaydolAsync();
        }

        private async Task KaydolAsync()
        {
            if (_parola.Text != _tekrar.Text)
            {
                XtraMessageBox.Show("Parolalar eşleşmiyor.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnKaydet.Enabled = false;
            try
            {
                await ServiceFactory.CreateAuthService().RegisterCustomerAsync(_ad.Text, _email.Text, _parola.Text);
                XtraMessageBox.Show("Kayıt tamamlandı. Şimdi giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (DogrulamaHatasiException ex)
            {
                XtraMessageBox.Show(ex.Message, "Kayıt yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnKaydet.Enabled = true;
            }
        }
    }
}
