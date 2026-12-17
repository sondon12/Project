using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudyOrganizer
{
    /// <summary>Единая палитра, шрифты и графические помощники прототипа.</summary>
    public static class Ui
    {
        public static Color Bg = Color.FromArgb(245, 247, 251);
        public static Color Surface = Color.White;
        public static Color SurfaceAlt = Color.FromArgb(249, 250, 253);
        public static Color Border = Color.FromArgb(228, 232, 241);
        public static Color BorderStrong = Color.FromArgb(211, 218, 231);
        public static Color Text = Color.FromArgb(30, 36, 48);
        public static Color TextSoft = Color.FromArgb(84, 94, 112);
        public static Color Muted = Color.FromArgb(138, 147, 166);
        public static Color Accent = Color.FromArgb(61, 111, 229);
        public static Color AccentSoft = Color.FromArgb(237, 243, 255);
        public static Color Green = Color.FromArgb(31, 169, 113);
        public static Color GreenSoft = Color.FromArgb(232, 247, 240);
        public static Color Orange = Color.FromArgb(227, 148, 52);
        public static Color OrangeSoft = Color.FromArgb(253, 243, 228);
        public static Color Red = Color.FromArgb(217, 83, 79);
        public static Color RedSoft = Color.FromArgb(253, 236, 236);
        public static Color Purple = Color.FromArgb(122, 90, 248);
        public static Color PurpleSoft = Color.FromArgb(243, 240, 255);
        public static Color Teal = Color.FromArgb(23, 162, 184);
        public static Color Pink = Color.FromArgb(224, 92, 138);

        public const int Radius = 12;

        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();
        private static readonly object FontLock = new object();

        public static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

        public static Font Font(float size)
        {
            return Font(size, FontStyle.Regular);
        }

        public static Font Font(float size, FontStyle style)
        {
            string key = size.ToString(CultureInfo.InvariantCulture) + "|" + (int)style;
            lock (FontLock)
            {
                Font f;
                if (FontCache.TryGetValue(key, out f))
                {
                    return f;
                }
                f = new Font("Segoe UI", size, style, GraphicsUnit.Point);
                FontCache[key] = f;
                return f;
            }
        }

        public static Color Mix(Color a, Color b, double amountB)
        {
            int r = (int)(a.R + (b.R - a.R) * amountB);
            int g = (int)(a.G + (b.G - a.G) * amountB);
            int bl = (int)(a.B + (b.B - a.B) * amountB);
            return Color.FromArgb(r, g, bl);
        }

        public static Color Alpha(Color c, int alpha)
        {
            return Color.FromArgb(alpha, c);
        }

        public static Color Soft(Color c)
        {
            return Mix(c, Color.White, 0.88);
        }

        public static Color Darken(Color c, double amount)
        {
            return Mix(c, Color.Black, amount);
        }

        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            return RoundRect(new RectangleF(r.X, r.Y, r.Width, r.Height), radius);
        }

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float max = Math.Min(r.Width, r.Height) / 2f;
            if (radius > max) radius = max;
            if (radius < 0) radius = 0;
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            if (radius <= 0.5f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRound(Graphics g, Rectangle r, int radius, Color fill)
        {
            using (GraphicsPath p = RoundRect(r, radius))
            using (SolidBrush b = new SolidBrush(fill))
            {
                g.FillPath(b, p);
            }
        }

        public static void DrawRound(Graphics g, Rectangle r, int radius, Color fill, Color border)
        {
            using (GraphicsPath p = RoundRect(r, radius))
            {
                using (SolidBrush b = new SolidBrush(fill))
                {
                    g.FillPath(b, p);
                }
                if (border != Color.Transparent)
                {
                    using (Pen pen = new Pen(border, 1f))
                    {
                        g.DrawPath(pen, p);
                    }
                }
            }
        }

        public static void DrawRound(Graphics g, Rectangle r, int radius, Color fill, Color border, float borderWidth)
        {
            using (GraphicsPath p = RoundRect(r, radius))
            {
                using (SolidBrush b = new SolidBrush(fill))
                {
                    g.FillPath(b, p);
                }
                if (border != Color.Transparent && borderWidth > 0)
                {
                    using (Pen pen = new Pen(border, borderWidth))
                    {
                        g.DrawPath(pen, p);
                    }
                }
            }
        }

        public static void DrawText(Graphics g, string text, Font font, Color color, Rectangle rect, TextFormatFlags flags)
        {
            TextRenderer.DrawText(g, text, font, rect, color, flags | TextFormatFlags.NoPrefix);
        }

        public static void DrawText(Graphics g, string text, Font font, Color color, int x, int y, int w, int h)
        {
            DrawText(g, text, font, color, new Rectangle(x, y, w, h),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        public static void DrawTextCenter(Graphics g, string text, Font font, Color color, Rectangle rect)
        {
            DrawText(g, text, font, color, rect,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        public static void DrawTextWrap(Graphics g, string text, Font font, Color color, Rectangle rect)
        {
            DrawText(g, text, font, color, rect,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }

        public static int MeasureText(string text, Font font, int maxWidth)
        {
            return TextRenderer.MeasureText(text, font, new Size(maxWidth, 2000), TextFormatFlags.NoPrefix).Width;
        }

        public static string ShortDate(DateTime d)
        {
            return d.ToString("dd.MM.yyyy", Ru);
        }

        public static string ShortDateNoYear(DateTime d)
        {
            return d.ToString("dd.MM", Ru);
        }

        public static string Time(TimeSpan t)
        {
            return string.Format("{0:00}:{1:00}", (int)t.TotalHours, t.Minutes);
        }

        public static string Time(DateTime t)
        {
            return t.ToString("HH:mm", Ru);
        }

        public static string Duration(int minutes)
        {
            if (minutes < 60) return minutes + " мин";
            int h = minutes / 60;
            int m = minutes % 60;
            if (m == 0) return h + " ч";
            return h + " ч " + m + " мин";
        }

        public static string Duration(TimeSpan span)
        {
            int minutes = (int)Math.Round(span.TotalMinutes);
            return Duration(minutes);
        }

        public static string DayShort(DayOfWeek d)
        {
            switch (d)
            {
                case DayOfWeek.Monday: return "Пн";
                case DayOfWeek.Tuesday: return "Вт";
                case DayOfWeek.Wednesday: return "Ср";
                case DayOfWeek.Thursday: return "Чт";
                case DayOfWeek.Friday: return "Пт";
                case DayOfWeek.Saturday: return "Сб";
                default: return "Вс";
            }
        }

        public static string DayFull(DayOfWeek d)
        {
            switch (d)
            {
                case DayOfWeek.Monday: return "Понедельник";
                case DayOfWeek.Tuesday: return "Вторник";
                case DayOfWeek.Wednesday: return "Среда";
                case DayOfWeek.Thursday: return "Четверг";
                case DayOfWeek.Friday: return "Пятница";
                case DayOfWeek.Saturday: return "Суббота";
                default: return "Воскресенье";
            }
        }

        public static string Plural(int n, string one, string few, string many)
        {
            int mod10 = n % 10;
            int mod100 = n % 100;
            if (mod10 == 1 && mod100 != 11) return one;
            if (mod10 >= 2 && mod10 <= 4 && (mod100 < 10 || mod100 >= 20)) return few;
            return many;
        }

        public static string Timer(int totalSeconds)
        {
            if (totalSeconds < 0) totalSeconds = 0;
            int h = totalSeconds / 3600;
            int m = (totalSeconds % 3600) / 60;
            int s = totalSeconds % 60;
            return string.Format("{0:00}:{1:00}:{2:00}", h, m, s);
        }

        public static void EnableDoubleBuffer(Control c)
        {
            Type t = typeof(Control);
            System.Reflection.PropertyInfo pi = t.GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(c, true, null);
        }

        public static void SetCue(TextBox box, string cue)
        {
            if (box == null || box.IsHandleCreated == false)
            {
                return;
            }
            SendMessage(box.Handle, 0x1501, (IntPtr)1, cue);
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static string WeekTypeLabel(string weekType)
        {
            if (weekType == "odd") return "нечётная";
            if (weekType == "even") return "чётная";
            return "каждая";
        }

        public static string LessonTypeLabel(string type)
        {
            switch (type)
            {
                case "lecture": return "лекция";
                case "seminar": return "практика";
                case "lab": return "лабораторная";
                case "exam": return "экзамен";
                case "lesson": return "урок";
                case "extra": return "кружок";
                default: return type;
            }
        }

        public static string PriorityLabel(string p)
        {
            if (p == "high") return "Высокий";
            if (p == "medium") return "Средний";
            return "Низкий";
        }

        public static string StatusLabel(string s)
        {
            switch (s)
            {
                case "new": return "Новый";
                case "in_progress": return "В работе";
                case "done": return "Завершено";
                case "cancelled": return "Отменено";
                default: return s;
            }
        }

        public static Color PriorityColor(string p)
        {
            if (p == "high") return Red;
            if (p == "medium") return Orange;
            return Color.FromArgb(104, 132, 180);
        }

        public static Color StatusColor(string s)
        {
            switch (s)
            {
                case "new": return Color.FromArgb(104, 132, 180);
                case "in_progress": return Accent;
                case "done": return Green;
                case "cancelled": return Muted;
                default: return Muted;
            }
        }

        public static Color LevelColor(string level)
        {
            if (level == "red") return Red;
            if (level == "yellow") return Color.FromArgb(232, 176, 42);
            return Green;
        }

        public static string LevelLabel(string level)
        {
            if (level == "red") return "Красный";
            if (level == "yellow") return "Жёлтый";
            return "Зелёный";
        }

        public static string PauseReasonLabel(string reason)
        {
            switch (reason)
            {
                case "phone": return "Телефон";
                case "called": return "Позвонили";
                case "break": return "Перерыв";
                default: return "Другое";
            }
        }

        public static void StyleMenu(ContextMenuStrip menu)
        {
            menu.Renderer = new UiMenuRenderer();
            menu.BackColor = Color.White;
            menu.Font = Font(9.5f);
            menu.ShowImageMargin = false;
            menu.ShowCheckMargin = true;
            menu.Padding = new Padding(6);
            menu.DropShadowEnabled = true;
        }

        public static void StyleForm(Form f)
        {
            f.Font = Font(9.5f);
            f.BackColor = Bg;
            f.ForeColor = Text;
            f.AutoScaleMode = AutoScaleMode.None;
        }
    }
}
