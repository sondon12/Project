using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class TaskList : Control
    {
        public event Action SelectionChanged;
        public event Action<TaskItem> TaskDoubleClick;
        public event Action<TaskItem> TaskToggled;

        private List<TaskItem> _tasks = new List<TaskItem>();
        private int? _selectedId;
        private int _scroll;
        private TaskItem _hover;
        private bool _hoverCheck;
        private int _hoverRow = -1;

        private const int HeaderH = 44;
        private const int RowH = 64;
        private const int ScrollW = 8;

        public TaskList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Font = Ui.Font(9.5f);
        }

        public int? SelectedTaskId
        {
            get { return _selectedId; }
            set
            {
                if (_selectedId == value) return;
                _selectedId = value;
                Invalidate();
            }
        }

        public TaskItem SelectedTask
        {
            get
            {
                for (int i = 0; i < _tasks.Count; i++)
                {
                    if (_selectedId.HasValue && _tasks[i].Id == _selectedId.Value) return _tasks[i];
                }
                return null;
            }
        }

        public void SetTasks(List<TaskItem> tasks)
        {
            _tasks = tasks ?? new List<TaskItem>();
            _scroll = 0;
            bool found = false;
            if (_selectedId.HasValue)
            {
                for (int i = 0; i < _tasks.Count; i++)
                {
                    if (_tasks[i].Id == _selectedId.Value) { found = true; break; }
                }
            }
            if (!found)
            {
                _selectedId = _tasks.Count > 0 ? _tasks[0].Id : (int?)null;
            }
            Invalidate();
        }

        public void RefreshData()
        {
            Invalidate();
        }

        public void SelectTask(int id)
        {
            _selectedId = id;
            int idx = -1;
            for (int i = 0; i < _tasks.Count; i++) if (_tasks[i].Id == id) { idx = i; break; }
            if (idx >= 0)
            {
                int top = idx * RowH;
                if (top < _scroll) _scroll = top;
                if (top + RowH > _scroll + ViewHeight) _scroll = top + RowH - ViewHeight;
                if (_scroll < 0) _scroll = 0;
            }
            Invalidate();
        }

        private int ViewHeight
        {
            get { return Math.Max(0, Height - HeaderH); }
        }

        private int ContentHeight
        {
            get { return _tasks.Count * RowH; }
        }

        private int MaxScroll
        {
            get { return Math.Max(0, ContentHeight - ViewHeight); }
        }

        private void ColumnWidths(out int cb, out int title, out int subject, out int deadline, out int priority, out int status)
        {
            int w = Width - ScrollW;
            cb = 46;
            status = Math.Max(136, (int)(w * 0.17));
            priority = Math.Max(98, (int)(w * 0.125));
            deadline = Math.Max(128, (int)(w * 0.17));
            subject = Math.Max(112, (int)(w * 0.145));
            title = w - cb - status - priority - deadline - subject;
            if (title < 190)
            {
                subject = Math.Max(90, subject - (190 - title));
                title = w - cb - status - priority - deadline - subject;
            }
        }

        private Rectangle RowRect(int index)
        {
            return new Rectangle(0, HeaderH + index * RowH - _scroll, Width - ScrollW, RowH);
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
            _scroll -= Math.Sign(e.Delta) * RowH;
            if (_scroll < 0) _scroll = 0;
            if (_scroll > MaxScroll) _scroll = MaxScroll;
            Invalidate();
        }

        private int RowAt(Point p)
        {
            if (p.Y < HeaderH) return -1;
            int idx = (p.Y - HeaderH + _scroll) / RowH;
            if (idx < 0 || idx >= _tasks.Count) return -1;
            return idx;
        }

        private bool InCheckbox(Point p, Rectangle row)
        {
            Rectangle cb = new Rectangle(row.X + 14, row.Y + (row.Height - 18) / 2, 18, 18);
            return cb.Contains(p);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = RowAt(e.Location);
            TaskItem t = idx >= 0 ? _tasks[idx] : null;
            bool check = t != null && InCheckbox(e.Location, RowRect(idx));
            if (t != _hover || check != _hoverCheck || idx != _hoverRow)
            {
                _hover = t;
                _hoverCheck = check;
                _hoverRow = idx;
                Cursor = t != null ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = null;
            _hoverCheck = false;
            _hoverRow = -1;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = RowAt(e.Location);
            if (idx < 0) return;
            TaskItem t = _tasks[idx];
            Rectangle row = RowRect(idx);
            if (InCheckbox(e.Location, row))
            {
                if (TaskToggled != null) TaskToggled(t);
                return;
            }
            _selectedId = t.Id;
            Invalidate();
            if (SelectionChanged != null) SelectionChanged();
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = RowAt(e.Location);
            if (idx < 0) return;
            if (InCheckbox(e.Location, RowRect(idx))) return;
            if (TaskDoubleClick != null) TaskDoubleClick(_tasks[idx]);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int cb;
            int titleW;
            int subjectW;
            int deadlineW;
            int priorityW;
            int statusW;
            ColumnWidths(out cb, out titleW, out subjectW, out deadlineW, out priorityW, out statusW);

            int x1 = cb;
            int x2 = x1 + titleW;
            int x3 = x2 + subjectW;
            int x4 = x3 + deadlineW;
            int x5 = x4 + priorityW;
            int x6 = x5 + statusW;

            using (SolidBrush b = new SolidBrush(Ui.SurfaceAlt))
            {
                g.FillRectangle(b, 0, 0, Width, HeaderH);
            }
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 0, HeaderH - 1, Width, HeaderH - 1);
            }
            Font hf = Ui.Font(8.5f, FontStyle.Bold);
            Ui.DrawText(g, "Название", hf, Ui.Muted, new Rectangle(x1 + 12, 0, titleW, HeaderH),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, "Предмет", hf, Ui.Muted, new Rectangle(x2, 0, subjectW, HeaderH),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, "Дедлайн", hf, Ui.Muted, new Rectangle(x3, 0, deadlineW, HeaderH),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, "Приоритет", hf, Ui.Muted, new Rectangle(x4, 0, priorityW, HeaderH),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, "Статус", hf, Ui.Muted, new Rectangle(x5, 0, statusW, HeaderH),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (_tasks.Count == 0)
            {
                Icons.Draw(g, "tasks", new Rectangle(Width / 2 - 20, HeaderH + 46, 40, 40), Color.FromArgb(205, 212, 225), 1.6f);
                Ui.DrawTextCenter(g, "Задач не найдено", Ui.Font(11f, FontStyle.Bold), Ui.TextSoft,
                    new Rectangle(0, HeaderH + 94, Width, 24));
                Ui.DrawTextCenter(g, "Измените фильтры или создайте новую задачу", Ui.Font(9f), Ui.Muted,
                    new Rectangle(0, HeaderH + 118, Width, 22));
                return;
            }

            Rectangle clip = new Rectangle(0, HeaderH, Width, ViewHeight);
            GraphicsState state = g.Save();
            g.SetClip(clip);

            for (int i = 0; i < _tasks.Count; i++)
            {
                Rectangle r = RowRect(i);
                if (r.Bottom < HeaderH || r.Y > Height) continue;
                TaskItem t = _tasks[i];
                bool selected = _selectedId.HasValue && _selectedId.Value == t.Id;
                bool hover = _hoverRow == i;
                Color bg = selected ? Color.FromArgb(238, 244, 255) : (hover ? Color.FromArgb(249, 251, 255) : Color.White);
                using (SolidBrush b = new SolidBrush(bg))
                {
                    g.FillRectangle(b, r);
                }
                if (selected)
                {
                    using (SolidBrush b = new SolidBrush(Ui.Accent))
                    {
                        g.FillRectangle(b, r.X, r.Y, 3, r.Height);
                    }
                }
                using (Pen p = new Pen(Color.FromArgb(240, 243, 248), 1f))
                {
                    g.DrawLine(p, x1, r.Bottom - 1, r.Right, r.Bottom - 1);
                }

                // чекбокс
                Rectangle check = new Rectangle(r.X + 14, r.Y + (RowH - 18) / 2, 18, 18);
                bool done = t.Status == "done";
                Color checkFill = done ? Ui.Green : Color.White;
                Color checkBorder = done ? Ui.Green : (hover && _hoverCheck && _hoverRow == i ? Ui.Accent : Ui.BorderStrong);
                Ui.DrawRound(g, check, 5, checkFill, checkBorder, 1.4f);
                if (done)
                {
                    Icons.Draw(g, "check", new Rectangle(check.X + 3, check.Y + 3, 12, 12), Color.White, 2.6f);
                }
                else if (t.Status == "cancelled")
                {
                    Icons.Draw(g, "minus", new Rectangle(check.X + 5, check.Y + 5, 8, 8), Ui.Muted, 2f);
                }

                // название
                bool muted = done || t.Status == "cancelled";
                Font titleFont = Ui.Font(10f, muted ? FontStyle.Strikeout : FontStyle.Bold);
                Color titleColor = muted ? Ui.Muted : Ui.Text;
                Rectangle titleRect = new Rectangle(x1 + 12, r.Y + 10, titleW - 20, 22);
                Ui.DrawText(g, t.Title, titleFont, titleColor, titleRect,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                if (!string.IsNullOrEmpty(t.Description))
                {
                    Ui.DrawText(g, t.Description, Ui.Font(8.5f), Ui.Muted,
                        new Rectangle(x1 + 12, r.Y + 32, titleW - 20, 18),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }

                // предмет
                Color sc = AppState.SubjectColor(t.SubjectId);
                using (SolidBrush b = new SolidBrush(sc))
                {
                    g.FillEllipse(b, x2 + 1, r.Y + 27, 7, 7);
                }
                Ui.DrawText(g, AppState.SubjectName(t.SubjectId), Ui.Font(9f), Ui.TextSoft,
                    new Rectangle(x2 + 14, r.Y + 17, subjectW - 18, 30),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                // дедлайн
                bool overdue = t.IsOverdue;
                Color dColor = overdue ? Ui.Red : (muted ? Ui.Muted : Ui.Text);
                Ui.DrawText(g, t.Deadline.ToString("dd.MM.yyyy", Ui.Ru), Ui.Font(9f, FontStyle.Bold), dColor,
                    new Rectangle(x3, r.Y + 16, deadlineW - 8, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                string timeText = t.Deadline.ToString("HH:mm", Ui.Ru);
                if (overdue) timeText += " · просрочено";
                Ui.DrawText(g, timeText, Ui.Font(8.5f), overdue ? Ui.Red : Ui.Muted,
                    new Rectangle(x3, r.Y + 34, deadlineW - 8, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                // приоритет
                Color pc = Ui.PriorityColor(t.Priority);
                Rectangle pill = new Rectangle(x4, r.Y + (RowH - 22) / 2, Math.Min(priorityW - 14, 82), 22);
                Ui.FillRound(g, pill, 11, Ui.Soft(pc));
                Ui.DrawTextCenter(g, Ui.PriorityLabel(t.Priority), Ui.Font(8.5f, FontStyle.Bold), pc, pill);

                // статус
                Color stc = Ui.StatusColor(t.Status);
                int sy = r.Y + 16;
                using (SolidBrush b = new SolidBrush(stc))
                {
                    g.FillEllipse(b, x5 + 1, sy + 6, 7, 7);
                }
                Ui.DrawText(g, Ui.StatusLabel(t.Status), Ui.Font(9f, FontStyle.Bold), stc,
                    new Rectangle(x5 + 14, sy, statusW - 18, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                string detail = "";
                if (t.Id == AppState.ActiveTaskId)
                {
                    detail = AppState.IsPaused ? "пауза · " + Ui.Timer(AppState.SessionSeconds) : Ui.Timer(AppState.SessionSeconds);
                }
                else if (t.ActualMinutes > 0)
                {
                    detail = t.ActualMinutes + " мин";
                }
                if (!string.IsNullOrEmpty(detail))
                {
                    Icons.Draw(g, t.Id == AppState.ActiveTaskId ? "clock" : "target",
                        new Rectangle(x5 + 15, sy + 22, 11, 11), Ui.Muted, 1.7f);
                    Ui.DrawText(g, detail, Ui.Font(8.5f), Ui.Muted,
                        new Rectangle(x5 + 30, sy + 19, statusW - 34, 18),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
            }

            g.Restore(state);

            if (MaxScroll > 0)
            {
                int trackTop = HeaderH + 4;
                int trackH = ViewHeight - 8;
                int thumbH = Math.Max(30, (int)((double)ViewHeight / ContentHeight * trackH));
                int thumbY = trackTop + (int)((double)_scroll / MaxScroll * (trackH - thumbH));
                Ui.FillRound(g, new Rectangle(Width - 6, trackTop, 3, trackH), 2, Color.FromArgb(240, 243, 248));
                Ui.FillRound(g, new Rectangle(Width - 7, thumbY, 5, thumbH), 2, Color.FromArgb(198, 207, 223));
            }
        }
    }
}
