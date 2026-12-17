using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class ToastForm : Form
    {
        public string Headline = "Курсовая по БД";
        public string Message = "Дедлайн 15.11 18:00";
        public Action OpenAction;

        private readonly Timer _slide;
        private readonly Timer _life;
        private int _targetX;
        private int _ticks;
        private bool _hoverClose;
        private FlatButton _openButton;

        public ToastForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(392, 158);
            BackColor = Color.White;
            Opacity = 0;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;

            _openButton = new FlatButton("Открыть задачу", null, ButtonVariant.Soft, 146, 32);
            _openButton.Location = new Point((Width - 146) / 2, Height - 44);
            _openButton.Click += delegate
            {
                if (OpenAction != null) OpenAction();
                CloseToast();
            };
            Controls.Add(_openButton);

            _slide = new Timer();
            _slide.Interval = 16;
            _slide.Tick += SlideTick;

            _life = new Timer();
            _life.Interval = 1000;
            _life.Tick += delegate
            {
                _ticks++;
                if (_ticks >= 9) CloseToast();
            };
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000;
                return cp;
            }
        }

        public void ShowToast()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            _targetX = wa.Right - Width - 22;
            Location = new Point(wa.Right - 4, wa.Bottom - Height - 22);
            Opacity = 0;
            Show();
            _slide.Start();
            _life.Start();
        }

        private void SlideTick(object sender, EventArgs e)
        {
            int x = Location.X;
            if (x > _targetX)
            {
                x -= Math.Max(10, (x - _targetX) / 3);
                if (x < _targetX) x = _targetX;
                Location = new Point(x, Location.Y);
            }
            if (Opacity < 1) Opacity = Math.Min(1, Opacity + 0.16);
            if (x <= _targetX && Opacity >= 1)
            {
                _slide.Stop();
            }
        }

        public void CloseToast()
        {
            _slide.Stop();
            _life.Stop();
            Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (SolidBrush b = new SolidBrush(Color.White))
            {
                g.FillRectangle(b, ClientRectangle);
            }
            using (GraphicsPath path = Ui.RoundRect(r, 14))
            {
                using (SolidBrush b = new SolidBrush(Color.White))
                {
                    g.FillPath(b, path);
                }
                using (Pen p = new Pen(Ui.BorderStrong, 1f))
                {
                    g.DrawPath(p, path);
                }
            }
            using (GraphicsPath bar = Ui.RoundRect(new Rectangle(0, 14, 4, Height - 28), 2))
            using (SolidBrush b = new SolidBrush(Ui.Accent))
            {
                g.FillPath(b, bar);
            }

            using (SolidBrush b = new SolidBrush(Ui.AccentSoft))
            {
                g.FillEllipse(b, 22, 20, 30, 30);
            }
            Icons.Draw(g, "bell", new Rectangle(30, 28, 14, 14), Ui.Accent, 1.9f);

            Ui.DrawText(g, "Организатор учёбы", Ui.Font(9f, FontStyle.Bold), Ui.TextSoft,
                new Rectangle(62, 20, 240, 16),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            Rectangle cr = CloseRect();
            if (_hoverClose) Ui.FillRound(g, cr, 8, Ui.RedSoft);
            Icons.Draw(g, "close", new Rectangle(cr.X + 6, cr.Y + 6, 10, 10), _hoverClose ? Ui.Red : Ui.Muted, 2f);

            Ui.DrawText(g, Headline, Ui.Font(12.5f, FontStyle.Bold), Ui.Text,
                new Rectangle(22, 56, Width - 54, 24),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            Ui.DrawText(g, Message, Ui.Font(9f), Ui.TextSoft,
                new Rectangle(22, 82, Width - 54, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 20, Height - 58, Width - 20, Height - 58);
            }
        }

        private Rectangle CloseRect()
        {
            return new Rectangle(Width - 38, 18, 24, 24);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hc = CloseRect().Contains(e.Location);
            if (hc != _hoverClose)
            {
                _hoverClose = hc;
                Cursor = hc ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverClose = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (CloseRect().Contains(e.Location)) CloseToast();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _slide.Dispose();
            _life.Dispose();
        }
    }
}
