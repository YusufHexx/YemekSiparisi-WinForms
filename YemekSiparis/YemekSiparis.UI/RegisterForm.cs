using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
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
        private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

        public string Email => _email.Text.Trim().ToLowerInvariant();

        public RegisterForm()
        {
            Text = "Yeni Müşteri Kaydı";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 420);
            BackColor = UiTheme.CardBg;
            AcceptButton = _btnKaydet;
            CancelButton = _btnIptal;

            var lblTitle = new LabelControl
            {
                Text = "Hesap Oluştur",
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.TextDark,
                Location = new Point(36, 28)
            };
            var lblSub = new LabelControl
            {
                Text = "Hızlıca sipariş vermek için bilgilerinizi girin",
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(38, 60)
            };

            _ad.Properties.NullValuePrompt = "Ad Soyad";
            _email.Properties.NullValuePrompt = "ornek@mail.com";
            _parola.Properties.NullValuePrompt = "En az 6 karakter";
            _tekrar.Properties.NullValuePrompt = "Parolayı tekrar girin";
            foreach (var t in new[] { _ad, _email, _parola, _tekrar })
            {
                t.Properties.NullValuePromptShowForEmptyValue = true;
                t.Properties.AutoHeight = false;
                t.Font = UiTheme.FontBody;
            }
            _parola.Properties.PasswordChar = '•';
            _tekrar.Properties.PasswordChar = '•';

            int y = 96;
            void Field(string label, Control ctrl)
            {
                Controls.Add(new LabelControl { Text = label, Font = UiTheme.FontBodyBold, ForeColor = UiTheme.TextDark, Location = new Point(36, y) });
                ctrl.SetBounds(36, y + 20, 348, 34);
                Controls.Add(ctrl);
                y += 62;
            }

            Controls.AddRange(new Control[] { lblTitle, lblSub });
            Field("Ad Soyad", _ad);
            Field("E-posta", _email);
            Field("Parola", _parola);
            Field("Parola Tekrar", _tekrar);

            _btnKaydet.SetBounds(36, y + 8, 224, 40);
            _btnIptal.SetBounds(270, y + 8, 114, 40);
            UiTheme.StylePrimaryButton(_btnKaydet);
            UiTheme.StyleSoftIconButton(_btnIptal);
            Controls.AddRange(new Control[] { _btnKaydet, _btnIptal });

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
