using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    /// <summary>Горизонтальные полосы «Время по предметам».</summary>
    public class StatsBars : Control
    {
        public List<SubjectStat> Stats = new List<SubjectStat>();
        public double ScaleFactor = 1.0;

        public StatsBars()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Stats == null || Stats.Count == 0)
            {
                Ui.DrawTextCenter(g, "Нет данных за период", Ui.Font(9f), Ui.Muted, ClientRectangle);
                return;
            }

            int max = 1;
            for (int i = 0; i < Stats.Count; i++)
            {
                if (Stats[i].ActualMinutes > max) max = Stats[i].ActualMinutes;
            }

            int rows = Math.Min(5, Stats.Count);
            int rowH = Math.Max(24, Height / Math.Max(1, rows));
            int nameW = 88;
            int valueW = 74;
            int barX = nameW + 10;
            int barW = Math.Max(40, Width - barX - valueW - 10);

            for (int i = 0; i < rows; i++)
            {
                SubjectStat st = Stats[i];
                int y = i * rowH;
                Color c = AppState.SubjectColor(st.SubjectId);
                Ui.DrawText(g, AppState.SubjectName(st.SubjectId), Ui.Font(9f, FontStyle.Bold), Ui.TextSoft,
                    new Rectangle(0, y, nameW, rowH),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                int trackY = y + rowH / 2 - 5;
                Ui.FillRound(g, new Rectangle(barX, trackY, barW, 10), 5, Color.FromArgb(239, 242, 248));
                double ratio = (double)st.ActualMinutes / max;
                int fill = (int)Math.Round(barW * Math.Max(0.02, Math.Min(1.0, ratio)));
                Ui.FillRound(g, new Rectangle(barX, trackY, fill, 10), 5, c);

                Ui.DrawText(g, Ui.Duration((int)Math.Round(st.ActualMinutes * ScaleFactor)), Ui.Font(9f), Ui.Text,
                    new Rectangle(barX + barW + 10, y, valueW, rowH),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }
    }

    /// <summary>«Светофор» знаний: цветные индикаторы по предметам.</summary>
    public class TrafficLights : Control
    {
        public List<SubjectStat> Stats = new List<SubjectStat>();

        public TrafficLights()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Stats == null || Stats.Count == 0) return;

            int n = Math.Min(8, Stats.Count);
            int perCol = (n + 1) / 2;
            int colW = Width / 2;
            int rowH = Math.Max(24, Height / Math.Max(1, perCol));

            for (int i = 0; i < n; i++)
            {
                int col = i / perCol;
                int row = i % perCol;
                int x = col * colW;
                int y = row * rowH;
                KnowledgeLevelItem k = AppState.GetKnowledge(Stats[i].SubjectId);
                string level = k == null ? "green" : k.Level;
                Color c = Ui.LevelColor(level);

                using (SolidBrush b = new SolidBrush(c))
                {
                    g.FillEllipse(b, x + 2, y + rowH / 2 - 5, 10, 10);
                }
                Ui.DrawText(g, AppState.SubjectName(Stats[i].SubjectId), Ui.Font(9.5f), Ui.Text,
                    new Rectangle(x + 20, y, colW - 28, rowH),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                Ui.DrawText(g, Ui.LevelLabel(level), Ui.Font(8.5f), c,
                    new Rectangle(x + colW - 78, y, 70, rowH),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }
    }

    /// <summary>Таблица «План / Факт» по предметам.</summary>
    public class PlanFactList : Control
    {
        public List<SubjectStat> Stats = new List<SubjectStat>();
        public double ScaleFactor = 1.0;

        public PlanFactList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Stats == null || Stats.Count == 0) return;

            List<SubjectStat> sorted = new List<SubjectStat>(Stats);
            sorted.Sort(delegate(SubjectStat a, SubjectStat b)
            {
                return b.PlannedMinutes.CompareTo(a.PlannedMinutes);
            });

            int rows = Math.Min(4, sorted.Count);
            int rowH = Math.Max(24, Height / Math.Max(1, rows));
            int nameW = 84;
            int planX = nameW + 4;
            int planW = 84;
            int factX = planX + planW + 4;
            int factW = 108;

            for (int i = 0; i < rows; i++)
            {
                SubjectStat st = sorted[i];
                int y = i * rowH;
                Ui.DrawText(g, AppState.SubjectName(st.SubjectId), Ui.Font(9f, FontStyle.Bold), Ui.TextSoft,
                    new Rectangle(0, y, nameW, rowH),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                Ui.DrawText(g, "план " + Ui.Duration((int)Math.Round(st.PlannedMinutes * ScaleFactor)),
                    Ui.Font(8.5f), Ui.Muted,
                    new Rectangle(planX, y, planW, rowH),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                Ui.DrawText(g, "факт " + Ui.Duration((int)Math.Round(st.ActualMinutes * ScaleFactor)),
                    Ui.Font(8.5f), Ui.Text,
                    new Rectangle(factX, y, factW, rowH),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                int delta = st.Percent - 100;
                Color c = delta >= 0 ? Ui.Green : (st.Ratio < 0.75 ? Ui.Red : Ui.Orange);
                string sign = delta >= 0 ? "+" : "−";
                string text = sign + Math.Abs(delta) + "%";
                Rectangle pr = new Rectangle(factX + factW + 4, y, Math.Max(40, Width - factX - factW - 4), rowH);
                Ui.DrawText(g, text, Ui.Font(9f, FontStyle.Bold), c, pr,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                if (st.Ratio < 0.75)
                {
                    Icons.Draw(g, "warning", new Rectangle(pr.X + 44, y + rowH / 2 - 6, 12, 12), Ui.Red, 1.8f);
                }
            }
        }
    }

    /// <summary>Проблемные предметы — предупреждения.</summary>
    public class ProblemsList : Control
    {
        public List<string> Problems = new List<string>();

        public ProblemsList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Problems == null || Problems.Count == 0) return;
            int rows = Math.Min(3, Problems.Count);
            int rowH = Math.Max(26, Height / Math.Max(1, rows));
            for (int i = 0; i < rows; i++)
            {
                int y = i * rowH;
                bool good = Problems[i].StartsWith("Проблемных", StringComparison.Ordinal);
                Icons.Draw(g, good ? "check" : "warning",
                    new Rectangle(0, y + rowH / 2 - 7, 14, 14), good ? Ui.Green : Ui.Orange, 1.9f);
                Ui.DrawText(g, Problems[i], Ui.Font(9f), good ? Ui.Green : Ui.TextSoft,
                    new Rectangle(22, y, Width - 22, rowH),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }

    /// <summary>Карта активности с легендой.</summary>
    public class ActivityMap : Control
    {
        public List<ActivityCell> Cells = new List<ActivityCell>();
        public int Columns = 7;

        public ActivityMap()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(8.5f);
        }

        private static Color IntensityColor(int value)
        {
            if (value <= 0) return Color.FromArgb(240, 243, 248);
            double t = Math.Min(1.0, value / 4.0);
            return Ui.Mix(Ui.AccentSoft, Ui.Accent, 0.25 + t * 0.75);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Cells == null || Cells.Count == 0) return;

            bool week = Cells.Count <= 7;
            int cols = Math.Max(1, Math.Min(Columns, Cells.Count));
            int rows = (Cells.Count + cols - 1) / cols;
            int legendH = 26;
            int labelH = week ? 20 : 0;
            int gap = week ? 8 : 4;
            int cellH = Math.Max(14, (Height - legendH - labelH - (rows - 1) * gap) / Math.Max(1, rows));
            int cellW = Math.Max(12, (Width - (cols - 1) * gap) / cols);

            for (int i = 0; i < Cells.Count; i++)
            {
                int col = i % cols;
                int row = i / cols;
                int x = col * (cellW + gap);
                int y = labelH + row * (cellH + gap);
                ActivityCell cell = Cells[i];
                Rectangle r = new Rectangle(x, y, cellW, cellH);
                Ui.FillRound(g, r, week ? 8 : 5, IntensityColor(cell.Intensity));

                if (week)
                {
                    Ui.DrawTextCenter(g, cell.Label, Ui.Font(8.5f, FontStyle.Bold), Ui.TextSoft,
                        new Rectangle(x, 0, cellW, labelH));
                }
                else if (cellH >= 20)
                {
                    Ui.DrawTextCenter(g, cell.Date.Day.ToString(), Ui.Font(7.5f),
                        cell.Intensity >= 3 ? Color.White : Ui.Muted, r);
                }
            }

            int ly = Height - legendH + 4;
            Ui.DrawText(g, "Реже", Ui.Font(8.5f, FontStyle.Bold), Ui.TextSoft,
                new Rectangle(0, ly, 40, legendH - 6),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            for (int i = 0; i < 5; i++)
            {
                int d = 13;
                Rectangle dot = new Rectangle(46 + i * (d + 7), ly + (legendH - 6 - d) / 2, d, d);
                using (SolidBrush b = new SolidBrush(IntensityColor(i)))
                {
                    g.FillEllipse(b, dot);
                }
                if (i == 0)
                {
                    using (Pen p = new Pen(Ui.Border, 1f))
                    {
                        g.DrawEllipse(p, dot);
                    }
                }
            }
            Ui.DrawText(g, "Чаще", Ui.Font(8.5f, FontStyle.Bold), Ui.TextSoft,
                new Rectangle(46 + 5 * 20 + 2, ly, 50, legendH - 6),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>Итоговая строка отчёта по паузам.</summary>
    public class PauseSummary : Control
    {
        public Dictionary<string, int> Data = new Dictionary<string, int>();
        public double ScaleFactor = 1.0;

        public PauseSummary()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Ui.Font(9f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = 18;
            Ui.DrawText(g, "Отчёт по паузам:", Ui.Font(9.5f, FontStyle.Bold), Ui.Text,
                new Rectangle(x, 0, 150, Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            x += 148;

            string[] order = new string[] { "phone", "called", "break", "other" };
            Color[] colors = new Color[] { Ui.Accent, Ui.Orange, Ui.Green, Ui.Purple };
            for (int i = 0; i < order.Length; i++)
            {
                int minutes;
                if (!Data.TryGetValue(order[i], out minutes)) minutes = 0;
                minutes = (int)Math.Round(minutes * ScaleFactor);
                using (SolidBrush b = new SolidBrush(colors[i]))
                {
                    g.FillEllipse(b, x, Height / 2 - 4, 8, 8);
                }
                string text = Ui.PauseReasonLabel(order[i]).ToLowerInvariant() + " " + minutes + " мин";
                int w = Ui.MeasureText(text, Font, 180) + 4;
                Ui.DrawText(g, text, Font, Ui.TextSoft, new Rectangle(x + 14, 0, w, Height),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                x += 20 + w;
                if (i < order.Length - 1)
                {
                    Ui.DrawText(g, "·", Font, Ui.Muted, new Rectangle(x, 0, 14, Height),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    x += 16;
                }
            }
        }
    }
}
