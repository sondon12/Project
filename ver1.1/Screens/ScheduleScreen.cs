using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class ScheduleScreen : ScreenBase
    {
        private readonly Card _toolbar;
        private readonly Card _content;
        private readonly Card _footer;
        private readonly WeekGrid _grid;
        private readonly Label _weekLabel;
        private readonly Label _subLabel;
        private readonly Label _parityLabel;
        private readonly FlatButton _prev;
        private readonly FlatButton _current;
        private readonly FlatButton _next;
        private readonly FlatButton _dayButton;
        private readonly FlatButton _addButton;
        private readonly FlatButton _editButton;
        private readonly FlatButton _deleteButton;
        private readonly FlatButton _moveButton;
        private readonly SelectBox _subjectFilter;
        private readonly SelectBox _typeFilter;
        private readonly SearchBox _search;
        private readonly SegmentedControl _parity;
        private readonly Label _footerHint;
        private readonly ToolTip _tip;

        private DateTime _weekStart = AppState.InitialWeekStart;
        private bool _odd = AppState.IsOddWeek(AppState.InitialWeekStart);

        public ScheduleScreen()
        {
            ScreenKey = "schedule";
            ScreenTitle = "Расписание";
            Padding = new Padding(22, 18, 22, 18);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Color.Transparent;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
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

            IconView icon = new IconView();
            icon.IconName = "calendar";
            icon.IconColor = Ui.Accent;
            icon.SetBounds(18, 18, 20, 20);
            _toolbar.Controls.Add(icon);

            _weekLabel = MakeLabel("", 12f, FontStyle.Bold, Ui.Text);
            _weekLabel.SetBounds(46, 8, 420, 26);
            _toolbar.Controls.Add(_weekLabel);

            _subLabel = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _subLabel.SetBounds(46, 33, 420, 18);
            _toolbar.Controls.Add(_subLabel);

            _search = new SearchBox();
            _search.Placeholder = "Поиск по паре, аудитории…";
            _search.SetBounds(460, 16, 180, 34);
            _search.ValueChanged += delegate
            {
                _grid.Search = _search.Value;
                _grid.Invalidate();
                UpdateSubLabel();
            };
            _toolbar.Controls.Add(_search);

            _prev = new FlatButton("", "chevron-left", ButtonVariant.Secondary, 34, 34);
            _prev.Click += delegate { ChangeWeek(-7); };
            _toolbar.Controls.Add(_prev);

            _current = new FlatButton("Текущая", null, ButtonVariant.Secondary, 92, 34);
            _current.Click += delegate { SetWeek(AppState.InitialWeekStart); };
            _toolbar.Controls.Add(_current);

            _next = new FlatButton("", "chevron-right", ButtonVariant.Secondary, 34, 34);
            _next.Click += delegate { ChangeWeek(7); };
            _toolbar.Controls.Add(_next);

            Label subjectLabel = MakeLabel("Предмет", 8.5f, FontStyle.Bold, Ui.TextSoft);
            subjectLabel.SetBounds(18, 58, 60, 18);
            _toolbar.Controls.Add(subjectLabel);

            _subjectFilter = new SelectBox();
            _subjectFilter.SetBounds(78, 50, 150, 34);
            _subjectFilter.Items.Add("Все предметы");
            for (int i = 0; i < AppState.Subjects.Count; i++) _subjectFilter.Items.Add(AppState.Subjects[i].Name);
            _subjectFilter.SelectedIndex = 0;
            _subjectFilter.SelectedIndexChanged += delegate
            {
                int idx = _subjectFilter.SelectedIndex;
                _grid.FilterSubjectId = idx <= 0 ? (int?)null : AppState.Subjects[idx - 1].Id;
                _grid.Invalidate();
                UpdateSubLabel();
            };
            _toolbar.Controls.Add(_subjectFilter);

            Label typeLabel = MakeLabel("Тип", 8.5f, FontStyle.Bold, Ui.TextSoft);
            typeLabel.SetBounds(240, 58, 36, 18);
            _toolbar.Controls.Add(typeLabel);

            _typeFilter = new SelectBox();
            _typeFilter.SetBounds(282, 50, 130, 34);
            _typeFilter.Items.AddRange(new string[] { "Все типы", "Лекция", "Практика", "Лабораторная", "Экзамен", "Урок", "Кружок" });
            _typeFilter.SelectedIndex = 0;
            _typeFilter.SelectedIndexChanged += delegate
            {
                string[] codes = new string[] { "all", "lecture", "seminar", "lab", "exam", "lesson", "extra" };
                int idx = _typeFilter.SelectedIndex;
                _grid.FilterType = idx >= 0 && idx < codes.Length ? codes[idx] : "all";
                _grid.Invalidate();
                UpdateSubLabel();
            };
            _toolbar.Controls.Add(_typeFilter);

            _parityLabel = MakeLabel("Чётность", 8.5f, FontStyle.Bold, Ui.TextSoft);
            _toolbar.Controls.Add(_parityLabel);

            _parity = new SegmentedControl();
            _parity.Options.AddRange(new string[] { "Нечётная", "Чётная" });
            _parity.Strong = true;
            _parity.SetSelectedSilent(_odd ? 0 : 1);
            _parity.SelectedIndexChanged += delegate
            {
                _odd = _parity.SelectedIndex == 0;
                _grid.OddParity = _odd;
                _grid.Invalidate();
                UpdateSubLabel();
            };
            _toolbar.Controls.Add(_parity);

            _dayButton = new FlatButton("День", "calendar", ButtonVariant.Secondary, 86, 34);
            _dayButton.Click += delegate
            {
                DateTime d = AppState.DemoToday;
                if (d < _weekStart.Date || d >= _weekStart.Date.AddDays(7)) d = _weekStart;
                Main.NavigateDay(d);
            };
            _toolbar.Controls.Add(_dayButton);

            _grid = new WeekGrid();
            _grid.Dock = DockStyle.Fill;
            _grid.WeekStart = _weekStart;
            _grid.OddParity = _odd;
            _grid.LessonActivated += delegate(LessonOccurrence o) { EditLesson(o); };
            _grid.SelectionChanged += delegate { UpdateButtons(); };
            _grid.SlotActivated += delegate(DateTime date, TimeSpan time) { NewLesson(date, time); };
            _grid.DayActivated += delegate(DateTime date) { Main.NavigateDay(date); };
            _content.Controls.Add(_grid);

            _addButton = new FlatButton("Добавить", "plus", ButtonVariant.Soft, 112, 32);
            _addButton.Location = new Point(10, 8);
            _addButton.Click += delegate { NewLesson(_weekStart, new TimeSpan(8, 30, 0)); };
            _footer.Controls.Add(_addButton);

            _editButton = new FlatButton("Изменить", "edit", ButtonVariant.Ghost, 106, 32);
            _editButton.Location = new Point(130, 8);
            _editButton.Click += delegate { EditLesson(_grid.SelectedOccurrence); };
            _footer.Controls.Add(_editButton);

            _deleteButton = new FlatButton("Удалить", "trash", ButtonVariant.Danger, 98, 32);
            _deleteButton.Location = new Point(244, 8);
            _deleteButton.Click += delegate { DeleteLesson(_grid.SelectedOccurrence); };
            _footer.Controls.Add(_deleteButton);

            _moveButton = new FlatButton("Перенести / отменить", "refresh", ButtonVariant.Ghost, 196, 32);
            _moveButton.Location = new Point(350, 8);
            _moveButton.Click += delegate { ShowMoveMenu(); };
            _footer.Controls.Add(_moveButton);

            _footerHint = MakeLabel("Двойной клик по паре — редактирование", 8.5f, FontStyle.Regular, Ui.Muted);
            _footerHint.Dock = DockStyle.Right;
            _footerHint.Width = 280;
            _footerHint.TextAlign = ContentAlignment.MiddleRight;
            _footerHint.Padding = new Padding(0, 0, 16, 0);
            _footer.Controls.Add(_footerHint);

            _tip = new ToolTip();
            _tip.SetToolTip(_prev, "Предыдущая неделя");
            _tip.SetToolTip(_next, "Следующая неделя");
            _tip.SetToolTip(_current, "Перейти к текущей неделе");
            _tip.SetToolTip(_dayButton, "Открыть расписание на день");
            _tip.SetToolTip(_search, "Поиск по предмету, аудитории, преподавателю");

            _toolbar.Resize += delegate { LayoutToolbar(); };
            LayoutToolbar();
            UpdateAll();
        }

        private Label MakeLabel(string text, float size, FontStyle style, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = Ui.Font(size, style);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleLeft;
            return l;
        }

        private void LayoutToolbar()
        {
            int w = _toolbar.Width;
            if (w <= 0) return;
            _next.Location = new Point(w - 18 - 34, 12);
            _current.Location = new Point(_next.Left - 8 - 92, 12);
            _prev.Location = new Point(_current.Left - 8 - 34, 12);

            _dayButton.Location = new Point(w - 18 - 86, 50);
            _parity.SetBounds(_dayButton.Left - 10 - 190, 50, 190, 34);
            _parityLabel.SetBounds(_parity.Left - 72, 58, 66, 18);

            int searchW = Math.Max(120, _prev.Left - 16 - 460);
            if (searchW > 210) searchW = 210;
            _search.SetBounds(460, 16, searchW, 34);
        }

        private void ChangeWeek(int days)
        {
            SetWeek(_weekStart.AddDays(days));
        }

        private void SetWeek(DateTime weekStart)
        {
            _weekStart = AppState.GetWeekStart(weekStart);
            _odd = AppState.IsOddWeek(_weekStart);
            _parity.SetSelectedSilent(_odd ? 0 : 1);
            _grid.WeekStart = _weekStart;
            _grid.OddParity = _odd;
            _grid.SelectedLessonId = null;
            UpdateAll();
        }

        private void UpdateAll()
        {
            _weekLabel.Text = "Неделя " + Ui.ShortDateNoYear(_weekStart) + " – " + Ui.ShortDate(_weekStart.AddDays(6));
            UpdateSubLabel();
            UpdateButtons();
            _grid.Invalidate();
        }

        private void UpdateSubLabel()
        {
            int n = AppState.GetWeekLessons(_weekStart, _odd, _grid.FilterSubjectId, _grid.FilterType, _grid.Search).Count;
            _subLabel.Text = AppState.IsoWeek(_weekStart) + "-я учебная неделя · " + n + " " +
                Ui.Plural(n, "занятие", "занятия", "занятий") + " · " + (_odd ? "нечётная" : "чётная");
        }

        private void UpdateButtons()
        {
            bool has = _grid.SelectedOccurrence != null;
            _editButton.Enabled = has;
            _deleteButton.Enabled = has;
            _moveButton.Enabled = has;
        }

        private void NewLesson(DateTime date, TimeSpan start)
        {
            using (LessonDialog d = new LessonDialog(null))
            {
                d.SetInitial(AppState.DayNumber(date), start);
                if (d.ShowDialog(FindForm()) == DialogResult.OK && d.Result != null)
                {
                    _weekStart = AppState.GetWeekStart(date);
                    _odd = AppState.IsOddWeek(_weekStart);
                    _parity.SetSelectedSilent(_odd ? 0 : 1);
                    _grid.WeekStart = _weekStart;
                    _grid.OddParity = _odd;
                    _grid.SelectedLessonId = d.Result.Id;
                    UpdateAll();
                    Main.DataChanged();
                    Main.ShowToast("Пара добавлена", AppState.SubjectName(d.Result.SubjectId) + " · " +
                        Ui.DayShort((DayOfWeek)(d.Result.DayOfWeek == 7 ? 0 : d.Result.DayOfWeek)) + " " + Ui.Time(d.Result.Start), null);
                }
            }
        }

        private void EditLesson(LessonOccurrence occurrence)
        {
            if (occurrence == null) return;
            using (LessonDialog d = new LessonDialog(occurrence.Lesson))
            {
                if (d.ShowDialog(FindForm()) == DialogResult.OK && d.Result != null)
                {
                    _grid.SelectedLessonId = d.Result.Id;
                    UpdateAll();
                    Main.DataChanged();
                    Main.ShowToast("Пара обновлена", AppState.SubjectName(d.Result.SubjectId) + " · " +
                        Ui.DayShort((DayOfWeek)(d.Result.DayOfWeek == 7 ? 0 : d.Result.DayOfWeek)) + " " + Ui.Time(d.Result.Start), null);
                }
            }
        }

        private void DeleteLesson(LessonOccurrence occurrence)
        {
            if (occurrence == null) return;
            DialogResult r = ConfirmDialog.Show(FindForm(), "Удалить пару?",
                "Пара «" + AppState.SubjectFullName(occurrence.Lesson.SubjectId) + "» " +
                Ui.DayShort(occurrence.Date.DayOfWeek) + " " + Ui.Time(occurrence.Lesson.Start) +
                " будет удалена из расписания во всех неделях. Задачи и заметки останутся, но потеряют привязку к паре.",
                "Удалить", "Отмена", true, null);
            if (r != DialogResult.Yes) return;
            int id = occurrence.Lesson.Id;
            AppState.Lessons.Remove(occurrence.Lesson);
            for (int i = 0; i < AppState.Tasks.Count; i++)
                if (AppState.Tasks[i].LessonId == id) AppState.Tasks[i].LessonId = null;
            for (int i = 0; i < AppState.Notes.Count; i++)
                if (AppState.Notes[i].LessonId == id) AppState.Notes[i].LessonId = null;
            _grid.SelectedLessonId = null;
            UpdateAll();
            Main.DataChanged();
            Main.ShowToast("Пара удалена", "Расписание обновлено", null);
        }

        private void ShowMoveMenu()
        {
            LessonOccurrence o = _grid.SelectedOccurrence;
            if (o == null) return;
            ContextMenuStrip menu = UiMenu.Create();
            menu.Items.Add(UiMenu.Item("Изменить время / день", "edit", delegate { EditLesson(o); }));
            menu.Items.Add(UiMenu.Item("Отменить это занятие", "close", delegate
            {
                AppState.CancelOccurrence(o.Lesson.Id, o.Date);
                _grid.SelectedLessonId = null;
                UpdateAll();
                Main.DataChanged();
                Main.ShowToast("Занятие отменено", Ui.DayShort(o.Date.DayOfWeek) + " " + Ui.ShortDate(o.Date) + " · " +
                    AppState.SubjectName(o.Lesson.SubjectId), null);
            }));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(UiMenu.Item("Вернуть отменённые на неделе", "refresh", delegate
            {
                int n = AppState.RestoreWeekOccurrences(_weekStart);
                UpdateAll();
                Main.DataChanged();
                Main.ShowToast("Восстановлено занятий: " + n, "Отмены на неделе сброшены", null);
            }));
            menu.Show(_moveButton, new Point(0, _moveButton.Height + 4));
        }

        public void ShowWeek(DateTime date)
        {
            SetWeek(date);
        }

        public void FilterBySubject(int? subjectId)
        {
            int idx = 0;
            if (subjectId.HasValue)
            {
                for (int i = 0; i < AppState.Subjects.Count; i++)
                {
                    if (AppState.Subjects[i].Id == subjectId.Value) { idx = i + 1; break; }
                }
            }
            _subjectFilter.SelectedIndex = idx;
        }

        public void NewLessonDefault()
        {
            DateTime date = AppState.DemoToday;
            if (date < _weekStart.Date || date >= _weekStart.Date.AddDays(7)) date = _weekStart;
            NewLesson(date, new TimeSpan(8, 30, 0));
        }

        public override void OnDataChanged()
        {
            UpdateAll();
        }

        public override void OnActivated()
        {
            UpdateAll();
        }
    }
}
