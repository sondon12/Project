using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class WeekGrid : Control
    {
        public DateTime WeekStart = AppState.InitialWeekStart;
        public bool OddParity = true;
        public int? FilterSubjectId;
        public string FilterType = "all";
        public string Search = "";
        public int? SelectedLessonId;

        public event Action<LessonOccurrence> LessonActivated;
        public event Action SelectionChanged;
        public event Action<DateTime, TimeSpan> SlotActivated;
        public event Action<DateTime> DayActivated;

        private const int TimeCol = 74;
        private const int HeaderH = 54;
        private const int HourH = 46;
        private const int StartHour = 8;
        private const int EndHour = 20;
        private const int ScrollBarW = 8;

        private int _scroll;
        private LessonOccurrence _hover;
        private bool _headerHover;

        public WeekGrid()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Font = Ui.Font(9f);
        }

        private int GridHeight
        {
            get { return (EndHour - StartHour) * HourH; }
        }

        private int ViewHeight
        {
            get { return Math.Max(0, Height - HeaderH); }
        }

        private int MaxScroll
        {
            get { return Math.Max(0, GridHeight - ViewHeight); }
        }

        private int ColWidth
        {
            get { return Math.Max(40, (Width - TimeCol - ScrollBarW - 2) / 7); }
        }

        private List<LessonOccurrence> Occurrences()
        {
            return AppState.GetWeekLessons(WeekStart, OddParity, FilterSubjectId, FilterType, Search);
        }

        private Rectangle LessonRect(LessonOccurrence o)
        {
            int day = (o.Date.Date - WeekStart.Date).Days;
            int x = TimeCol + day * ColWidth + 4;
            int y = HeaderH + (int)Math.Round((o.Lesson.Start.TotalHours - StartHour) * HourH) - _scroll + 3;
            int h = (int)Math.Round(o.Lesson.DurationMinutes / 60.0 * HourH) - 6;
            if (h < 26) h = 26;
            return new Rectangle(x, y, ColWidth - 8, h);
        }

        private Rectangle DayHeaderRect(int day)
        {
            return new Rectangle(TimeCol + day * ColWidth, 0, ColWidth, HeaderH);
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
            _scroll -= Math.Sign(e.Delta) * 54;
            if (_scroll < 0) _scroll = 0;
            if (_scroll > MaxScroll) _scroll = MaxScroll;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            LessonOccurrence hit = HitTest(e.Location);
            bool header = e.Y < HeaderH && e.X >= TimeCol && e.X < TimeCol + 7 * ColWidth;
            if (hit != _hover || header != _headerHover)
            {
                _hover = hit;
                _headerHover = header;
                Cursor = (hit != null || header) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = null;
            _headerHover = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            LessonOccurrence hit = HitTest(e.Location);
            int? newId = hit == null ? (int?)null : (int?)hit.Lesson.Id;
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
            if (e.Y < HeaderH)
            {
                int day = (e.X - TimeCol) / ColWidth;
                if (day >= 0 && day < 7 && DayActivated != null)
                {
                    DayActivated(WeekStart.AddDays(day));
                }
                return;
            }
            LessonOccurrence hit = HitTest(e.Location);
            if (hit != null)
            {
                if (LessonActivated != null) LessonActivated(hit);
                return;
            }
            int d = (e.X - TimeCol) / ColWidth;
            if (d < 0 || d >= 7) return;
            double hours = StartHour + (e.Y - HeaderH + _scroll) / (double)HourH;
            int half = (int)Math.Round(hours * 2) / 2;
            if (half < StartHour) half = StartHour;
            if (half > EndHour - 1) half = EndHour - 1;
            if (SlotActivated != null) SlotActivated(WeekStart.AddDays(d), TimeSpan.FromHours(half));
        }

        private LessonOccurrence HitTest(Point p)
        {
            if (p.Y < HeaderH) return null;
            List<LessonOccurrence> list = Occurrences();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (LessonRect(list[i]).Contains(p)) return list[i];
            }
            return null;
        }

        public LessonOccurrence SelectedOccurrence
        {
            get
            {
                if (!SelectedLessonId.HasValue) return null;
                List<LessonOccurrence> list = Occurrences();
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Lesson.Id == SelectedLessonId.Value) return list[i];
                }
                return null;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int colW = ColWidth;
            int gridW = colW * 7;

            // Шапка с днями
            using (SolidBrush hb = new SolidBrush(Ui.SurfaceAlt))
            {
                g.FillRectangle(hb, 0, 0, Width, HeaderH);
            }
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 0, HeaderH - 1, Width, HeaderH - 1);
                g.DrawLine(p, TimeCol - 1, 0, TimeCol - 1, HeaderH);
            }
            Ui.DrawText(g, "Время", Ui.Font(8.5f, FontStyle.Bold), Ui.Muted,
                new Rectangle(0, 0, TimeCol - 14, HeaderH),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            for (int d = 0; d < 7; d++)
            {
                DateTime date = WeekStart.AddDays(d);
                Rectangle hr = DayHeaderRect(d);
                bool today = date.Date == AppState.DemoToday.Date;
                if (today)
                {
                    Ui.FillRound(g, new Rectangle(hr.X + 3, 6, hr.Width - 6, HeaderH - 13), 8, Ui.AccentSoft);
                }
                Color dayColor = today ? Ui.Accent : (d >= 5 ? Ui.Muted : Ui.TextSoft);
                Ui.DrawTextCenter(g, Ui.DayShort(date.DayOfWeek), Ui.Font(8.5f, FontStyle.Bold),
                    dayColor, new Rectangle(hr.X, 8, hr.Width, 16));
                Ui.DrawTextCenter(g, date.ToString("dd", Ui.Ru), Ui.Font(12f, FontStyle.Bold),
                    today ? Ui.Accent : Ui.Text, new Rectangle(hr.X, 22, hr.Width, 24));
                if (d < 6)
                {
                    using (Pen p = new Pen(Ui.Border, 1f))
                    {
                        g.DrawLine(p, hr.Right, 10, hr.Right, HeaderH - 10);
                    }
                }
            }

            // Сетка
            Rectangle clip = new Rectangle(0, HeaderH, Width, ViewHeight);
            GraphicsState state = g.Save();
            g.SetClip(clip);

            for (int d = 0; d < 7; d++)
            {
                if (d >= 5)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(251, 252, 254)))
                    {
                        g.FillRectangle(b, TimeCol + d * colW, HeaderH, colW, ViewHeight);
                    }
                }
            }

            for (int h = StartHour; h <= EndHour; h++)
            {
                int y = HeaderH + (h - StartHour) * HourH - _scroll;
                if (y < HeaderH - 2 || y > Height + 2) continue;
                using (Pen p = new Pen(h == StartHour ? Ui.Border : Color.FromArgb(241, 243, 248), 1f))
                {
                    g.DrawLine(p, TimeCol, y, TimeCol + gridW, y);
                }
                if (h < EndHour)
                {
                    Ui.DrawText(g, string.Format("{0:00}:00", h), Ui.Font(8.5f), Ui.Muted,
                        new Rectangle(0, y - 8, TimeCol - 14, 16),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }
            for (int d = 0; d <= 7; d++)
            {
                int x = TimeCol + d * colW;
                using (Pen p = new Pen(d == 0 ? Ui.Border : Color.FromArgb(238, 241, 247), 1f))
                {
                    g.DrawLine(p, x, HeaderH, x, HeaderH + GridHeight);
                }
            }

            List<LessonOccurrence> list = Occurrences();
            for (int i = 0; i < list.Count; i++)
            {
                DrawLesson(g, list[i]);
            }

            // Линия текущего времени
            if (AppState.DemoToday.Date >= WeekStart.Date && AppState.DemoToday.Date < WeekStart.Date.AddDays(7))
            {
                int day = (AppState.DemoToday.Date - WeekStart.Date).Days;
                double hours = AppState.DemoNow.TimeOfDay.TotalHours;
                if (hours >= StartHour && hours <= EndHour)
                {
                    int y = HeaderH + (int)((hours - StartHour) * HourH) - _scroll;
                    int x1 = TimeCol + day * colW + 3;
                    int x2 = TimeCol + (day + 1) * colW - 3;
                    using (Pen p = new Pen(Ui.Red, 1.6f))
                    {
                        g.DrawLine(p, x1, y, x2, y);
                    }
                    using (SolidBrush b = new SolidBrush(Ui.Red))
                    {
                        g.FillEllipse(b, x1 - 3, y - 3, 6, 6);
                    }
                }
            }

            if (list.Count == 0)
            {
                Rectangle empty = new Rectangle(TimeCol, HeaderH + 40, gridW, 60);
                Ui.DrawTextCenter(g, "На эту неделю занятий нет", Ui.Font(10f), Ui.Muted, empty);
            }

            g.Restore(state);

            // Скроллбар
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

        private void DrawLesson(Graphics g, LessonOccurrence o)
        {
            Rectangle r = LessonRect(o);
            if (r.Bottom < HeaderH || r.Y > Height) return;
            if (r.Height < 20) return;
            Subject subject = AppState.GetSubject(o.Lesson.SubjectId);
            Color color = subject != null ? subject.Color : Ui.Accent;
            Color soft = Ui.Soft(color);
            bool selected = SelectedLessonId.HasValue && SelectedLessonId.Value == o.Lesson.Id;
            bool hover = _hover != null && _hover.Lesson.Id == o.Lesson.Id;

            if (hover) soft = Ui.Mix(soft, color, 0.10);
            Ui.FillRound(g, r, 7, soft);
            using (GraphicsPath bar = Ui.RoundRect(new Rectangle(r.X, r.Y, 4, r.Height), 2))
            using (SolidBrush b = new SolidBrush(color))
            {
                g.FillPath(b, bar);
            }
            if (selected)
            {
                using (Pen p = new Pen(color, 1.7f))
                using (GraphicsPath path = Ui.RoundRect(r, 7))
                {
                    g.DrawPath(p, path);
                }
            }

            int tx = r.X + 11;
            int tw = r.Width - 17;
            int ty = r.Y + 6;
            string title = subject != null ? subject.ShortName : "Занятие";
            if (r.Height >= 58)
            {
                Ui.DrawText(g, title, Ui.Font(9f, FontStyle.Bold), Ui.Darken(color, 0.35),
                    new Rectangle(tx, ty, tw, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                ty += 17;
                string room = string.IsNullOrEmpty(o.Lesson.Room) ? "" : "ауд. " + o.Lesson.Room;
                Ui.DrawText(g, room, Ui.Font(8f), Ui.Mix(color, Ui.Text, 0.35),
                    new Rectangle(tx, ty, tw, 15),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                ty += 15;
                if (r.Height >= 60)
                {
                    Ui.DrawText(g, Ui.LessonTypeLabel(o.Lesson.LessonType), Ui.Font(8f), Ui.Mix(color, Ui.Text, 0.35),
                        new Rectangle(tx, ty, tw, 15),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
            else
            {
                Ui.DrawText(g, title, Ui.Font(8.5f, FontStyle.Bold), Ui.Darken(color, 0.35),
                    new Rectangle(tx, r.Y + 3, tw, r.Height - 6),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }
}
