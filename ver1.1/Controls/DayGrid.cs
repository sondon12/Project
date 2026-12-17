using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class DayGrid : Control
    {
        public DateTime Date = AppState.DemoToday;
        public bool OddParity = true;
        public bool IncludeExtra = true;
        public TimeSpan DayStart = new TimeSpan(8, 0, 0);
        public TimeSpan DayEnd = new TimeSpan(20, 0, 0);
        public int? SelectedLessonId;

        public event Action<Lesson> LessonActivated;
        public event Action<TimeWindow> WindowActivated;
        public event Action SelectionChanged;

        private const int TimeCol = 84;
        private const int HeaderH = 46;
        private const int HourH = 52;
        private const int ScrollBarW = 8;

        private int _scroll;
        private Lesson _hoverLesson;
        private TimeWindow _hoverWindow;

        public DayGrid()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Font = Ui.Font(9f);
        }

        public DayLayout DayLayoutData
        {
            get { return AppState.BuildDayLayout(Date, OddParity, IncludeExtra, DayStart, DayEnd); }
        }

        private int GridHeight
        {
            get { return (int)Math.Round((DayEnd - DayStart).TotalHours * HourH); }
        }

        private int ViewHeight
        {
            get { return Math.Max(0, Height - HeaderH); }
        }

        private int MaxScroll
        {
            get { return Math.Max(0, GridHeight - ViewHeight); }
        }

        private Rectangle LessonRect(Lesson l)
        {
            int y = HeaderH + (int)Math.Round((l.Start.TotalHours - DayStart.TotalHours) * HourH) - _scroll + 3;
            int h = (int)Math.Round(l.DurationMinutes / 60.0 * HourH) - 6;
            if (h < 34) h = 34;
            return new Rectangle(TimeCol + 10, y, Width - TimeCol - 10 - ScrollBarW - 12, h);
        }

        private Rectangle WindowRect(TimeWindow w)
        {
            int y = HeaderH + (int)Math.Round((w.From.TotalHours - DayStart.TotalHours) * HourH) - _scroll + 3;
            int h = (int)Math.Round(w.Minutes / 60.0 * HourH) - 6;
            if (h < 24) h = 24;
            return new Rectangle(TimeCol + 10, y, Width - TimeCol - 10 - ScrollBarW - 12, h);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            _scroll = Math.Min(_scroll, MaxScroll);
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (MaxScroll <= 0) return;
            _scroll -= Math.Sign(e.Delta) * 52;
            if (_scroll < 0) _scroll = 0;
            if (_scroll > MaxScroll) _scroll = MaxScroll;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            DayLayout layout = DayLayoutData;
            Lesson hl = null;
            TimeWindow hw = null;
            for (int i = 0; i < layout.Lessons.Count; i++)
            {
                if (LessonRect(layout.Lessons[i]).Contains(e.Location)) { hl = layout.Lessons[i]; break; }
            }
            if (hl == null)
            {
                for (int i = 0; i < layout.Windows.Count; i++)
                {
                    if (WindowRect(layout.Windows[i]).Contains(e.Location)) { hw = layout.Windows[i]; break; }
                }
            }
            if (hl != _hoverLesson || hw != _hoverWindow)
            {
                _hoverLesson = hl;
                _hoverWindow = hw;
                Cursor = (hl != null || hw != null) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverLesson = null;
            _hoverWindow = null;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            DayLayout layout = DayLayoutData;
            int? newId = null;
            for (int i = 0; i < layout.Lessons.Count; i++)
            {
                if (LessonRect(layout.Lessons[i]).Contains(e.Location)) { newId = layout.Lessons[i].Id; break; }
            }
            if (SelectedLessonId != newId)
            {
                SelectedLessonId = newId;
                Invalidate();
                if (SelectionChanged != null) SelectionChanged();
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button != MouseButtons.Left) return;
            DayLayout layout = DayLayoutData;
            for (int i = 0; i < layout.Lessons.Count; i++)
            {
                if (LessonRect(layout.Lessons[i]).Contains(e.Location))
                {
                    if (LessonActivated != null) LessonActivated(layout.Lessons[i]);
                    return;
                }
            }
            for (int i = 0; i < layout.Windows.Count; i++)
            {
                if (WindowRect(layout.Windows[i]).Contains(e.Location))
                {
                    if (WindowActivated != null) WindowActivated(layout.Windows[i]);
                    return;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using (SolidBrush b = new SolidBrush(Ui.SurfaceAlt))
            {
                g.FillRectangle(b, 0, 0, Width, HeaderH);
            }
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 0, HeaderH - 1, Width, HeaderH - 1);
                g.DrawLine(p, TimeCol - 1, 0, TimeCol - 1, HeaderH);
            }
            Ui.DrawText(g, "Время", Ui.Font(8.5f, FontStyle.Bold), Ui.Muted,
                new Rectangle(0, 0, TimeCol - 14, HeaderH),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            Ui.DrawTextCenter(g, "Занятие", Ui.Font(8.5f, FontStyle.Bold), Ui.Muted,
                new Rectangle(TimeCol, 0, Width - TimeCol, HeaderH));

            Rectangle clip = new Rectangle(0, HeaderH, Width, ViewHeight);
            GraphicsState state = g.Save();
            g.SetClip(clip);

            for (int h = (int)DayStart.TotalHours; h <= (int)DayEnd.TotalHours; h++)
            {
                int y = HeaderH + (h - (int)DayStart.TotalHours) * HourH - _scroll;
                if (y < HeaderH - 2 || y > Height + 2) continue;
                using (Pen p = new Pen(Color.FromArgb(241, 243, 248), 1f))
                {
                    g.DrawLine(p, TimeCol, y, Width - ScrollBarW, y);
                }
                if (h < DayEnd.TotalHours)
                {
                    Ui.DrawText(g, string.Format("{0:00}:00", h), Ui.Font(8.5f), Ui.Muted,
                        new Rectangle(0, y - 8, TimeCol - 14, 16),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, TimeCol, HeaderH, TimeCol, HeaderH + GridHeight);
            }

            DayLayout layout = DayLayoutData;
            for (int i = 0; i < layout.Windows.Count; i++)
            {
                DrawWindow(g, layout.Windows[i]);
            }
            for (int i = 0; i < layout.Lessons.Count; i++)
            {
                DrawLesson(g, layout.Lessons[i]);
            }

            if (Date.Date == AppState.DemoToday.Date)
            {
                double hours = AppState.DemoNow.TimeOfDay.TotalHours;
                if (hours >= DayStart.TotalHours && hours <= DayEnd.TotalHours)
                {
                    int y = HeaderH + (int)((hours - DayStart.TotalHours) * HourH) - _scroll;
                    using (Pen p = new Pen(Ui.Red, 1.6f))
                    {
                        g.DrawLine(p, TimeCol + 6, y, Width - ScrollBarW - 8, y);
                    }
                    using (SolidBrush b = new SolidBrush(Ui.Red))
                    {
                        g.FillEllipse(b, TimeCol + 3, y - 3, 6, 6);
                    }
                    Ui.FillRound(g, new Rectangle(Width - ScrollBarW - 66, y - 10, 52, 18), 8, Ui.Red);
                    Ui.DrawTextCenter(g, "сейчас", Ui.Font(7.5f, FontStyle.Bold), Color.White,
                        new Rectangle(Width - ScrollBarW - 66, y - 10, 52, 18));
                }
            }

            g.Restore(state);

            if (MaxScroll > 0)
            {
                int trackTop = HeaderH + 6;
                int trackH = ViewHeight - 12;
                int thumbH = Math.Max(34, (int)((double)ViewHeight / GridHeight * trackH));
                int thumbY = trackTop + (int)((double)_scroll / MaxScroll * (trackH - thumbH));
                Ui.FillRound(g, new Rectangle(Width - 6, trackTop, 3, trackH), 2, Color.FromArgb(238, 241, 247));
                Ui.FillRound(g, new Rectangle(Width - 7, thumbY, 5, thumbH), 2, Color.FromArgb(198, 207, 223));
            }
        }

        private void DrawWindow(Graphics g, TimeWindow w)
        {
            Rectangle r = WindowRect(w);
            if (r.Bottom < HeaderH || r.Y > Height) return;
            bool hover = _hoverWindow != null && _hoverWindow.From == w.From && _hoverWindow.To == w.To;
            using (SolidBrush b = new SolidBrush(hover ? Color.FromArgb(245, 248, 253) : Color.FromArgb(251, 252, 254)))
            {
                g.FillRectangle(b, r);
            }
            using (Pen p = new Pen(hover ? Ui.BorderStrong : Color.FromArgb(206, 214, 228), 1.2f))
            {
                p.DashStyle = DashStyle.Dash;
                p.DashPattern = new float[] { 4f, 4f };
                g.DrawRectangle(p, r);
            }
            string text = "Свободно · " + Ui.Duration(w.Minutes);
            Ui.DrawTextCenter(g, text, Ui.Font(8.5f), Ui.Muted, r);
        }

        private void DrawLesson(Graphics g, Lesson l)
        {
            Rectangle r = LessonRect(l);
            if (r.Bottom < HeaderH || r.Y > Height) return;
            Subject s = AppState.GetSubject(l.SubjectId);
            Color color = s != null ? s.Color : Ui.Accent;
            bool selected = SelectedLessonId.HasValue && SelectedLessonId.Value == l.Id;
            bool hover = _hoverLesson != null && _hoverLesson.Id == l.Id;
            Color soft = Ui.Soft(color);
            if (hover) soft = Ui.Mix(soft, color, 0.10);

            Ui.FillRound(g, r, 8, soft);
            using (GraphicsPath bar = Ui.RoundRect(new Rectangle(r.X, r.Y, 4, r.Height), 2))
            using (SolidBrush b = new SolidBrush(color))
            {
                g.FillPath(b, bar);
            }
            if (selected)
            {
                using (Pen p = new Pen(color, 1.8f))
                using (GraphicsPath path = Ui.RoundRect(r, 8))
                {
                    g.DrawPath(p, path);
                }
            }

            int left = r.X + 16;
            int rightW = 190;
            int leftW = r.Width - rightW - 26;
            if (leftW < 150) leftW = r.Width - 26;

            string title = (s != null ? s.Name : "Занятие") + " · " + Ui.LessonTypeLabel(l.LessonType);
            Ui.DrawText(g, title, Ui.Font(9.5f, FontStyle.Bold), Ui.Darken(color, 0.38),
                new Rectangle(left, r.Y + 9, leftW, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            string sub = (string.IsNullOrEmpty(l.Room) ? "" : "ауд. " + l.Room) +
                (string.IsNullOrEmpty(l.Teacher) ? "" : (string.IsNullOrEmpty(l.Room) ? "" : " · ") + l.Teacher);
            if (r.Height >= 54)
            {
                Ui.DrawText(g, sub, Ui.Font(8.5f), Ui.Mix(color, Ui.Text, 0.30),
                    new Rectangle(left, r.Y + 29, leftW, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if (r.Width > 380)
            {
                Ui.DrawText(g, Ui.Time(l.Start) + "–" + Ui.Time(l.End) + "  (" + l.DurationMinutes + " мин)",
                    Ui.Font(8.5f, FontStyle.Bold), Ui.Mix(color, Ui.Text, 0.28),
                    new Rectangle(r.Right - rightW - 12, r.Y + 9, rightW, 20),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                if (r.Height >= 54)
                {
                    Ui.DrawText(g, l.Teacher, Ui.Font(8.5f), Ui.Mix(color, Ui.Text, 0.35),
                        new Rectangle(r.Right - rightW - 12, r.Y + 29, rightW, 18),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }
}
