using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Ghost,
        Soft,
        Danger,
        DangerSolid,
        Link
    }

    public class FlatButton : Control
    {
        public string IconName;
        public ButtonVariant Variant = ButtonVariant.Secondary;
        public int IconSize = 17;
        public int CornerRadius = 9;
        public bool Bold;
        public bool Checked;
        public bool Compact;

        private bool _hover;
        private bool _pressed;

        public FlatButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9.5f);
            Cursor = Cursors.Hand;
            Size = new Size(120, 34);
        }

        public FlatButton(string text, string icon, ButtonVariant variant, int width, int height)
            : this()
        {
            Text = text;
            IconName = icon;
            Variant = variant;
            Size = new Size(width, height);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill;
            Color border;
            Color fore;
            ResolveColors(out fill, out border, out fore);

            if (!Enabled)
            {
                if (Variant == ButtonVariant.Primary || Variant == ButtonVariant.DangerSolid)
                {
                    fill = Ui.Mix(fill, Ui.Bg, 0.55);
                    fore = Color.White;
                }
                else
                {
                    fill = Ui.Mix(fill, Ui.Bg, 0.5);
                    fore = Ui.Muted;
                    border = Ui.Mix(border, Ui.Bg, 0.4);
                }
            }
            else if (_pressed)
            {
                fill = Ui.Darken(fill, 0.1);
            }
            else if (_hover)
            {
                fill = Ui.Mix(fill, Variant == ButtonVariant.Primary ? Color.Black : Ui.Accent, 0.08);
                if (Variant == ButtonVariant.Ghost || Variant == ButtonVariant.Link) fill = Color.FromArgb(243, 246, 251);
            }

            if (fill.A > 0)
            {
                Ui.DrawRound(g, r, CornerRadius, fill, border);
            }

            bool hasIcon = !string.IsNullOrEmpty(IconName);
            bool hasText = !string.IsNullOrEmpty(Text);
            int textW = hasText ? Ui.MeasureText(Text, Font, Width - 8) : 0;
            int gap = hasIcon && hasText ? 7 : 0;
            int total = (hasIcon ? IconSize : 0) + gap + textW;
            int x = (Width - total) / 2;
            int cy = Height / 2;

            if (hasIcon)
            {
                Icons.Draw(g, IconName, new Rectangle(x, cy - IconSize / 2, IconSize, IconSize), fore, 1.9f);
                x += IconSize + gap;
            }
            if (hasText)
            {
                Rectangle tr = new Rectangle(x, 0, textW + 4, Height);
                Ui.DrawText(g, Text, Font, fore, tr,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            if (Focused && TabStop)
            {
                using (Pen p = new Pen(Ui.Alpha(fore, 60), 1f))
                using (System.Drawing.Drawing2D.GraphicsPath path = Ui.RoundRect(new Rectangle(2, 2, Width - 5, Height - 5), CornerRadius - 2))
                {
                    p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                    g.DrawPath(p, path);
                }
            }
        }

        private void ResolveColors(out Color fill, out Color border, out Color fore)
        {
            switch (Variant)
            {
                case ButtonVariant.Primary:
                    fill = Ui.Accent;
                    border = Color.Transparent;
                    fore = Color.White;
                    break;
                case ButtonVariant.Ghost:
                    fill = Color.Transparent;
                    border = Color.Transparent;
                    fore = Checked ? Ui.Accent : Ui.TextSoft;
                    break;
                case ButtonVariant.Soft:
                    fill = Checked ? Ui.Accent : Ui.AccentSoft;
                    border = Color.Transparent;
                    fore = Checked ? Color.White : Ui.Accent;
                    break;
                case ButtonVariant.Danger:
                    fill = Checked ? Ui.Red : Ui.RedSoft;
                    border = Ui.Mix(Ui.Red, Color.White, 0.72);
                    fore = Checked ? Color.White : Ui.Red;
                    break;
                case ButtonVariant.DangerSolid:
                    fill = Ui.Red;
                    border = Color.Transparent;
                    fore = Color.White;
                    break;
                case ButtonVariant.Link:
                    fill = Color.Transparent;
                    border = Color.Transparent;
                    fore = Ui.Accent;
                    break;
                default:
                    fill = Color.White;
                    border = Ui.BorderStrong;
                    fore = Ui.Text;
                    break;
            }
            if (Bold && Font.Style != FontStyle.Bold)
            {
                Font = Ui.Font(Font.Size, FontStyle.Bold);
            }
        }
    }
}
