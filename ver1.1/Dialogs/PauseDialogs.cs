using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class PauseDialog : BaseDialog
    {
        public string Reason = "phone";
        public string Comment = "";

        private readonly List<RadioRow> _rows = new List<RadioRow>();
        private readonly FieldBox _comment;

        public PauseDialog()
        {
            DialogTitle = "Пауза";
            Size = new Size(470, 452);
            ShowCloseButton = true;

            string[] labels = new string[] { "Телефон", "Позвонили", "Перерыв", "Другое" };
            string[] codes = new string[] { "phone", "called", "break", "other" };
            string[] desc = new string[] { "Отвлёкся на телефон", "Входящий звонок", "Короткий отдых", "Своя причина" };
            for (int i = 0; i < labels.Length; i++)
            {
                RadioRow row = new RadioRow();
                row.Text = labels[i];
                row.Description = desc[i];
                row.SetBounds(24, 104 + i * 44, Width - 48, 40);
                row.Tag = codes[i];
                int idx = i;
                row.SelectedChanged += delegate
                {
                    if (!row.Selected) return;
                    for (int j = 0; j < _rows.Count; j++)
                    {
                        if (j != idx) _rows[j].Selected = false;
                    }
                    Reason = (string)row.Tag;
                };
                _rows.Add(row);
                Controls.Add(row);
            }
            _rows[0].Selected = true;

            Label commentLabel = new Label();
            commentLabel.Text = "Комментарий (необязательно)";
            commentLabel.Font = Ui.Font(8.5f, FontStyle.Bold);
            commentLabel.ForeColor = Ui.TextSoft;
            commentLabel.BackColor = Color.Transparent;
            commentLabel.SetBounds(24, 284, Width - 48, 18);
            Controls.Add(commentLabel);

            _comment = new FieldBox(false);
            _comment.Placeholder = "Например: короткий звонок из деканата";
            _comment.SetBounds(24, 306, Width - 48, 36);
            Controls.Add(_comment);

            FlatButton cancel = new FlatButton("Отмена", null, ButtonVariant.Ghost, 106, 36);
            cancel.Location = new Point(Width - 24 - 106, Height - 58);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            FlatButton pause = new FlatButton("Пауза", "pause", ButtonVariant.Primary, 118, 36);
            pause.Location = new Point(Width - 24 - 106 - 10 - 118, Height - 58);
            pause.Click += delegate
            {
                Comment = _comment.Value.Trim();
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(pause);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Ui.DrawText(e.Graphics, "Почему прерываем работу?", Ui.Font(9f, FontStyle.Bold), Ui.TextSoft,
                new Rectangle(24, 76, Width - 48, 20),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    public class SubjectDialog : BaseDialog
    {
        public Subject Result;

        private readonly FieldBox _name;
        private readonly FieldBox _short;
        private readonly SelectBox _type;
        private readonly List<ColorSwatch> _swatches = new List<ColorSwatch>();
        private readonly Label _error;
        private Color _color = Ui.Accent;

        public SubjectDialog(Subject existing)
        {
            DialogTitle = existing == null ? "Новый предмет" : "Редактировать предмет";
            Size = new Size(500, 446);
            ShowCloseButton = true;

            AddLabel("Название", 76);
            _name = new FieldBox(false);
            _name.SetBounds(24, 98, Width - 48, 36);
            _name.Placeholder = "Например: Математический анализ";
            Controls.Add(_name);

            AddLabel("Короткое имя", 144);
            _short = new FieldBox(false);
            _short.SetBounds(24, 166, 210, 36);
            _short.Placeholder = "Матан";
            Controls.Add(_short);

            AddLabel("Тип", 144, 250);
            _type = new SelectBox();
            _type.SetBounds(250, 166, Width - 274, 36);
            _type.Items.AddRange(new string[] { "Вуз", "Школа", "Репетитор" });
            _type.SelectedIndex = 0;
            Controls.Add(_type);

            AddLabel("Цвет метки", 214);
            Color[] colors = new Color[]
            {
                Ui.Accent, Ui.Green, Ui.Orange, Ui.Purple, Ui.Red, Ui.Teal, Ui.Pink,
                Color.FromArgb(92, 110, 220)
            };
            for (int i = 0; i < colors.Length; i++)
            {
                ColorSwatch sw = new ColorSwatch(colors[i]);
                sw.SetBounds(24 + i * 40, 238, 32, 32);
                Color c = colors[i];
                sw.SelectedChanged += delegate
                {
                    _color = c;
                    for (int j = 0; j < _swatches.Count; j++) _swatches[j].Selected = _swatches[j] == sw;
                };
                _swatches.Add(sw);
                Controls.Add(sw);
            }
            _swatches[0].Selected = true;

            _error = new Label();
            _error.AutoSize = false;
            _error.SetBounds(24, 284, Width - 48, 18);
            _error.Font = Ui.Font(8.5f);
            _error.ForeColor = Ui.Red;
            _error.BackColor = Color.Transparent;
            Controls.Add(_error);

            FlatButton cancel = new FlatButton("Отмена", null, ButtonVariant.Ghost, 106, 36);
            cancel.Location = new Point(Width - 24 - 106, Height - 58);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            FlatButton save = new FlatButton("Сохранить", null, ButtonVariant.Primary, 124, 36);
            save.Location = new Point(Width - 24 - 106 - 10 - 124, Height - 58);
            save.Click += delegate { Accept(existing); };
            Controls.Add(save);

            if (existing != null)
            {
                _name.Value = existing.Name;
                _short.Value = existing.ShortName;
                if (existing.Type == "school") _type.SelectedIndex = 1;
                else if (existing.Type == "student_lesson") _type.SelectedIndex = 2;
                else _type.SelectedIndex = 0;
                _color = existing.Color;
                for (int i = 0; i < _swatches.Count; i++)
                {
                    ColorSwatch swatch = _swatches[i];
                    Color swatchColor = swatch.SwatchColor;
                    Color existingColor = existing.Color;
                    swatch.Selected = swatchColor.ToArgb() == existingColor.ToArgb();
                }
            }
        }

        private void AddLabel(string text, int y, int x)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = Ui.Font(8.5f, FontStyle.Bold);
            l.ForeColor = Ui.TextSoft;
            l.BackColor = Color.Transparent;
            l.SetBounds(x, y, 180, 18);
            Controls.Add(l);
        }

        private void AddLabel(string text, int y)
        {
            AddLabel(text, y, 24);
        }

        private void Accept(Subject existing)
        {
            string name = _name.Value.Trim();
            if (name.Length == 0)
            {
                _name.SetError(true);
                _error.Text = "Введите название предмета";
                _name.Box.Focus();
                return;
            }
            string shortName = _short.Value.Trim();
            if (shortName.Length == 0) shortName = name.Length > 14 ? name.Substring(0, 12) + "…" : name;
            string type = _type.SelectedIndex == 1 ? "school" : (_type.SelectedIndex == 2 ? "student_lesson" : "university");
            Result = new Subject(existing == null ? AppState.NextSubjectId() : existing.Id, name, shortName, type, _color);
            Result.CreatedAt = existing == null ? AppState.DemoToday : existing.CreatedAt;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class WindowsListDialog : BaseDialog
    {
        private readonly DayLayout _layout;

        public WindowsListDialog(DateTime date, DayLayout layout)
        {
            _layout = layout;
            DialogTitle = "Окна на " + Ui.DayShort(date.DayOfWeek) + " " + date.ToString("dd.MM.yyyy", Ui.Ru);
            Size = new Size(600, 486);
            ShowCloseButton = true;

            FlatButton close = new FlatButton("Закрыть", null, ButtonVariant.Primary, 116, 36);
            close.Location = new Point(Width - 24 - 116, Height - 58);
            close.Click += delegate { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(close);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int y = 80;
            if (_layout.Windows.Count == 0)
            {
                Icons.Draw(g, "clock", new Rectangle(Width / 2 - 18, 150, 36, 36), Color.FromArgb(205, 212, 225), 1.6f);
                Ui.DrawTextCenter(g, "Свободных окон нет", Ui.Font(11f, FontStyle.Bold), Ui.TextSoft,
                    new Rectangle(0, 198, Width, 24));
                Ui.DrawTextCenter(g, "День заполнен занятиями полностью", Ui.Font(9f), Ui.Muted,
                    new Rectangle(0, 224, Width, 22));
                return;
            }

            for (int i = 0; i < _layout.Windows.Count; i++)
            {
                TimeWindow w = _layout.Windows[i];
                if (y + 54 > Height - 80) break;
                Rectangle row = new Rectangle(24, y, Width - 48, 52);
                if (i % 2 == 0)
                {
                    Ui.FillRound(g, row, 8, Ui.SurfaceAlt);
                }
                Ui.DrawText(g, Ui.Time(w.From) + "–" + Ui.Time(w.To), Ui.Font(10.5f, FontStyle.Bold), Ui.Text,
                    new Rectangle(row.X + 14, row.Y + 6, 124, 20),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                int dw = 66;
                Rectangle pill = new Rectangle(row.X + 138, row.Y + 15, dw, 22);
                Ui.FillRound(g, pill, 11, Ui.AccentSoft);
                Ui.DrawTextCenter(g, w.Minutes + " мин", Ui.Font(8.5f, FontStyle.Bold), Ui.Accent, pill);

                Ui.DrawText(g, w.BetweenText, Ui.Font(9f), Ui.TextSoft,
                    new Rectangle(row.X + 216, row.Y + 6, row.Width - 230, 20),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                Ui.DrawText(g, Ui.Time(w.From) + " → " + Ui.Time(w.To), Ui.Font(8.5f), Ui.Muted,
                    new Rectangle(row.X + 216, row.Y + 26, row.Width - 230, 18),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                y += 58;
            }

            Ui.DrawText(g, "Свободные окна рассчитаны по абсолютным интервалам занятий.",
                Ui.Font(8.5f), Ui.Muted, new Rectangle(24, Height - 92, Width - 48, 18),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }
}
