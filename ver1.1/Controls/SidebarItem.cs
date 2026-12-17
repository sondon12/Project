using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class SidebarItem : Control
    {
        public string IconName;
        public string Badge;
        public bool Active;
        private bool _hover;

        public SidebarItem(string text, string icon)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Text = text;
            IconName = icon;
            BackColor = Color.Transparent;
            Font = Ui.Font(10f);
            Cursor = Cursors.Hand;
            Height = 44;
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
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fore = Active ? Ui.Accent : Ui.TextSoft;
            if (Active)
            {
                Ui.FillRound(g, r, 10, Ui.AccentSoft);
            }
            else if (_hover)
            {
                Ui.FillRound(g, r, 10, Color.FromArgb(246, 248, 252));
            }

            Icons.Draw(g, IconName, new Rectangle(13, (Height - 18) / 2, 18, 18), fore, 1.8f);
            int textX = 42;
            int badgeW = 0;
            if (!string.IsNullOrEmpty(Badge))
            {
                Font bf = Ui.Font(8.5f, FontStyle.Bold);
                badgeW = Ui.MeasureText(Badge, bf, 40) + 14;
                Rectangle br = new Rectangle(Width - badgeW - 12, (Height - 20) / 2, badgeW, 20);
                Ui.FillRound(g, br, 10, Active ? Ui.Accent : Color.FromArgb(238, 241, 247));
                Ui.DrawTextCenter(g, Badge, bf, Active ? Color.White : Ui.TextSoft, br);
            }
            Ui.DrawText(g, Text, Active ? Ui.Font(10f, FontStyle.Bold) : Font, fore,
                new Rectangle(textX, 0, Width - textX - badgeW - 18, Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    public class TabEntry
    {
        public string Key;
        public string Title;

        public TabEntry(string key, string title)
        {
            Key = key;
            Title = title;
        }
    }

    public class TabStrip : Control
    {
        public event Action<string> TabSelected;
        public event Action<string> TabClosed;

        private readonly System.Collections.Generic.List<TabEntry> _tabs = new System.Collections.Generic.List<TabEntry>();
        private string _activeKey;
        private int _hoverIndex = -1;
        private bool _hoverClose;

        public TabStrip()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            TabStop = false;
            Height = 44;
            BackColor = Ui.Bg;
            Font = Ui.Font(9.5f);
        }

        public int Count
        {
            get { return _tabs.Count; }
        }

        public string ActiveKey
        {
            get { return _activeKey; }
        }

        public bool Contains(string key)
        {
            return IndexOf(key) >= 0;
        }

        public void Open(string key, string title)
        {
            int idx = IndexOf(key);
            if (idx < 0)
            {
                _tabs.Add(new TabEntry(key, title));
            }
            else
            {
                _tabs[idx].Title = title;
            }
            _activeKey = key;
            Invalidate();
        }

        public void SetTitle(string key, string title)
        {
            int idx = IndexOf(key);
            if (idx >= 0)
            {
                _tabs[idx].Title = title;
                Invalidate();
            }
        }

        public void Close(string key)
        {
            int idx = IndexOf(key);
            if (idx < 0) return;
            _tabs.RemoveAt(idx);
            if (_activeKey == key)
            {
                if (_tabs.Count == 0) _activeKey = null;
                else if (idx < _tabs.Count) _activeKey = _tabs[idx].Key;
                else _activeKey = _tabs[_tabs.Count - 1].Key;
            }
            Invalidate();
            if (TabClosed != null) TabClosed(key);
        }

        public void Activate(string key)
        {
            if (IndexOf(key) < 0) return;
            _activeKey = key;
            Invalidate();
        }

        public void Clear()
        {
            _tabs.Clear();
            _activeKey = null;
            Invalidate();
        }

        private int IndexOf(string key)
        {
            for (int i = 0; i < _tabs.Count; i++)
            {
                if (_tabs[i].Key == key) return i;
            }
            return -1;
        }

        private int TabWidth(TabEntry t)
        {
            int w = Ui.MeasureText(t.Title, Ui.Font(9.5f), 220) + 58;
            if (w < 150) w = 150;
            if (w > 230) w = 230;
            int available = Width - 8;
            int desired = 0;
            for (int i = 0; i < _tabs.Count; i++) desired += TabWidthRaw(_tabs[i]) + 6;
            if (desired > available && _tabs.Count > 0)
            {
                int each = (available - _tabs.Count * 6) / _tabs.Count;
                if (each < 110) each = 110;
                return each;
            }
            return w;
        }

        private int TabWidthRaw(TabEntry t)
        {
            int w = Ui.MeasureText(t.Title, Ui.Font(9.5f), 220) + 58;
            if (w < 150) w = 150;
            if (w > 230) w = 230;
            return w;
        }

        private Rectangle TabRect(int index)
        {
            int x = 8;
            for (int i = 0; i < index; i++) x += TabWidth(_tabs[i]) + 6;
            return new Rectangle(x, 7, TabWidth(_tabs[index]), Height - 12);
        }

        private Rectangle CloseRect(Rectangle tab)
        {
            return new Rectangle(tab.Right - 27, tab.Y + (tab.Height - 18) / 2, 18, 18);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int newHover = -1;
            bool newClose = false;
            for (int i = 0; i < _tabs.Count; i++)
            {
                Rectangle r = TabRect(i);
                if (r.Contains(e.Location))
                {
                    newHover = i;
                    newClose = CloseRect(r).Contains(e.Location);
                    break;
                }
            }
            if (newHover != _hoverIndex || newClose != _hoverClose)
            {
                _hoverIndex = newHover;
                _hoverClose = newClose;
                Cursor = newHover >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverIndex = -1;
            _hoverClose = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            for (int i = 0; i < _tabs.Count; i++)
            {
                Rectangle r = TabRect(i);
                if (!r.Contains(e.Location)) continue;
                if (CloseRect(r).Contains(e.Location))
                {
                    Close(_tabs[i].Key);
                    return;
                }
                _activeKey = _tabs[i].Key;
                Invalidate();
                if (TabSelected != null) TabSelected(_activeKey);
                return;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Ui.Bg);

            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 0, Height - 1, Width, Height - 1);
            }

            for (int i = 0; i < _tabs.Count; i++)
            {
                TabEntry t = _tabs[i];
                Rectangle r = TabRect(i);
                bool active = t.Key == _activeKey;
                bool hover = i == _hoverIndex && !active;

                if (active)
                {
                    Ui.DrawRound(g, r, 9, Ui.Surface, Ui.Border);
                    using (Pen p = new Pen(Ui.Accent, 3f))
                    {
                        p.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                        p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                        g.DrawLine(p, r.X + 14, r.Y + 2, r.Right - 14, r.Y + 2);
                    }
                }
                else if (hover)
                {
                    Ui.FillRound(g, r, 9, Color.FromArgb(236, 240, 247));
                }

                Color fore = active ? Ui.Text : Ui.TextSoft;
                Rectangle tr = new Rectangle(r.X + 13, r.Y, r.Width - 40, r.Height);
                Ui.DrawText(g, t.Title, active ? Ui.Font(9.5f, FontStyle.Bold) : Font, fore, tr,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                Rectangle cr = CloseRect(r);
                if (hover && _hoverClose && i == _hoverIndex)
                {
                    Ui.FillRound(g, cr, 9, Ui.RedSoft);
                    Icons.Draw(g, "close", new Rectangle(cr.X + 4, cr.Y + 4, 10, 10), Ui.Red, 2f);
                }
                else
                {
                    Icons.Draw(g, "close", new Rectangle(cr.X + 4, cr.Y + 4, 10, 10),
                        active ? Ui.Muted : Color.FromArgb(160, 168, 184), 2f);
                }
            }
        }
    }
}
