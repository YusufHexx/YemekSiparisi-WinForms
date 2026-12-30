using System;
using System.Drawing;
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
        private readonly SimpleButton _btnGiris = new() { Text = "Giriş Yap" };
        private readonly SimpleButton _btnKayit = new() { Text = "Yeni Hesap Oluştur" };

        public LoginForm()
        {
            Text = "Yemek Sipariş - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(760, 460);
            BackColor = UiTheme.CardBg;
            AcceptButton = _btnGiris;

            BuildUi();
        }

        private void BuildUi()
        {
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 310,
                BackColor = UiTheme.PrimaryOrange
            };

            var lblBrand = new LabelControl
            {
                Text = "YemekSipariş",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(34, 130)
            };
            var lblSlogan = new LabelControl
            {
                Text = "En sevdiğin lezzetler,\nsıcacık ve dakikalar içinde kapında.",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 243, 230),
                Location = new Point(36, 178)
            };
            var lblTag = new LabelControl
            {
                Text = "Hızlı • Taze • Güvenilir",
                Font = UiTheme.FontSmall,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(45, 0, 0, 0),
                Padding = new Padding(10, 4, 10, 4),
                Location = new Point(36, 240)
            };
            leftPanel.Controls.AddRange(new Control[] { lblBrand, lblSlogan, lblTag });

            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardBg,
                Padding = new Padding(44, 48, 44, 30)
            };

            var baslik = new LabelControl
            {
                Text = "Hoş geldiniz",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = UiTheme.TextDark,
                Location = new Point(44, 48)
            };
            var altBaslik = new LabelControl
            {
                Text = "Devam etmek için hesabınızla giriş yapın",
                Font = UiTheme.FontBody,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(46, 82)
            };

            var lblEmail = new LabelControl
            {
                Text = "E-posta",
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(44, 126)
            };
            _email.Properties.NullValuePrompt = "ornek@mail.com";
            _email.Properties.NullValuePromptShowForEmptyValue = true;
            _email.Properties.AutoHeight = false;
            _email.Font = UiTheme.FontBody;
            _email.SetBounds(44, 148, 360, 36);

            var lblParola = new LabelControl
            {
                Text = "Parola",
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(44, 198)
            };
            _parola.Properties.NullValuePrompt = "••••••••";
            _parola.Properties.NullValuePromptShowForEmptyValue = true;
            _parola.Properties.PasswordChar = '•';
            _parola.Properties.AutoHeight = false;
            _parola.Font = UiTheme.FontBody;
            _parola.SetBounds(44, 220, 360, 36);

            _btnGiris.SetBounds(44, 276, 360, 42);
            UiTheme.StylePrimaryButton(_btnGiris);

            _btnKayit.SetBounds(44, 326, 360, 36);
            UiTheme.StyleSoftIconButton(_btnKayit);

            var ipucu = new LabelControl
            {
                Text = "Demo hesaplar:\n" + "Müşteri: musteri@demo.com / Musteri123!   •   Admin: admin@demo.com / Admin123!\n" + "Sahip: sahip@demo.com / Sahip123!   •   Kurye: kurye@demo.com / Kurye123!",
                Font = new Font("Segoe UI", 8F),
                ForeColor = UiTheme.TextMuted,
                Location = new Point(44, 382)
            };

            rightPanel.Controls.AddRange(new Control[]
            {
                baslik, altBaslik, lblEmail, _email, lblParola, _parola, _btnGiris, _btnKayit, ipucu
            });

            Controls.Add(rightPanel);
            Controls.Add(leftPanel);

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
            finally
            {
                _btnGiris.Enabled = true;
            }
        }
    }
}
