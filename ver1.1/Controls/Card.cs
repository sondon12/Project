using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class Card : Panel
    {
        public string Title;
        public string Subtitle;
        public bool ShowTitle = true;
        public int CornerRadius = 12;

        public Card()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9.5f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Ui.DrawRound(g, r, CornerRadius, Color.White, Ui.Border);
            if (ShowTitle && !string.IsNullOrEmpty(Title))
            {
                Ui.DrawText(g, Title, Ui.Font(10.5f, FontStyle.Bold), Ui.Text,
                    new Rectangle(18, 14, Width - 36, 22),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                if (!string.IsNullOrEmpty(Subtitle))
                {
                    Ui.DrawText(g, Subtitle, Ui.Font(8.5f), Ui.Muted,
                        new Rectangle(18, 35, Width - 36, 18),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }

    public class Avatar : Control
    {
        public string Initials = "АЕ";
        public Color CircleColor = Ui.AccentSoft;
        public Color TextColor = Ui.Accent;
        public bool ShowOnline;

        public Avatar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(34, 34);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (SolidBrush b = new SolidBrush(CircleColor))
            {
                g.FillEllipse(b, r);
            }
            Ui.DrawTextCenter(g, Initials, Ui.Font(9f, FontStyle.Bold), TextColor, r);
            if (ShowOnline)
            {
                using (SolidBrush b = new SolidBrush(Ui.Surface))
                {
                    g.FillEllipse(b, Width - 11, Height - 11, 10, 10);
                }
                using (SolidBrush b = new SolidBrush(Ui.Green))
                {
                    g.FillEllipse(b, Width - 9, Height - 9, 6, 6);
                }
            }
        }
    }

    public class IconView : Control
    {
        public string IconName = "calendar";
        public Color IconColor = Ui.Accent;
        public float Weight = 1.8f;

        public IconView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(18, 18);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Icons.Draw(e.Graphics, IconName, new Rectangle(0, 0, Width, Height), IconColor, Weight);
        }
    }

    public class PillLabel : Control
    {
        public Color PillColor = Ui.Accent;
        public Color PillBack = Ui.AccentSoft;
        public bool Bold = true;

        public PillLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(8.5f);
            Height = 24;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Ui.FillRound(g, r, Height / 2, PillBack);
            Ui.DrawTextCenter(g, Text, Bold ? Ui.Font(Font.Size, FontStyle.Bold) : Font, PillColor, r);
        }
    }

    public class ProgressBarEx : Control
    {
        public double Value;
        public Color BarColor = Ui.Accent;

        public ProgressBarEx()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 7;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle track = new Rectangle(0, 0, Width, Height);
            Ui.FillRound(g, track, Height / 2, Color.FromArgb(238, 241, 247));
            int w = (int)Math.Round(Width * Math.Max(0, Math.Min(1, Value)));
            if (w > 2)
            {
                Ui.FillRound(g, new Rectangle(0, 0, w, Height), Height / 2, BarColor);
            }
        }
    }

    public class ColorBadge : Control
    {
        public Color BadgeColor = Ui.Accent;
        public int Radius = 13;

        public ColorBadge()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(48, 48);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Ui.FillRound(g, r, Radius, Ui.Soft(BadgeColor));
            int inset = Math.Max(7, Width / 4);
            Ui.FillRound(g, new Rectangle(inset, inset, Width - inset * 2, Height - inset * 2),
                Math.Max(4, Radius - 5), BadgeColor);
        }
    }

    public class BrandMark : Control
    {
        public BrandMark()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(36, 36);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Ui.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 10, Ui.Accent);
            Icons.Draw(g, "cap", new Rectangle(8, 8, Width - 16, Height - 16), Color.White, 1.8f);
        }
    }

    public class StatusBox : Control
    {
        public int TasksInProgress = 3;
        public string TimerText = "00:42:15";
        public bool Paused;
        public bool DatabaseConnected = true;

        public StatusBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9f);
            Height = 132;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Ui.FillRound(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, Ui.SurfaceAlt);

            int y = 16;
            using (SolidBrush b = new SolidBrush(DatabaseConnected ? Ui.Green : Ui.Red))
            {
                g.FillEllipse(b, 16, y + 6, 9, 9);
            }
            Ui.DrawText(g, DatabaseConnected ? "БД подключена" : "БД недоступна",
                Ui.Font(9f, FontStyle.Bold), DatabaseConnected ? Ui.Text : Ui.Red,
                new Rectangle(32, y, Width - 44, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            y += 36;
            Ui.DrawText(g, "Задач в работе", Ui.Font(8.5f), Ui.Muted,
                new Rectangle(16, y, Width - 60, 18),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, TasksInProgress.ToString(), Ui.Font(9f, FontStyle.Bold), Ui.Text,
                new Rectangle(Width - 48, y, 32, 18),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            y += 26;
            Icons.Draw(g, "clock", new Rectangle(16, y + 2, 14, 14),
                Paused ? Ui.Orange : Ui.Accent, 1.8f);
            Ui.DrawText(g, "Таймер", Ui.Font(8.5f), Ui.Muted,
                new Rectangle(36, y, Width - 60, 18),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, TimerText, Ui.Font(9f, FontStyle.Bold), Paused ? Ui.Orange : Ui.Text,
                new Rectangle(16, y + 18, Width - 32, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    public class Divider : Control
    {
        public Divider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            Height = 1;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                e.Graphics.DrawLine(p, 0, 0, Width, 0);
            }
        }
    }
}
