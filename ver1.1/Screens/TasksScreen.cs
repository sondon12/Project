using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class TasksScreen : ScreenBase
    {
        private readonly Card _toolbar;
        private readonly Card _listCard;
        private readonly Card _details;
        private readonly Card _footer;
        private readonly TaskList _list;
        private readonly FlatButton _newButton;
        private readonly FlatButton _editButton;
        private readonly FlatButton _completeButton;
        private readonly FlatButton _cancelButton;
        private readonly FlatButton _deleteButton;
        private readonly FlatButton _startButton;
        private readonly FlatButton _pauseButton;
        private readonly SearchBox _search;
        private readonly SelectBox _statusFilter;
        private readonly SelectBox _priorityFilter;
        private readonly SelectBox _subjectFilter;
        private readonly SelectBox _teacherFilter;
        private readonly SelectBox _deadlineFilter;
        private readonly Label _titleLabel;
        private readonly Label _subtitleLabel;
        private readonly Label _detailTitle;
        private readonly Label _detailMeta;
        private readonly Label _detailDesc;
        private readonly Label _detailTime;
        private readonly Label _detailReminder;
        private readonly Label _detailReason;
        private readonly Label _linkLesson;
        private readonly Label _linkNotes;
        private readonly Label _emptyLabel;
        private readonly Label _hint;
        private readonly PillLabel _priorityPill;
        private readonly ProgressBarEx _progress;

        private List<TaskItem> _filtered = new List<TaskItem>();
        private TaskItem _selected;

        public TasksScreen()
        {
            ScreenKey = "tasks";
            ScreenTitle = "Задачи";
            Padding = new Padding(22, 18, 22, 18);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 4;
            root.BackColor = Color.Transparent;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 248));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            Controls.Add(root);

            _toolbar = new Card();
            _toolbar.ShowTitle = false;
            _toolbar.Dock = DockStyle.Fill;
            _toolbar.Margin = new Padding(0, 0, 0, 10);
            root.Controls.Add(_toolbar, 0, 0);

            _listCard = new Card();
            _listCard.ShowTitle = false;
            _listCard.Dock = DockStyle.Fill;
            _listCard.Margin = new Padding(0, 0, 0, 10);
            _listCard.Padding = new Padding(1);
            root.Controls.Add(_listCard, 0, 1);

            _details = new Card();
            _details.ShowTitle = false;
            _details.Dock = DockStyle.Fill;
            _details.Margin = new Padding(0, 0, 0, 10);
            root.Controls.Add(_details, 0, 2);

            _footer = new Card();
            _footer.ShowTitle = false;
            _footer.Dock = DockStyle.Fill;
            _footer.Margin = new Padding(0);
            root.Controls.Add(_footer, 0, 3);

            _titleLabel = MakeLabel("Задачи", 14f, FontStyle.Bold, Ui.Text);
            _titleLabel.SetBounds(18, 8, 360, 26);
            _toolbar.Controls.Add(_titleLabel);

            _subtitleLabel = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _subtitleLabel.SetBounds(18, 34, 420, 18);
            _toolbar.Controls.Add(_subtitleLabel);

            _newButton = new FlatButton("Новая задача", "plus", ButtonVariant.Primary, 154, 34);
            _newButton.Click += delegate { NewTask(); };
            _toolbar.Controls.Add(_newButton);

            _search = new SearchBox();
            _search.Placeholder = "Поиск по задачам…";
            _search.SetBounds(0, 14, 210, 34);
            _search.ValueChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_search);

            Label filterLabel = MakeLabel("Фильтр", 8.5f, FontStyle.Bold, Ui.TextSoft);
            filterLabel.SetBounds(18, 58, 44, 18);
            _toolbar.Controls.Add(filterLabel);

            _statusFilter = new SelectBox();
            _statusFilter.SetBounds(64, 50, 128, 34);
            _statusFilter.Items.AddRange(new string[] { "Все статусы", "Новые", "В работе", "Завершённые", "Отменённые" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_statusFilter);

            _priorityFilter = new SelectBox();
            _priorityFilter.SetBounds(200, 50, 152, 34);
            _priorityFilter.Items.AddRange(new string[] { "Все приоритеты", "Высокий", "Средний", "Низкий" });
            _priorityFilter.SelectedIndex = 0;
            _priorityFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_priorityFilter);

            _subjectFilter = new SelectBox();
            _subjectFilter.SetBounds(362, 50, 150, 34);
            _subjectFilter.Items.Add("Все предметы");
            _subjectFilter.SelectedIndex = 0;
            _subjectFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_subjectFilter);

            _teacherFilter = new SelectBox();
            _teacherFilter.SetBounds(522, 50, 180, 34);
            _teacherFilter.Items.Add("Все преподаватели");
            _teacherFilter.SelectedIndex = 0;
            _teacherFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_teacherFilter);

            _deadlineFilter = new SelectBox();
            _deadlineFilter.SetBounds(714, 50, 152, 34);
            _deadlineFilter.Items.AddRange(new string[] { "Все дедлайны", "Просроченные", "Ближайшие 7 дней", "В этом месяце" });
            _deadlineFilter.SelectedIndex = 0;
            _deadlineFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_deadlineFilter);

            _list = new TaskList();
            _list.Dock = DockStyle.Fill;
            _list.SelectionChanged += delegate
            {
                _selected = _list.SelectedTask;
                UpdateDetails();
            };
            _list.TaskDoubleClick += delegate(TaskItem t) { EditTask(t); };
            _list.TaskToggled += delegate(TaskItem t) { ToggleTask(t); };
            _listCard.Controls.Add(_list);

            _priorityPill = new PillLabel();
            _priorityPill.SetBounds(0, 12, 150, 24);
            _details.Controls.Add(_priorityPill);

            _detailTitle = MakeLabel("", 12.5f, FontStyle.Bold, Ui.Text);
            _detailTitle.SetBounds(18, 10, 560, 26);
            _details.Controls.Add(_detailTitle);

            _detailMeta = MakeLabel("", 8.5f, FontStyle.Regular, Ui.TextSoft);
            _detailMeta.SetBounds(18, 34, 700, 18);
            _details.Controls.Add(_detailMeta);

            _detailDesc = MakeLabel("", 9f, FontStyle.Regular, Ui.TextSoft);
            _detailDesc.SetBounds(18, 56, 700, 40);
            _details.Controls.Add(_detailDesc);

            _detailTime = MakeLabel("", 9f, FontStyle.Regular, Ui.Text);
            _detailTime.SetBounds(18, 102, 520, 20);
            _details.Controls.Add(_detailTime);

            _startButton = new FlatButton("Старт", "play", ButtonVariant.Soft, 116, 32);
            _startButton.Click += delegate { StartStop(); };
            _details.Controls.Add(_startButton);

            _pauseButton = new FlatButton("Пауза", "pause", ButtonVariant.Secondary, 116, 32);
            _pauseButton.Click += delegate { PauseResume(); };
            _details.Controls.Add(_pauseButton);

            _progress = new ProgressBarEx();
            _progress.SetBounds(18, 126, 700, 7);
            _details.Controls.Add(_progress);

            _linkLesson = MakeLinkLabel("");
            _linkLesson.SetBounds(18, 142, 340, 20);
            _linkLesson.Click += delegate
            {
                if (_selected == null) return;
                Lesson l = AppState.GetLesson(_selected.LessonId);
                if (l == null) return;
                DateTime d = AppState.DemoToday.Date;
                while (AppState.DayNumber(d) != l.DayOfWeek) d = d.AddDays(1);
                Main.NavigateDay(d);
            };
            _details.Controls.Add(_linkLesson);

            _linkNotes = MakeLinkLabel("");
            _linkNotes.SetBounds(360, 142, 360, 20);
            _linkNotes.Click += delegate
            {
                if (_selected == null) return;
                Main.NavigateNotes(_selected.SubjectId);
            };
            _details.Controls.Add(_linkNotes);

            _detailReminder = MakeLabel("", 9f, FontStyle.Regular, Ui.TextSoft);
            _detailReminder.SetBounds(18, 166, 700, 20);
            _details.Controls.Add(_detailReminder);

            _detailReason = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _detailReason.SetBounds(18, 190, 700, 18);
            _details.Controls.Add(_detailReason);

            _emptyLabel = MakeLabel("Выберите задачу в списке", 10f, FontStyle.Regular, Ui.Muted);
            _emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            _emptyLabel.Dock = DockStyle.Fill;
            _details.Controls.Add(_emptyLabel);

            _editButton = new FlatButton("Редактировать", "edit", ButtonVariant.Ghost, 136, 32);
            _editButton.Location = new Point(10, 8);
            _editButton.Click += delegate { EditTask(_selected); };
            _footer.Controls.Add(_editButton);

            _completeButton = new FlatButton("Завершить", "check", ButtonVariant.Soft, 124, 32);
            _completeButton.Location = new Point(154, 8);
            _completeButton.Click += delegate { SetStatus("done"); };
            _footer.Controls.Add(_completeButton);

            _cancelButton = new FlatButton("Отменить", "close", ButtonVariant.Ghost, 112, 32);
            _cancelButton.Location = new Point(286, 8);
            _cancelButton.Click += delegate { SetStatus("cancelled"); };
            _footer.Controls.Add(_cancelButton);

            _deleteButton = new FlatButton("Удалить", "trash", ButtonVariant.Danger, 104, 32);
            _deleteButton.Location = new Point(406, 8);
            _deleteButton.Click += delegate { DeleteTask(); };
            _footer.Controls.Add(_deleteButton);

            _hint = MakeLabel("Чекбокс слева — быстро завершить задачу", 8.5f, FontStyle.Regular, Ui.Muted);
            _hint.Dock = DockStyle.Right;
            _hint.Width = 300;
            _hint.TextAlign = ContentAlignment.MiddleRight;
            _hint.Padding = new Padding(0, 0, 16, 0);
            _footer.Controls.Add(_hint);

            _toolbar.Resize += delegate { LayoutToolbar(); };
            _details.Resize += delegate { LayoutDetails(); };
            LayoutToolbar();
            LayoutDetails();
            RefreshFilters();
            RefreshList();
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

        private Label MakeLinkLabel(string text)
        {
            Label l = MakeLabel(text, 9f, FontStyle.Regular, Ui.Accent);
            l.Cursor = Cursors.Hand;
            return l;
        }

        private void LayoutToolbar()
        {
            int w = _toolbar.Width;
            if (w <= 0) return;
            _newButton.Location = new Point(w - 18 - 154, 12);
            _search.SetBounds(_newButton.Left - 10 - 210, 14, 210, 34);
        }

        private void LayoutDetails()
        {
            int w = _details.Width;
            if (w <= 0) return;
            _priorityPill.SetBounds(w - 18 - 150, 12, 150, 24);
            _detailTitle.Width = w - 200;
            _detailMeta.Width = w - 36;
            _detailDesc.Width = w - 36;
            _detailTime.Width = w - 300;
            _startButton.Location = new Point(w - 18 - 116, 98);
            _pauseButton.Location = new Point(w - 18 - 116 - 8 - 116, 98);
            _progress.Width = w - 36;
            _linkLesson.Width = Math.Max(200, (w - 36) / 2);
            _linkNotes.SetBounds(18 + _linkLesson.Width + 12, 142, Math.Max(200, (w - 36) / 2 - 12), 20);
            _detailReminder.Width = w - 36;
            _detailReason.Width = w - 36;
        }

        private void RefreshFilters()
        {
            string subject = _subjectFilter.SelectedItem;
            _subjectFilter.Items.Clear();
            _subjectFilter.Items.Add("Все предметы");
            for (int i = 0; i < AppState.Subjects.Count; i++) _subjectFilter.Items.Add(AppState.Subjects[i].Name);
            _subjectFilter.SelectedItem = subject;
            if (_subjectFilter.SelectedIndex < 0) _subjectFilter.SelectedIndex = 0;

            string teacher = _teacherFilter.SelectedItem;
            _teacherFilter.Items.Clear();
            _teacherFilter.Items.Add("Все преподаватели");
            List<string> names = new List<string>();
            for (int i = 0; i < AppState.Lessons.Count; i++)
            {
                string n = AppState.Lessons[i].Teacher;
                if (!string.IsNullOrEmpty(n) && !names.Contains(n)) names.Add(n);
            }
            names.Sort();
            for (int i = 0; i < names.Count; i++) _teacherFilter.Items.Add(names[i]);
            _teacherFilter.SelectedItem = teacher;
            if (_teacherFilter.SelectedIndex < 0) _teacherFilter.SelectedIndex = 0;
        }

        private void RefreshList()
        {
            int? status = null;
            if (_statusFilter.SelectedIndex == 1) status = 1;
            else if (_statusFilter.SelectedIndex == 2) status = 2;
            else if (_statusFilter.SelectedIndex == 3) status = 3;
            else if (_statusFilter.SelectedIndex == 4) status = 4;
            string[] statusCodes = new string[] { null, "new", "in_progress", "done", "cancelled" };

            string priority = null;
            if (_priorityFilter.SelectedIndex == 1) priority = "high";
            else if (_priorityFilter.SelectedIndex == 2) priority = "medium";
            else if (_priorityFilter.SelectedIndex == 3) priority = "low";

            int? subjectId = null;
            if (_subjectFilter.SelectedIndex > 0) subjectId = AppState.Subjects[_subjectFilter.SelectedIndex - 1].Id;
            string teacher = _teacherFilter.SelectedIndex > 0 ? _teacherFilter.SelectedItem : null;
            int deadlineMode = _deadlineFilter.SelectedIndex;
            string search = _search.Value.Trim().ToLowerInvariant();

            _filtered = new List<TaskItem>();
            for (int i = 0; i < AppState.Tasks.Count; i++)
            {
                TaskItem t = AppState.Tasks[i];
                if (status.HasValue && t.Status != statusCodes[status.Value]) continue;
                if (priority != null && t.Priority != priority) continue;
                if (subjectId.HasValue && t.SubjectId != subjectId) continue;
                if (teacher != null)
                {
                    Lesson l = AppState.GetLesson(t.LessonId);
                    if (l == null || l.Teacher != teacher) continue;
                }
                if (deadlineMode == 1 && !t.IsOverdue) continue;
                if (deadlineMode == 2)
                {
                    DateTime limit = AppState.DemoToday.AddDays(7);
                    if (t.Deadline < AppState.DemoToday || t.Deadline > limit) continue;
                }
                if (deadlineMode == 3)
                {
                    if (t.Deadline.Month != AppState.DemoToday.Month || t.Deadline.Year != AppState.DemoToday.Year) continue;
                }
                if (search.Length > 0)
                {
                    string hay = (t.Title + " " + t.Description + " " + AppState.SubjectFullName(t.SubjectId)).ToLowerInvariant();
                    if (hay.IndexOf(search) < 0) continue;
                }
                _filtered.Add(t);
            }

            _filtered.Sort(delegate(TaskItem a, TaskItem b)
            {
                int ra = StatusRank(a.Status);
                int rb = StatusRank(b.Status);
                if (ra != rb) return ra.CompareTo(rb);
                int c = a.Deadline.CompareTo(b.Deadline);
                if (c != 0) return c;
                return PriorityRank(a.Priority).CompareTo(PriorityRank(b.Priority));
            });

            _list.SetTasks(_filtered);
            _selected = _list.SelectedTask;
            UpdateDetails();
            UpdateSubtitle();
        }

        private static int StatusRank(string s)
        {
            if (s == "in_progress") return 0;
            if (s == "new") return 1;
            if (s == "done") return 2;
            return 3;
        }

        private static int PriorityRank(string p)
        {
            if (p == "high") return 0;
            if (p == "medium") return 1;
            return 2;
        }

        private void UpdateSubtitle()
        {
            int inProgress = 0;
            for (int i = 0; i < _filtered.Count; i++) if (_filtered[i].Status == "in_progress") inProgress++;
            _subtitleLabel.Text = _filtered.Count + " " + Ui.Plural(_filtered.Count, "задача", "задачи", "задач") +
                " по фильтру · " + inProgress + " в работе";
        }

        private void UpdateDetails()
        {
            TaskItem t = _selected;
            bool has = t != null;
            _emptyLabel.Visible = !has;
            _priorityPill.Visible = has;
            _detailTitle.Visible = has;
            _detailMeta.Visible = has;
            _detailDesc.Visible = has;
            _detailTime.Visible = has;
            _detailReminder.Visible = has;
            _detailReason.Visible = has;
            _linkLesson.Visible = has;
            _linkNotes.Visible = has;
            _progress.Visible = has;
            _startButton.Visible = has;
            _pauseButton.Visible = has;

            _editButton.Enabled = has;
            _completeButton.Enabled = has && t.Status != "done" && t.Status != "cancelled";
            _cancelButton.Enabled = has && t.Status != "cancelled" && t.Status != "done";
            _deleteButton.Enabled = has;

            if (!has) return;

            _detailTitle.Text = t.Title;
            _detailMeta.Text = AppState.SubjectFullName(t.SubjectId) + "   ·   Дедлайн " +
                t.Deadline.ToString("dd.MM.yyyy HH:mm", Ui.Ru) + "   ·   " + Ui.PriorityLabel(t.Priority);
            _detailDesc.Text = string.IsNullOrEmpty(t.Description) ? "Описание не заполнено." : t.Description;
            string time = "План: " + t.PlannedMinutes + " мин   ·   Факт: " + t.ActualMinutes + " мин   ·   Паузы: " +
                (t.PausedSeconds / 60) + " мин";
            if (t.Id == AppState.ActiveTaskId)
            {
                time += "   ·   Сессия: " + Ui.Timer(AppState.SessionSeconds) + (AppState.IsPaused ? " (пауза)" : "");
            }
            _detailTime.Text = time;
            _progress.Value = t.PlannedMinutes <= 0 ? 0 : (double)t.ActualMinutes / t.PlannedMinutes;
            _progress.BarColor = t.Status == "done" ? Ui.Green : (t.IsOverdue ? Ui.Red : Ui.Accent);

            Color pc = Ui.PriorityColor(t.Priority);
            _priorityPill.PillColor = pc;
            _priorityPill.PillBack = Ui.Soft(pc);
            _priorityPill.Text = Ui.PriorityLabel(t.Priority) + " приоритет";

            Lesson lesson = AppState.GetLesson(t.LessonId);
            if (lesson != null)
            {
                _linkLesson.Text = "Пара: " + AppState.SubjectName(lesson.SubjectId) + ", " +
                    Ui.DayShort((DayOfWeek)(lesson.DayOfWeek == 7 ? 0 : lesson.DayOfWeek)) + " " + Ui.Time(lesson.Start) + "  →";
                _linkLesson.ForeColor = Ui.Accent;
                _linkLesson.Cursor = Cursors.Hand;
            }
            else
            {
                _linkLesson.Text = "Пара: не привязана";
                _linkLesson.ForeColor = Ui.Muted;
                _linkLesson.Cursor = Cursors.Default;
            }
            int notes = 0;
            for (int i = 0; i < AppState.Notes.Count; i++) if (AppState.Notes[i].SubjectId == t.SubjectId) notes++;
            _linkNotes.Text = "Заметки: " + notes + " " + Ui.Plural(notes, "шт.", "шт.", "шт.") + "  →";
            _linkNotes.ForeColor = notes > 0 ? Ui.Accent : Ui.Muted;
            _linkNotes.Cursor = notes > 0 ? Cursors.Hand : Cursors.Default;

            _detailReminder.Text = t.RemindMinutes > 0
                ? "Напоминание: за " + t.RemindMinutes + " мин до дедлайна"
                : "Напоминание выключено";
            _detailReason.Text = "Динамический приоритет " + t.DynamicPriority.ToString("0.0", Ui.Ru) +
                (string.IsNullOrEmpty(t.PriorityReason) ? "" : " · " + t.PriorityReason);

            bool active = t.Id == AppState.ActiveTaskId;
            if (active)
            {
                _startButton.Text = "Стоп";
                _startButton.IconName = "stop";
                _startButton.Variant = ButtonVariant.Danger;
                _pauseButton.Enabled = true;
                _pauseButton.Text = AppState.IsPaused ? "Продолжить" : "Пауза";
                _pauseButton.IconName = AppState.IsPaused ? "play" : "pause";
            }
            else
            {
                _startButton.Text = "Старт";
                _startButton.IconName = "play";
                _startButton.Variant = ButtonVariant.Soft;
                _pauseButton.Enabled = false;
                _pauseButton.Text = "Пауза";
                _pauseButton.IconName = "pause";
            }
            _startButton.Invalidate();
            _pauseButton.Invalidate();
        }

        public void NewTask()
        {
            using (TaskDialog d = new TaskDialog(null))
            {
                if (d.ShowDialog(FindForm()) == DialogResult.OK && d.Result != null)
                {
                    RefreshList();
                    _list.SelectTask(d.Result.Id);
                    _selected = d.Result;
                    UpdateDetails();
                    UpdateSubtitle();
                    Main.DataChanged();
                    Main.ShowToast("Задача создана", d.Result.Title + " · до " + d.Result.Deadline.ToString("dd.MM HH:mm", Ui.Ru), null);
                }
            }
        }

        private void EditTask(TaskItem task)
        {
            if (task == null) return;
            using (TaskDialog d = new TaskDialog(task))
            {
                if (d.ShowDialog(FindForm()) == DialogResult.OK && d.Result != null)
                {
                    RefreshList();
                    _list.SelectTask(d.Result.Id);
                    _selected = d.Result;
                    UpdateDetails();
                    UpdateSubtitle();
                    Main.DataChanged();
                    Main.ShowToast("Задача обновлена", d.Result.Title, null);
                }
            }
        }

        private void ToggleTask(TaskItem task)
        {
            if (task == null) return;
            if (task.Status == "done")
            {
                task.Status = "new";
                Main.ShowToast("Задача возвращена", task.Title, null);
            }
            else
            {
                task.Status = "done";
                if (AppState.ActiveTaskId == task.Id) AppState.StopActiveTask();
                Main.ShowToast("Задача завершена", task.Title, null);
            }
            RefreshList();
            Main.DataChanged();
        }

        private void SetStatus(string status)
        {
            if (_selected == null) return;
            _selected.Status = status;
            if (AppState.ActiveTaskId == _selected.Id && (status == "done" || status == "cancelled"))
            {
                AppState.StopActiveTask();
            }
            RefreshList();
            Main.DataChanged();
            Main.ShowToast(status == "done" ? "Задача завершена" : "Задача отменена", _selected.Title, null);
        }

        private void DeleteTask()
        {
            if (_selected == null) return;
            DialogResult r = ConfirmDialog.Show(FindForm(), "Удалить задачу?",
                "Задача «" + _selected.Title + "» будет удалена без возможности восстановления.",
                "Удалить", "Отмена", true, null);
            if (r != DialogResult.Yes) return;
            TaskItem t = _selected;
            if (AppState.ActiveTaskId == t.Id) AppState.StopActiveTask();
            AppState.Tasks.Remove(t);
            _selected = null;
            RefreshList();
            Main.DataChanged();
            Main.ShowToast("Задача удалена", t.Title, null);
        }

        private void StartStop()
        {
            if (_selected == null) return;
            if (AppState.ActiveTaskId == _selected.Id)
            {
                AppState.StopActiveTask();
                Main.ShowToast("Таймер остановлен", "Время записано в задачу", null);
            }
            else
            {
                AppState.StartTask(_selected);
                Main.ShowToast("Таймер запущен", _selected.Title, null);
            }
            _list.Invalidate();
            UpdateDetails();
            Main.RefreshSidebar();
            Main.DataChanged();
        }

        private void PauseResume()
        {
            if (_selected == null || AppState.ActiveTaskId != _selected.Id) return;
            if (AppState.IsPaused)
            {
                AppState.ResumeActiveTask();
                Main.ShowToast("Работа продолжена", _selected.Title, null);
            }
            else
            {
                using (PauseDialog d = new PauseDialog())
                {
                    if (d.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        AppState.PauseActiveTask(d.Reason);
                        Main.ShowToast("Пауза", Ui.PauseReasonLabel(d.Reason) +
                            (string.IsNullOrEmpty(d.Comment) ? "" : " · " + d.Comment), null);
                    }
                }
            }
            _list.Invalidate();
            UpdateDetails();
            Main.RefreshSidebar();
        }

        public void SelectTask(int id)
        {
            _list.SelectTask(id);
            _selected = _list.SelectedTask;
            UpdateDetails();
        }

        public void Tick()
        {
            if (_selected != null && _selected.Id == AppState.ActiveTaskId)
            {
                UpdateDetails();
            }
            _list.Invalidate();
        }

        public override void OnActivated()
        {
            RefreshFilters();
            RefreshList();
        }

        public override void OnDataChanged()
        {
            RefreshFilters();
            RefreshList();
        }
    }
}
