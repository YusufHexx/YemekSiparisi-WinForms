using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using YemekSiparis.Business;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.UI
{
    public partial class LoginForm : XtraForm
    {
        private readonly TextEdit _email = new();
        private readonly TextEdit _parola = new();
        private readonly SimpleButton _btnGiris = new() { Text = "Giriş Yap  →" };
        private readonly SimpleButton _btnKayit = new() { Text = "Yeni Hesap Oluştur" };

        private bool _kartHover;
        private Image? _logoImage;

        public LoginForm()
        {
            Text = "Yemek Sipariş - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(860, 540);
            BackColor = UiTheme.PageBg;
            DoubleBuffered = true;
            AcceptButton = _btnGiris;

            var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logohex.jpeg");
            if (File.Exists(logoPath))
            {
                _logoImage = Image.FromFile(logoPath);
            }

            FormClosed += (_, _) => _logoImage?.Dispose();

            BuildUi();
        }

        private void BuildUi()
        {
            var leftCard = new Panel
            {
                Location = new Point(22, 22),
                Size = new Size(340, 496),
                BackColor = Color.Transparent
            };
            leftCard.Paint += LeftCard_Paint;
            Controls.Add(leftCard);

            var lblBrand = new LabelControl
            {
                Text = "YemekSipariş",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(300, 36),
                Location = new Point(20, 395),
                Appearance = { TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center } }
            };
            var lblSlogan = new LabelControl
            {
                Text = "En sevdiğin lezzetler, sıcacık ve\ndakikalar içinde kapında.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 240, 225),
                BackColor = Color.Transparent,
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(300, 42),
                Location = new Point(20, 434),
                Appearance = { TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center } }
            };
            leftCard.Controls.AddRange(new Control[] { lblBrand, lblSlogan });

            var rightHost = new Panel
            {
                Location = new Point(378, 16),
                Size = new Size(466, 508),
                BackColor = Color.Transparent
            };
            rightHost.Paint += RightHost_Paint;
            Controls.Add(rightHost);

            var inner = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(442, 484),
                BackColor = Color.White
            };
            inner.MouseEnter += (_, _) => SetCardHover(rightHost, true);
            inner.MouseLeave += (_, _) => SetCardHover(rightHost, false);
            rightHost.Controls.Add(inner);

            var baslik = new LabelControl
            {
                Text = "Hoş geldiniz",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = UiTheme.TextDark,
                Location = new Point(34, 28)
            };
            var altBaslik = new LabelControl
            {
                Text = "Devam etmek için hesabınızla giriş yapın",
                Font = UiTheme.FontBody,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(36, 66)
            };

            var lblEmail = new LabelControl
            {
                Text = "E-posta",
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(34, 106)
            };
            _email.Properties.NullValuePrompt = "ornek@mail.com";
            _email.Properties.NullValuePromptShowForEmptyValue = true;
            _email.Properties.AutoHeight = false;
            _email.Font = UiTheme.FontBody;
            _email.SetBounds(34, 128, 374, 38);

            var lblParola = new LabelControl
            {
                Text = "Parola",
                Font = UiTheme.FontBodyBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(34, 178)
            };
            _parola.Properties.NullValuePrompt = "••••••••";
            _parola.Properties.NullValuePromptShowForEmptyValue = true;
            _parola.Properties.PasswordChar = '•';
            _parola.Properties.AutoHeight = false;
            _parola.Font = UiTheme.FontBody;
            _parola.SetBounds(34, 200, 374, 38);

            _btnGiris.SetBounds(34, 256, 374, 44);
            UiTheme.StylePrimaryButton(_btnGiris);

            _btnKayit.SetBounds(34, 308, 374, 38);
            UiTheme.StyleSoftIconButton(_btnKayit);

            var demoBox = new PanelControl
            {
                Location = new Point(34, 364),
                Size = new Size(374, 96),
                BorderStyle = BorderStyles.Simple
            };
            demoBox.Appearance.BackColor = UiTheme.PageBg;
            demoBox.Appearance.BorderColor = UiTheme.BorderColor;
            demoBox.Appearance.Options.UseBackColor = true;
            demoBox.Appearance.Options.UseBorderColor = true;

            var lblDemoBaslik = new LabelControl
            {
                Text = "Demo Hesaplar",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryOrange,
                Location = new Point(14, 8)
            };
            var ipucu = new LabelControl
            {
                Text = "Müşteri: musteri@demo.com / Musteri123!\r\n" +
                       "Admin: admin@demo.com / Admin123!\r\n" +
                       "Sahip: sahip@demo.com / Sahip123!\r\n" +
                       "Kurye: kurye@demo.com / Kurye123!",
                Font = new Font("Segoe UI", 8.2F),
                ForeColor = UiTheme.TextMuted,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Location = new Point(14, 28),
                Size = new Size(346, 62)
            };
            demoBox.Controls.AddRange(new Control[] { lblDemoBaslik, ipucu });

            foreach (Control c in new Control[] { baslik, altBaslik, lblEmail, _email, lblParola, _parola, _btnGiris, _btnKayit, demoBox })
            {
                c.MouseEnter += (_, _) => SetCardHover(rightHost, true);
            }

            inner.Controls.AddRange(new Control[]
            {
                baslik, altBaslik, lblEmail, _email, lblParola, _parola, _btnGiris, _btnKayit, demoBox
            });

            _btnGiris.Click += async (_, _) => await GirisYapAsync();
            _btnKayit.Click += (_, _) =>
            {
                using var f = new RegisterForm();
                if (f.ShowDialog(this) == DialogResult.OK) _email.Text = f.Email;
            };
        }

        private void SetCardHover(Control host, bool hover)
        {
            if (_kartHover == hover) return;
            _kartHover = hover;
            host.Invalidate();
        }

        private void LeftCard_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control panel) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var cardPath = UiTheme.RoundedRect(rect, 22);
            using var brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(245, 118, 22),
                Color.FromArgb(226, 92, 16),
                LinearGradientMode.Vertical);
            g.FillPath(brush, cardPath);

            var logoRect = new Rectangle(24, 38, 292, 292);
            if (_logoImage != null)
            {
                var shadowRect = new Rectangle(logoRect.X + 2, logoRect.Y + 6, logoRect.Width, logoRect.Height);
                using var shadowPath = UiTheme.RoundedRect(shadowRect, 24);
                using var shadowBrush = new SolidBrush(Color.FromArgb(45, 0, 0, 0));
                g.FillPath(shadowBrush, shadowPath);

                using var logoClip = UiTheme.RoundedRect(logoRect, 24);
                g.SetClip(logoClip);
                g.DrawImage(_logoImage, logoRect);
                g.ResetClip();
            }
        }

        private void RightHost_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control host) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int maxLayers = _kartHover ? 8 : 5;
            int baseAlpha = _kartHover ? 16 : 10;

            for (int i = maxLayers; i >= 1; i--)
            {
                var shadowRect = new Rectangle(
                    10 - i + 1,
                    10 - i + 3,
                    host.Width - 20 + (i * 2) - 2,
                    host.Height - 20 + (i * 2) - 2);

                using var sPath = UiTheme.RoundedRect(shadowRect, 18 + i);
                using var sBrush = new SolidBrush(Color.FromArgb(baseAlpha, 30, 20, 10));
                g.FillPath(sBrush, sPath);
            }

            var cardRect = new Rectangle(10, 10, host.Width - 24, host.Height - 24);
            using var cPath = UiTheme.RoundedRect(cardRect, 18);
            using var cBrush = new SolidBrush(Color.White);
            g.FillPath(cBrush, cPath);

            using var pen = new Pen(_kartHover ? UiTheme.PrimaryOrange : UiTheme.BorderColor, _kartHover ? 1.5f : 1f);
            g.DrawPath(pen, cPath);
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
