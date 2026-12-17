using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class BaseDialog : Form
    {
        public string DialogTitle = "Диалог";
        public bool ShowCloseButton = true;

        private bool _hoverClose;
        private bool _dragging;
        private Point _dragOffset;

        public BaseDialog()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = Color.White;
            ForeColor = Ui.Text;
            Font = Ui.Font(9.5f);
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;
            DoubleBuffered = true;
            Padding = new Padding(0);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected int ContentTop
        {
            get { return 64; }
        }

        protected int FooterTop
        {
            get { return Height - 66; }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width > 20 && Height > 20)
            {
                using (GraphicsPath p = Ui.RoundRect(new Rectangle(0, 0, Width, Height), 14))
                {
                    Region = new Region(p);
                }
            }
            Invalidate();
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
            using (Pen p = new Pen(Ui.Border, 1f))
            using (GraphicsPath path = Ui.RoundRect(r, 14))
            {
                g.DrawPath(p, path);
            }
            Ui.DrawText(g, DialogTitle, Ui.Font(12f, FontStyle.Bold), Ui.Text,
                new Rectangle(24, 0, Width - 80, 58),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            if (ShowCloseButton)
            {
                Rectangle cr = CloseRect();
                if (_hoverClose)
                {
                    Ui.FillRound(g, cr, 8, Ui.RedSoft);
                }
                Icons.Draw(g, "close", new Rectangle(cr.X + 8, cr.Y + 8, 12, 12), _hoverClose ? Ui.Red : Ui.Muted, 2f);
            }

            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 1, 58, Width - 2, 58);
            }
        }

        protected Rectangle CloseRect()
        {
            return new Rectangle(Width - 44, 15, 28, 28);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hc = ShowCloseButton && CloseRect().Contains(e.Location);
            if (hc != _hoverClose)
            {
                _hoverClose = hc;
                Invalidate();
            }
            Cursor = hc ? Cursors.Hand : Cursors.Default;

            if (_dragging)
            {
                Point screen = PointToScreen(e.Location);
                Location = new Point(screen.X - _dragOffset.X, screen.Y - _dragOffset.Y);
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
            if (e.Button != MouseButtons.Left) return;
            if (ShowCloseButton && CloseRect().Contains(e.Location))
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            if (e.Y < 58)
            {
                _dragging = true;
                _dragOffset = e.Location;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected void AddFooterLine()
        {
            using (Pen p = new Pen(Ui.Border, 1f))
            {
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Invalidate();
        }
    }
}
