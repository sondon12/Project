using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class DayScreen : ScreenBase
    {
        private readonly Card _toolbar;
        private readonly Card _content;
        private readonly Card _footer;
        private readonly DayGrid _grid;
        private readonly CheckRow _extraCheck;
        private readonly FlatButton _prev;
        private readonly FlatButton _next;
        private readonly FlatButton _weekButton;
        private readonly FlatButton _windowsButton;
        private readonly Label _dateLabel;
        private readonly Label _parityLabel;
        private readonly Label _summary;
        private readonly Label _hint;
        private readonly SegmentedControl _parity;

        private DateTime _date = AppState.DemoToday;
        private bool _odd = AppState.IsOddWeek(AppState.DemoToday);

        public DayScreen()
        {
            ScreenKey = "day";
            ScreenTitle = "Расписание на день";
            Padding = new Padding(22, 18, 22, 18);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Color.Transparent;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            Controls.Add(root);

            _toolbar = new Card();
            _toolbar.ShowTitle = false;
            _toolbar.Dock = DockStyle.Fill;
            _toolbar.Margin = new Padding(0, 0, 0, 10);
            root.Controls.Add(_toolbar, 0, 0);

            _content = new Card();
            _content.ShowTitle = false;
            _content.Dock = DockStyle.Fill;
            _content.Margin = new Padding(0, 0, 0, 10);
            _content.Padding = new Padding(1);
            root.Controls.Add(_content, 0, 1);

            _footer = new Card();
            _footer.ShowTitle = false;
            _footer.Dock = DockStyle.Fill;
            _footer.Margin = new Padding(0);
            root.Controls.Add(_footer, 0, 2);

            _extraCheck = new CheckRow();
            _extraCheck.Text = "Кружки и доп. занятия";
            _extraCheck.SetBounds(18, 26, 226, 24);
            _extraCheck.SetCheckedSilent(true);
            _extraCheck.CheckedChanged += delegate
            {
                _grid.IncludeExtra = _extraCheck.Checked;
                _grid.Invalidate();
                UpdateSummary();
            };
            _toolbar.Controls.Add(_extraCheck);

            _prev = new FlatButton("", "chevron-left", ButtonVariant.Secondary, 34, 34);
            _prev.Click += delegate { ChangeDay(-1); };
            _toolbar.Controls.Add(_prev);

            _dateLabel = new Label();
            _dateLabel.Font = Ui.Font(11f, FontStyle.Bold);
            _dateLabel.ForeColor = Ui.Text;
            _dateLabel.BackColor = Color.Transparent;
            _dateLabel.TextAlign = ContentAlignment.MiddleCenter;
            _toolbar.Controls.Add(_dateLabel);

            _next = new FlatButton("", "chevron-right", ButtonVariant.Secondary, 34, 34);
            _next.Click += delegate { ChangeDay(1); };
            _toolbar.Controls.Add(_next);

            _parityLabel = new Label();
            _parityLabel.Text = "Чётность";
            _parityLabel.Font = Ui.Font(8.5f, FontStyle.Bold);
            _parityLabel.ForeColor = Ui.TextSoft;
            _parityLabel.BackColor = Color.Transparent;
            _parityLabel.TextAlign = ContentAlignment.MiddleLeft;
            _toolbar.Controls.Add(_parityLabel);

            _parity = new SegmentedControl();
            _parity.Options.AddRange(new string[] { "Нечёт", "Чёт" });
            _parity.Strong = true;
            _parity.SetSelectedSilent(_odd ? 0 : 1);
            _parity.SelectedIndexChanged += delegate
            {
                _odd = _parity.SelectedIndex == 0;
                _grid.OddParity = _odd;
                _grid.Invalidate();
                UpdateSummary();
            };
            _toolbar.Controls.Add(_parity);

            _weekButton = new FlatButton("Неделя", "calendar", ButtonVariant.Secondary, 86, 34);
            _weekButton.Click += delegate { Main.OpenSchedule(_date); };
            _toolbar.Controls.Add(_weekButton);

            _grid = new DayGrid();
            _grid.Dock = DockStyle.Fill;
            _grid.Date = _date;
            _grid.OddParity = _odd;
            _grid.IncludeExtra = true;
            _grid.LessonActivated += delegate(Lesson l) { EditLesson(l); };
            _grid.WindowActivated += delegate { ShowWindows(); };
            _content.Controls.Add(_grid);

            _summary = new Label();
            _summary.Font = Ui.Font(9f, FontStyle.Bold);
            _summary.ForeColor = Ui.Text;
            _summary.BackColor = Color.Transparent;
            _summary.TextAlign = ContentAlignment.MiddleLeft;
            _summary.SetBounds(18, 0, 420, 48);
            _footer.Controls.Add(_summary);

            _windowsButton = new FlatButton("Показать окна списком", "clock", ButtonVariant.Soft, 208, 32);
            _windowsButton.Location = new Point(430, 8);
            _windowsButton.Click += delegate { ShowWindows(); };
            _footer.Controls.Add(_windowsButton);

            _hint = new Label();
            _hint.Text = "Двойной клик по «Свободно» — список окон";
            _hint.Font = Ui.Font(8.5f);
            _hint.ForeColor = Ui.Muted;
            _hint.BackColor = Color.Transparent;
            _hint.TextAlign = ContentAlignment.MiddleRight;
            _hint.Dock = DockStyle.Right;
            _hint.Width = 280;
            _hint.Padding = new Padding(0, 0, 16, 0);
            _footer.Controls.Add(_hint);

            _toolbar.Resize += delegate { LayoutToolbar(); };
            LayoutToolbar();
            UpdateAll();
        }

        private void LayoutToolbar()
        {
            int w = _toolbar.Width;
            if (w <= 0) return;
            _weekButton.Location = new Point(w - 18 - 86, 21);
            _parity.SetBounds(_weekButton.Left - 10 - 170, 21, 170, 34);
            _parityLabel.SetBounds(_parity.Left - 68, 21, 62, 34);

            int center = w / 2;
            _dateLabel.SetBounds(center - 110, 0, 220, 76);
            _prev.Location = new Point(center - 110 - 8 - 34, 21);
            _next.Location = new Point(center + 110 + 8, 21);
        }

        private void ChangeDay(int delta)
        {
            _date = _date.AddDays(delta);
            _odd = AppState.IsOddWeek(_date);
            _parity.SetSelectedSilent(_odd ? 0 : 1);
            _grid.Date = _date;
            _grid.OddParity = _odd;
            _grid.SelectedLessonId = null;
            UpdateAll();
        }

        public void ShowDate(DateTime date)
        {
            _date = date.Date;
            _odd = AppState.IsOddWeek(_date);
            _parity.SetSelectedSilent(_odd ? 0 : 1);
            _grid.Date = _date;
            _grid.OddParity = _odd;
            _grid.SelectedLessonId = null;
            UpdateAll();
        }

        private void UpdateAll()
        {
            _dateLabel.Text = Ui.DayFull(_date.DayOfWeek) + ", " + _date.ToString("dd.MM.yyyy", Ui.Ru);
            _grid.Invalidate();
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            DayLayout layout = AppState.BuildDayLayout(_date, _odd, _extraCheck.Checked,
                new TimeSpan(8, 0, 0), new TimeSpan(20, 0, 0));
            _summary.Text = "Итого занято: " + Ui.Duration(layout.BusyMinutes) + "   ·   Окон: " +
                layout.Windows.Count + " (" + Ui.Duration(layout.WindowMinutes) + ")";
        }

        private void ShowWindows()
        {
            DayLayout layout = AppState.BuildDayLayout(_date, _odd, _extraCheck.Checked,
                new TimeSpan(8, 0, 0), new TimeSpan(20, 0, 0));
            using (WindowsListDialog d = new WindowsListDialog(_date, layout))
            {
                d.ShowDialog(FindForm());
            }
        }

        private void EditLesson(Lesson lesson)
        {
            using (LessonDialog d = new LessonDialog(lesson))
            {
                if (d.ShowDialog(FindForm()) == DialogResult.OK && d.Result != null)
                {
                    _grid.Invalidate();
                    UpdateSummary();
                    Main.DataChanged();
                    Main.ShowToast("Пара обновлена", AppState.SubjectName(d.Result.SubjectId) + " · " + Ui.Time(d.Result.Start), null);
                }
            }
        }

        public override void OnDataChanged()
        {
            _grid.Invalidate();
            UpdateSummary();
        }

        public override void OnActivated()
        {
            _grid.Invalidate();
            UpdateSummary();
        }
    }
}
