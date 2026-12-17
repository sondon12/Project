using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class ConfirmDialog : BaseDialog
    {
        private string _message;
        private bool _danger;
        private string _yesText;
        private string _noText;
        private string _cancelText;

        private ConfirmDialog(string title, string message, string yes, string no, string cancel, bool danger)
        {
            DialogTitle = title;
            _message = message;
            _yesText = yes;
            _noText = no;
            _cancelText = cancel;
            _danger = danger;
            Size = new Size(470, cancel == null ? 236 : 250);
            ShowCloseButton = false;
        }

        public static DialogResult Show(IWin32Window owner, string title, string message,
            string yes, string no, bool danger, string cancel)
        {
            using (ConfirmDialog d = new ConfirmDialog(title, message, yes, no, cancel, danger))
            {
                int bw = 104;
                int gap = 10;
                int x = d.Width - 24 - bw;
                FlatButton noBtn = new FlatButton(no, null, ButtonVariant.Secondary, bw, 36);
                noBtn.Location = new Point(x, d.Height - 58);
                noBtn.Click += delegate { d.DialogResult = DialogResult.No; d.Close(); };
                d.Controls.Add(noBtn);
                x -= bw + gap;

                FlatButton yesBtn = new FlatButton(yes, null, danger ? ButtonVariant.DangerSolid : ButtonVariant.Primary, bw, 36);
                yesBtn.Location = new Point(x, d.Height - 58);
                yesBtn.Click += delegate { d.DialogResult = DialogResult.Yes; d.Close(); };
                d.Controls.Add(yesBtn);
                x -= bw + gap;

                if (!string.IsNullOrEmpty(cancel))
                {
                    FlatButton cancelBtn = new FlatButton(cancel, null, ButtonVariant.Ghost, bw, 36);
                    cancelBtn.Location = new Point(x, d.Height - 58);
                    cancelBtn.Click += delegate { d.DialogResult = DialogResult.Cancel; d.Close(); };
                    d.Controls.Add(cancelBtn);
                }
                return d.ShowDialog(owner);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color accent = _danger ? Ui.Red : Ui.Accent;
            using (SolidBrush b = new SolidBrush(Ui.Soft(accent)))
            {
                g.FillEllipse(b, 24, 80, 40, 40);
            }
            Icons.Draw(g, _danger ? "warning" : "info", new Rectangle(35, 91, 18, 18), accent, 1.9f);
            Ui.DrawTextWrap(g, _message, Ui.Font(9.5f), Ui.TextSoft,
                new Rectangle(78, 78, Width - 102, Height - 148));
        }
    }

    public class InputDialog : BaseDialog
    {
        private readonly FieldBox _field;
        private readonly Label _error;
        private readonly string _label;

        private InputDialog(string title, string label, string initial)
        {
            DialogTitle = title;
            _label = label;
            Size = new Size(470, 260);
            ShowCloseButton = true;

            _field = new FieldBox(false);
            _field.SetBounds(24, 116, Width - 48, 36);
            _field.Value = initial ?? "";
            Controls.Add(_field);

            _error = new Label();
            _error.AutoSize = false;
            _error.SetBounds(24, 158, Width - 48, 18);
            _error.Font = Ui.Font(8.5f);
            _error.ForeColor = Ui.Red;
            _error.BackColor = Color.Transparent;
            _error.Text = "";
            Controls.Add(_error);

            FlatButton cancel = new FlatButton("Отмена", null, ButtonVariant.Ghost, 100, 36);
            cancel.Location = new Point(Width - 24 - 100, Height - 58);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            FlatButton ok = new FlatButton("OK", null, ButtonVariant.Primary, 100, 36);
            ok.Location = new Point(Width - 24 - 100 - 110, Height - 58);
            ok.Click += delegate { Accept(); };
            Controls.Add(ok);
        }

        public static string Show(IWin32Window owner, string title, string label, string initial)
        {
            using (InputDialog d = new InputDialog(title, label, initial))
            {
                DialogResult r = d.ShowDialog(owner);
                if (r == DialogResult.OK) return d._field.Value.Trim();
                return null;
            }
        }

        private void Accept()
        {
            if (_field.Value.Trim().Length == 0)
            {
                _field.SetError(true);
                _error.Text = "Заполните поле";
                _field.Box.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Ui.DrawText(e.Graphics, _label, Ui.Font(9f, FontStyle.Bold), Ui.TextSoft,
                new Rectangle(24, 88, Width - 48, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Accept();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    public class DbErrorDialog : BaseDialog
    {
        public string Headline = "Не удалось сохранить задачу.";
        public string Message = "Проверьте доступ к файлу БД (файл заблокирован / нет прав).";
        public string ErrorCode = "DB_LOCKED";

        private DbErrorDialog(string title)
        {
            DialogTitle = title;
            Size = new Size(560, 372);
            ShowCloseButton = false;

            FlatButton cancel = new FlatButton("Отмена", null, ButtonVariant.Secondary, 112, 38);
            cancel.Location = new Point(Width - 24 - 112, Height - 62);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            FlatButton retry = new FlatButton("Повторить", "refresh", ButtonVariant.Primary, 132, 38);
            retry.Location = new Point(Width - 24 - 112 - 12 - 132, Height - 62);
            retry.Click += delegate { DialogResult = DialogResult.Retry; Close(); };
            Controls.Add(retry);
        }

        public static DialogResult Show(IWin32Window owner, string title, string headline, string message, string code)
        {
            using (DbErrorDialog d = new DbErrorDialog(title))
            {
                d.Headline = headline;
                d.Message = message;
                d.ErrorCode = code;
                return d.ShowDialog(owner);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(Ui.RedSoft))
            {
                g.FillEllipse(b, 24, 80, 48, 48);
            }
            Icons.Draw(g, "warning", new Rectangle(38, 94, 20, 20), Ui.Red, 1.9f);
            Ui.DrawText(g, Headline, Ui.Font(13f, FontStyle.Bold), Ui.Text,
                new Rectangle(88, 82, Width - 116, 26),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            Ui.DrawTextWrap(g, Message, Ui.Font(9.5f), Ui.TextSoft,
                new Rectangle(88, 112, Width - 116, 58));

            Rectangle codeBox = new Rectangle(24, 190, Width - 48, 42);
            Ui.FillRound(g, codeBox, 8, Ui.SurfaceAlt);
            Ui.DrawText(g, "Код: ", Ui.Font(9f), Ui.Muted,
                new Rectangle(codeBox.X + 14, codeBox.Y, 44, codeBox.Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, ErrorCode, Ui.Font(9.5f, FontStyle.Bold), Ui.Red,
                new Rectangle(codeBox.X + 56, codeBox.Y, codeBox.Width - 70, codeBox.Height),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            Ui.DrawText(g, "Повторите операцию или проверьте настройки хранилища.", Ui.Font(8.5f), Ui.Muted,
                new Rectangle(24, 244, Width - 48, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 1, Height - 74, Width - 2, Height - 74);
            }
        }
    }

    public class AboutDialog : BaseDialog
    {
        public AboutDialog()
        {
            DialogTitle = "О программе";
            Size = new Size(560, 462);
            ShowCloseButton = true;

            FlatButton close = new FlatButton("Закрыть", null, ButtonVariant.Primary, 112, 36);
            close.Location = new Point(Width - 24 - 112, Height - 58);
            close.Click += delegate { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(close);

            FlatButton folder = new FlatButton("Папка проекта", "open", ButtonVariant.Secondary, 158, 36);
            folder.Location = new Point(24, Height - 58);
            folder.Click += delegate
            {
                try { System.Diagnostics.Process.Start(AppState.ProjectDirectory); }
                catch { }
            };
            Controls.Add(folder);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Ui.FillRound(g, new Rectangle(24, 78, 56, 56), 15, Ui.Accent);
            Icons.Draw(g, "cap", new Rectangle(38, 91, 28, 28), Color.White, 1.8f);
            Ui.DrawText(g, "Организатор учёбы", Ui.Font(16f, FontStyle.Bold), Ui.Text,
                new Rectangle(94, 80, Width - 120, 28),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Ui.DrawText(g, "Десктопный организатор для учебы · прототип 1.0", Ui.Font(9f), Ui.Muted,
                new Rectangle(94, 108, Width - 120, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            Ui.DrawTextWrap(g,
                "Интерактивный прототип экранных форм: расписание с абсолютными интервалами, задачи и дедлайны, конспекты, аналитика и настройки. Навигация между экранами и модальными окнами соответствует ключевым сценариям из лабораторной работы.",
                Ui.Font(9.5f), Ui.TextSoft, new Rectangle(24, 154, Width - 48, 72));

            string[] chips = new string[]
            {
                "C#", "WinForms", ".NET 8", "SQLite (план)", "GDI+"
            };
            int x = 24;
            Font chipFont = Ui.Font(8.5f, FontStyle.Bold);
            for (int i = 0; i < chips.Length; i++)
            {
                int w = Ui.MeasureText(chips[i], chipFont, 160) + 22;
                Rectangle r = new Rectangle(x, 238, w, 26);
                Ui.FillRound(g, r, 13, Ui.SurfaceAlt);
                Ui.DrawTextCenter(g, chips[i], chipFont, Ui.TextSoft, r);
                x += w + 8;
            }

            string[] lines = new string[]
            {
                "Архитектура: П1–П9, событийная шина, DTO на границах слоёв",
                "Данные прототипа: демонстрационные, хранятся в памяти",
                "Дата демонстрации: вторник, 04.11.2025",
                "Лабораторная работа №2 · Еланцев"
            };
            int y = 288;
            for (int i = 0; i < lines.Length; i++)
            {
                Icons.Draw(g, "check", new Rectangle(24, y + 3, 12, 12), Ui.Green, 2.2f);
                Ui.DrawText(g, lines[i], Ui.Font(9f), Ui.TextSoft,
                    new Rectangle(44, y, Width - 68, 20),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                y += 24;
            }

            using (Pen p = new Pen(Ui.Border, 1f))
            {
                g.DrawLine(p, 1, Height - 72, Width - 2, Height - 72);
            }
        }
    }
}
