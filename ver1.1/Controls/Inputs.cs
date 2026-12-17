using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class FieldBox : Control
    {
        public readonly TextBox Box;
        public bool Error;
        public string Placeholder;
        private readonly bool _multiline;

        public event EventHandler ValueChanged;

        public FieldBox(bool multiline)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            _multiline = multiline;
            BackColor = Color.Transparent;
            Height = multiline ? 92 : 36;
            Box = new TextBox();
            Box.BorderStyle = BorderStyle.None;
            Box.Font = Ui.Font(9.5f);
            Box.ForeColor = Ui.Text;
            Box.BackColor = Color.White;
            Box.Multiline = multiline;
            if (multiline)
            {
                Box.ScrollBars = ScrollBars.Vertical;
                Box.AcceptsReturn = true;
            }
            Box.TextChanged += delegate
            {
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            };
            Box.GotFocus += delegate { Invalidate(); };
            Box.LostFocus += delegate { Invalidate(); };
            Box.HandleCreated += delegate { Ui.SetCue(Box, Placeholder); };
            Controls.Add(Box);
            LayoutBox();
        }

        public string Value
        {
            get { return Box.Text; }
            set { Box.Text = value ?? ""; }
        }

        public bool ReadOnly
        {
            get { return Box.ReadOnly; }
            set { Box.ReadOnly = value; }
        }

        public void SetError(bool error)
        {
            Error = error;
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutBox();
        }

        private void LayoutBox()
        {
            if (Box == null) return;
            if (_multiline)
            {
                Box.SetBounds(12, 9, Math.Max(10, Width - 24), Math.Max(20, Height - 18));
            }
            else
            {
                Box.SetBounds(12, Math.Max(6, (Height - 20) / 2), Math.Max(10, Width - 24), 20);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Box.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color border = Error ? Ui.Red : (Box.Focused || ContainsFocus ? Ui.Accent : Ui.BorderStrong);
            Color fill = Enabled ? Color.White : Ui.SurfaceAlt;
            Ui.DrawRound(g, r, 8, fill, border, (Box.Focused || ContainsFocus) ? 1.6f : 1f);
        }
    }

    public class SearchBox : Control
    {
        public readonly TextBox Box;
        public string Placeholder;
        private bool _hover;

        public event EventHandler ValueChanged;

        public SearchBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 34;
            Box = new TextBox();
            Box.BorderStyle = BorderStyle.None;
            Box.Font = Ui.Font(9.5f);
            Box.ForeColor = Ui.Text;
            Box.BackColor = Color.White;
            Box.TextChanged += delegate
            {
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            };
            Box.GotFocus += delegate { Invalidate(); };
            Box.LostFocus += delegate { Invalidate(); };
            Box.HandleCreated += delegate { Ui.SetCue(Box, Placeholder); };
            Controls.Add(Box);
        }

        public string Value
        {
            get { return Box.Text; }
            set { Box.Text = value ?? ""; }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Box != null) Box.SetBounds(35, Math.Max(5, (Height - 20) / 2), Math.Max(10, Width - 47), 20);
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

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Box.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            bool focus = Box.Focused || ContainsFocus;
            Ui.DrawRound(g, r, 8, Color.White, focus ? Ui.Accent : (_hover ? Ui.BorderStrong : Ui.Border), focus ? 1.6f : 1f);
            Icons.Draw(g, "search", new Rectangle(12, (Height - 15) / 2, 15, 15), focus ? Ui.Accent : Ui.Muted, 2f);
        }
    }

    public class SelectBox : Control
    {
        private readonly List<string> _items = new List<string>();
        private int _selectedIndex = -1;
        private bool _hover;
        private bool _open;

        public event EventHandler SelectedIndexChanged;
        public string Placeholder = "Выберите…";

        public SelectBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 36;
            Font = Ui.Font(9.5f);
            Cursor = Cursors.Hand;
        }

        public List<string> Items
        {
            get { return _items; }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                int v = value;
                if (v < -1) v = -1;
                if (v >= _items.Count) v = _items.Count - 1;
                if (_selectedIndex == v) return;
                _selectedIndex = v;
                Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        public string SelectedItem
        {
            get { return _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null; }
            set
            {
                int idx = -1;
                for (int i = 0; i < _items.Count; i++)
                {
                    if (_items[i] == value) { idx = i; break; }
                }
                SelectedIndex = idx;
            }
        }

        public void SetItems(IEnumerable<string> items)
        {
            _items.Clear();
            _items.AddRange(items);
            if (_selectedIndex >= _items.Count) _selectedIndex = _items.Count - 1;
            Invalidate();
        }

        public void SetIndexSilent(int index)
        {
            _selectedIndex = index;
            Invalidate();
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) OpenMenu();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Down && _selectedIndex < _items.Count - 1)
            {
                SelectedIndex = _selectedIndex + 1;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && _selectedIndex > 0)
            {
                SelectedIndex = _selectedIndex - 1;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                OpenMenu();
                e.Handled = true;
            }
        }

        private void OpenMenu()
        {
            if (!Enabled || _items.Count == 0) return;
            _open = true;
            Invalidate();
            ContextMenuStrip menu = new ContextMenuStrip();
            Ui.StyleMenu(menu);
            menu.Width = Math.Max(Width, 170);
            for (int i = 0; i < _items.Count; i++)
            {
                int index = i;
                ToolStripMenuItem item = new ToolStripMenuItem(_items[i]);
                item.Checked = i == _selectedIndex;
                item.Click += delegate
                {
                    SelectedIndex = index;
                };
                menu.Items.Add(item);
            }
            menu.Closed += delegate
            {
                _open = false;
                Invalidate();
            };
            menu.Show(this, new Point(0, Height + 4));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            bool focus = Focused || _open;
            Color border = !Enabled ? Ui.Border : (focus ? Ui.Accent : (_hover ? Ui.BorderStrong : Ui.Border));
            Color fill = Enabled ? Color.White : Ui.SurfaceAlt;
            Ui.DrawRound(g, r, 8, fill, border, focus ? 1.6f : 1f);

            string text = SelectedItem;
            Color fore = Ui.Text;
            if (string.IsNullOrEmpty(text))
            {
                text = Placeholder;
                fore = Ui.Muted;
            }
            Ui.DrawText(g, text, Font, fore, new Rectangle(12, 0, Width - 40, Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            Icons.Draw(g, "chevron-down", new Rectangle(Width - 27, (Height - 12) / 2, 12, 12),
                Enabled ? Ui.Muted : Ui.Border, 2f);
        }
    }

    public class CheckRow : Control
    {
        private bool _checked;
        private bool _hover;

        public event EventHandler CheckedChanged;

        public CheckRow()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 24;
            Font = Ui.Font(9.5f);
            Cursor = Cursors.Hand;
        }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        public void SetCheckedSilent(bool value)
        {
            _checked = value;
            Invalidate();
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

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (!Enabled) return;
            Checked = !Checked;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle box = new Rectangle(0, (Height - 18) / 2, 18, 18);
            Color fill = _checked ? Ui.Accent : (Enabled ? Color.White : Ui.SurfaceAlt);
            Color border = _checked ? Ui.Accent : (_hover && Enabled ? Ui.Accent : Ui.BorderStrong);
            Ui.DrawRound(g, box, 5, fill, border, 1.4f);
            if (_checked)
            {
                Icons.Draw(g, "check", new Rectangle(box.X + 3, box.Y + 3, 12, 12), Color.White, 2.6f);
            }
            Ui.DrawText(g, Text, Font, Enabled ? Ui.Text : Ui.Muted,
                new Rectangle(28, 0, Width - 28, Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    public class RadioRow : Control
    {
        private bool _selected;
        private bool _hover;

        public event EventHandler SelectedChanged;
        public string Description;

        public RadioRow()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 38;
            Font = Ui.Font(9.5f);
            Cursor = Cursors.Hand;
        }

        public bool Selected
        {
            get { return _selected; }
            set
            {
                if (_selected == value) return;
                _selected = value;
                Invalidate();
                if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
            }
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

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Selected = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            if (_selected)
            {
                Ui.FillRound(g, r, 8, Ui.AccentSoft);
            }
            else if (_hover)
            {
                Ui.FillRound(g, r, 8, Color.FromArgb(248, 250, 253));
            }
            Rectangle circle = new Rectangle(10, (Height - 18) / 2, 18, 18);
            using (Pen p = new Pen(_selected ? Ui.Accent : Ui.BorderStrong, 1.6f))
            {
                g.DrawEllipse(p, circle);
            }
            if (_selected)
            {
                using (SolidBrush b = new SolidBrush(Ui.Accent))
                {
                    g.FillEllipse(b, circle.X + 5, circle.Y + 5, 8, 8);
                }
            }
            int textX = 38;
            if (!string.IsNullOrEmpty(Description))
            {
                Ui.DrawText(g, Text, Ui.Font(9.5f, FontStyle.Bold), Ui.Text,
                    new Rectangle(textX, 3, Width - textX - 10, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                Ui.DrawText(g, Description, Ui.Font(8.5f), Ui.Muted,
                    new Rectangle(textX, 20, Width - textX - 10, 16),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            else
            {
                Ui.DrawText(g, Text, Font, Ui.Text, new Rectangle(textX, 0, Width - textX - 10, Height),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }

    public class SegmentedControl : Control
    {
        private readonly List<string> _options = new List<string>();
        private int _selected;
        private int _hover = -1;

        public event EventHandler SelectedIndexChanged;
        public bool Strong;

        public SegmentedControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 32;
            Font = Ui.Font(9f);
            Cursor = Cursors.Hand;
        }

        public List<string> Options
        {
            get { return _options; }
        }

        public int SelectedIndex
        {
            get { return _selected; }
            set
            {
                if (value < 0 || value >= _options.Count) return;
                if (_selected == value) return;
                _selected = value;
                Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        public void SetSelectedSilent(int value)
        {
            _selected = value;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = HitTest(e.X);
            if (idx != _hover)
            {
                _hover = idx;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int idx = HitTest(e.X);
            if (idx >= 0) SelectedIndex = idx;
        }

        private int HitTest(int x)
        {
            if (_options.Count == 0) return -1;
            int w = (Width - 4) / _options.Count;
            int idx = (x - 2) / Math.Max(1, w);
            if (idx < 0 || idx >= _options.Count) return -1;
            return idx;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle outer = new Rectangle(0, 0, Width - 1, Height - 1);
            Ui.FillRound(g, outer, Height / 2, Color.FromArgb(239, 242, 248));
            if (_options.Count == 0) return;
            int segW = (Width - 4) / _options.Count;
            for (int i = 0; i < _options.Count; i++)
            {
                Rectangle r = new Rectangle(2 + i * segW, 2, segW, Height - 5);
                bool selected = i == _selected;
                if (selected)
                {
                    if (Strong)
                    {
                        Ui.FillRound(g, r, r.Height / 2, Ui.Accent);
                    }
                    else
                    {
                        Ui.DrawRound(g, r, r.Height / 2, Color.White, Ui.Border);
                    }
                }
                else if (i == _hover)
                {
                    Ui.FillRound(g, r, r.Height / 2, Color.FromArgb(230, 235, 244));
                }
                Color fore = selected ? (Strong ? Color.White : Ui.Accent) : Ui.TextSoft;
                Ui.DrawTextCenter(g, _options[i], selected ? Ui.Font(9f, FontStyle.Bold) : Font, fore, r);
            }
        }
    }

    public class DateBox : Control
    {
        private DateTime _value = DateTime.Today;
        private bool _hover;

        public event EventHandler ValueChanged;

        public DateBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 36;
            Font = Ui.Font(9.5f);
            Cursor = Cursors.Hand;
        }

        public DateTime Value
        {
            get { return _value; }
            set
            {
                if (_value.Date == value.Date) return;
                _value = value.Date;
                Invalidate();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) ShowCalendar();
        }

        private void ShowCalendar()
        {
            Form popup = new Form();
            popup.FormBorderStyle = FormBorderStyle.None;
            popup.ShowInTaskbar = false;
            popup.StartPosition = FormStartPosition.Manual;
            popup.BackColor = Ui.BorderStrong;
            popup.Padding = new Padding(1);
            popup.Size = new Size(250, 200);
            MonthCalendar cal = new MonthCalendar();
            cal.MaxSelectionCount = 1;
            cal.ShowToday = true;
            cal.Font = Ui.Font(9f);
            cal.Dock = DockStyle.Fill;
            cal.DateSelected += delegate
            {
                Value = cal.SelectionStart;
                popup.Close();
            };
            popup.Controls.Add(cal);
            Point screen = PointToScreen(new Point(0, Height + 4));
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            if (screen.Y + popup.Height > wa.Bottom) screen.Y = PointToScreen(new Point(0, -popup.Height - 4)).Y;
            if (screen.X + popup.Width > wa.Right) screen.X = wa.Right - popup.Width - 8;
            popup.Location = screen;
            popup.Deactivate += delegate { popup.Close(); };
            popup.ShowDialog(this);
            popup.Dispose();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Ui.DrawRound(g, r, 8, Color.White, _hover ? Ui.BorderStrong : Ui.Border, 1f);
            Ui.DrawText(g, _value.ToString("dd.MM.yyyy", Ui.Ru), Font, Ui.Text,
                new Rectangle(12, 0, Width - 42, Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Icons.Draw(g, "calendar", new Rectangle(Width - 27, (Height - 15) / 2, 15, 15), Ui.Muted, 1.8f);
        }
    }

    public class ColorSwatch : Control
    {
        private bool _selected;
        private bool _hover;

        public event EventHandler SelectedChanged;
        public Color SwatchColor = Ui.Accent;

        public ColorSwatch(Color color)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            SwatchColor = color;
            Size = new Size(30, 30);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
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

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(3, 3, Width - 7, Height - 7);
            using (SolidBrush b = new SolidBrush(SwatchColor))
            {
                g.FillEllipse(b, r);
            }
            if (_selected)
            {
                using (Pen p = new Pen(Ui.Text, 1.6f))
                {
                    g.DrawEllipse(p, 0, 0, Width - 1, Height - 1);
                }
            }
            else if (_hover)
            {
                using (Pen p = new Pen(Ui.BorderStrong, 1f))
                {
                    g.DrawEllipse(p, 1, 1, Width - 3, Height - 3);
                }
            }
        }
    }

    public class UiMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Color.White);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new Pen(Ui.BorderStrong, 1f))
            {
                e.Graphics.DrawRectangle(p, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(4, e.Item.Bounds.Y, e.ToolStrip.Width - 8, e.Item.Bounds.Height);
            if (e.Item.Selected && e.Item.Enabled)
            {
                Ui.FillRound(e.Graphics, r, 7, Ui.AccentSoft);
            }
            else if (e.Item.Pressed)
            {
                Ui.FillRound(e.Graphics, r, 7, Color.FromArgb(226, 236, 255));
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Ui.Text : Ui.Muted;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen p = new Pen(Ui.Border, 1f))
            {
                e.Graphics.DrawLine(p, 12, y, e.ToolStrip.Width - 12, y);
            }
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Rectangle r = e.ImageRectangle;
            Icons.Draw(e.Graphics, "check", new Rectangle(r.X + 1, r.Y + 1, 14, 14), Ui.Accent, 2.4f);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            Rectangle r = new Rectangle(e.ArrowRectangle.Right - 14, e.ArrowRectangle.Y + (e.ArrowRectangle.Height - 10) / 2, 10, 10);
            Icons.Draw(e.Graphics, "chevron-right", r, e.Item.Enabled ? Ui.Muted : Ui.Border, 2f);
        }
    }

    public static class UiMenu
    {
        public static ContextMenuStrip Create()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            Ui.StyleMenu(menu);
            return menu;
        }

        public static ToolStripMenuItem Item(string text, string icon, EventHandler click)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.Padding = new Padding(8, 7, 18, 7);
            item.Font = Ui.Font(9.5f);
            item.Click += click;
            return item;
        }
    }
}
