using System.Drawing;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace YemekSiparis.UI
{
    public static class UiTheme
    {
        public static readonly Color PrimaryOrange = Color.FromArgb(226, 132, 38);   
        public static readonly Color PrimaryOrangeHover = Color.FromArgb(204, 114, 26);
        public static readonly Color SoftOrangeBg = Color.FromArgb(253, 241, 226);     
        public static readonly Color SidebarBg = Color.FromArgb(243, 242, 240);       
        public static readonly Color PageBg = Color.FromArgb(250, 249, 247);           
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(236, 234, 230);
        public static readonly Color TextDark = Color.FromArgb(36, 36, 36);
        public static readonly Color TextMuted = Color.FromArgb(145, 145, 145);
        public static readonly Color StarColor = Color.FromArgb(65, 65, 65);
        public static readonly Color DangerRed = Color.FromArgb(215, 65, 65);

        public static readonly Font FontTitle = new("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontSubtitle = new("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBodyBold = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontSmall = new("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font FontPrice = new("Segoe UI", 12F, FontStyle.Bold);

        public static void ApplyGlobalTheme()
        {
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            DevExpress.Utils.AppearanceObject.DefaultFont = FontBody;
            DevExpress.Utils.AppearanceObject.DefaultMenuFont = FontBody;
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawCircularImage(Graphics g, Image? img, Rectangle rect, string? fallbackText = null)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = new GraphicsPath();
            path.AddEllipse(rect);
            g.SetClip(path);

            if (img != null)
            {
                g.DrawImage(img, rect);
            }
            else
            {
                using var brush = new SolidBrush(SoftOrangeBg);
                g.FillEllipse(brush, rect);
                if (!string.IsNullOrEmpty(fallbackText))
                {
                    using var f = new Font("Segoe UI", 22F, FontStyle.Bold);
                    using var tb = new SolidBrush(PrimaryOrange);
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(fallbackText, f, tb, rect, sf);
                }
            }
            g.ResetClip();

            using var pen = new Pen(Color.FromArgb(228, 224, 218), 2);
            g.DrawEllipse(pen, rect);
        }

        public static void StylePrimaryButton(SimpleButton btn)
        {
            btn.Appearance.BackColor = PrimaryOrange;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = FontBodyBold;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = PrimaryOrangeHover;
            btn.AppearanceHovered.Options.UseBackColor = true;
            btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSoftIconButton(SimpleButton btn)
        {
            btn.Appearance.BackColor = SoftOrangeBg;
            btn.Appearance.ForeColor = PrimaryOrange;
            btn.Appearance.Font = FontBodyBold;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleCard(PanelControl panel)
        {
            panel.Appearance.BackColor = CardBg;
            panel.Appearance.BorderColor = BorderColor;
            panel.Appearance.Options.UseBackColor = true;
            panel.Appearance.Options.UseBorderColor = true;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        }

        public static void StyleGrid(GridView view)
        {
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsBehavior.Editable = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.RowHeight = 38;
            view.ColumnPanelRowHeight = 40;

            view.Appearance.HeaderPanel.Font = FontBodyBold;
            view.Appearance.HeaderPanel.ForeColor = TextDark;
            view.Appearance.HeaderPanel.BackColor = SoftOrangeBg;
            view.Appearance.HeaderPanel.Options.UseFont = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.Appearance.HeaderPanel.Options.UseBackColor = true;

            view.Appearance.FocusedRow.BackColor = SoftOrangeBg;
            view.Appearance.FocusedRow.ForeColor = PrimaryOrange;
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;
        }
    }
}
