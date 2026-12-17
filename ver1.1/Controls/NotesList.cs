using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class NotesList : Control
    {
        public event Action SelectionChanged;
        public event Action<NoteItem> NoteDoubleClick;

        private List<NoteItem> _notes = new List<NoteItem>();
        private int? _selectedId;
        private int _scroll;
        private int _hoverRow = -1;

        private const int HeaderH = 42;
        private const int RowH = 66;
        private const int ScrollW = 6;

        public NotesList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Font = Ui.Font(9.5f);
        }

        public int? SelectedNoteId
        {
            get { return _selectedId; }
            set { _selectedId = value; Invalidate(); }
        }

        public NoteItem SelectedNote
        {
            get
            {
                for (int i = 0; i < _notes.Count; i++)
                {
                    if (_selectedId.HasValue && _notes[i].Id == _selectedId.Value) return _notes[i];
                }
                return null;
            }
        }

        public void SetNotes(List<NoteItem> notes)
        {
            _notes = notes ?? new List<NoteItem>();
            _scroll = 0;
            bool found = false;
            if (_selectedId.HasValue)
            {
                for (int i = 0; i < _notes.Count; i++) if (_notes[i].Id == _selectedId.Value) { found = true; break; }
            }
            if (!found) _selectedId = _notes.Count > 0 ? _notes[0].Id : (int?)null;
            Invalidate();
        }

        public void SelectNote(int id)
        {
            _selectedId = id;
            int idx = -1;
            for (int i = 0; i < _notes.Count; i++) if (_notes[i].Id == id) { idx = i; break; }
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
            get { return _notes.Count * RowH; }
        }

        private int MaxScroll
        {
            get { return Math.Max(0, ContentHeight - ViewHeight); }
        }

        private Rectangle RowRect(int i)
        {
            return new Rectangle(0, HeaderH + i * RowH - _scroll, Width - ScrollW, RowH);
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
            if (idx < 0 || idx >= _notes.Count) return -1;
            return idx;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = RowAt(e.Location);
            if (idx != _hoverRow)
            {
                _hoverRow = idx;
                Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverRow = -1;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = RowAt(e.Location);
            if (idx < 0) return;
            _selectedId = _notes[idx].Id;
            Invalidate();
            if (SelectionChanged != null) SelectionChanged();
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            int idx = RowAt(e.Location);
            if (idx >= 0 && NoteDoubleClick != null) NoteDoubleClick(_notes[idx]);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Ui.DrawText(g, "СПИСОК ЗАМЕТОК", Ui.Font(8f, FontStyle.Bold), Ui.Muted,
                new Rectangle(16, 0, Width - 60, HeaderH),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, _notes.Count.ToString(), Ui.Font(8.5f, FontStyle.Bold), Ui.Muted,
                new Rectangle(Width - 42, 0, 28, HeaderH),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 0, HeaderH - 1, Width, HeaderH - 1);
            }

            if (_notes.Count == 0)
            {
                Icons.Draw(g, "notes", new Rectangle(Width / 2 - 18, HeaderH + 42, 36, 36), Color.FromArgb(205, 212, 225), 1.6f);
                Ui.DrawTextCenter(g, "Заметок нет", Ui.Font(10.5f, FontStyle.Bold), Ui.TextSoft,
                    new Rectangle(0, HeaderH + 86, Width, 22));
                Ui.DrawTextCenter(g, "Создайте заметку или измените поиск", Ui.Font(8.5f), Ui.Muted,
                    new Rectangle(0, HeaderH + 108, Width, 20));
                return;
            }

            Rectangle clip = new Rectangle(0, HeaderH, Width, ViewHeight);
            GraphicsState state = g.Save();
            g.SetClip(clip);

            for (int i = 0; i < _notes.Count; i++)
            {
                NoteItem n = _notes[i];
                Rectangle r = RowRect(i);
                if (r.Bottom < HeaderH || r.Y > Height) continue;
                bool selected = _selectedId.HasValue && _selectedId.Value == n.Id;
                bool hover = _hoverRow == i;
                if (selected)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(238, 244, 255)))
                    {
                        g.FillRectangle(b, r);
                    }
                    using (SolidBrush b = new SolidBrush(Ui.Accent))
                    {
                        g.FillRectangle(b, r.X, r.Y + 10, 3, r.Height - 20);
                    }
                }
                else if (hover)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(249, 251, 255)))
                    {
                        g.FillRectangle(b, r);
                    }
                }
                using (Pen p = new Pen(Color.FromArgb(242, 244, 249), 1f))
                {
                    g.DrawLine(p, 14, r.Bottom - 1, r.Right - 14, r.Bottom - 1);
                }

                Color accent = AppState.SubjectColor(n.SubjectId);
                using (SolidBrush b = new SolidBrush(accent))
                {
                    g.FillEllipse(b, r.X + 16, r.Y + 25, 7, 7);
                }
                Ui.DrawText(g, n.Title, selected ? Ui.Font(10f, FontStyle.Bold) : Ui.Font(10f, FontStyle.Bold),
                    selected ? Ui.Accent : Ui.Text,
                    new Rectangle(r.X + 30, r.Y + 13, r.Width - 58, 22),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                Ui.DrawText(g, n.Topic, Ui.Font(8.5f), Ui.Muted,
                    new Rectangle(r.X + 30, r.Y + 35, r.Width - 58, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                if (!string.IsNullOrEmpty(n.FilePath))
                {
                    Icons.Draw(g, "attach", new Rectangle(r.Right - 24, r.Y + 16, 12, 12), Ui.Muted, 1.8f);
                }
            }

            g.Restore(state);

            if (MaxScroll > 0)
            {
                int trackTop = HeaderH + 4;
                int trackH = ViewHeight - 8;
                int thumbH = Math.Max(30, (int)((double)ViewHeight / ContentHeight * trackH));
                int thumbY = trackTop + (int)((double)_scroll / MaxScroll * (trackH - thumbH));
                Ui.FillRound(g, new Rectangle(Width - 5, trackTop, 3, trackH), 2, Color.FromArgb(240, 243, 248));
                Ui.FillRound(g, new Rectangle(Width - 6, thumbY, 4, thumbH), 2, Color.FromArgb(198, 207, 223));
            }
        }
    }
}
