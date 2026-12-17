using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class TaskDialog : BaseDialog
    {
        public TaskItem Result;

        private readonly FieldBox _title;
        private readonly FieldBox _description;
        private readonly SelectBox _subject;
        private readonly SelectBox _priority;
        private readonly SelectBox _lesson;
        private readonly DateBox _date;
        private readonly SelectBox _time;
        private readonly FieldBox _plan;
        private readonly CheckRow _remindCheck;
        private readonly SelectBox _remind;
        private readonly Label _error;

        private readonly List<int?> _subjectIds = new List<int?>();
        private readonly List<int?> _lessonIds = new List<int?>();
        private readonly TaskItem _existing;

        public TaskDialog(TaskItem existing)
        {
            _existing = existing;
            DialogTitle = existing == null ? "Новая задача" : "Редактировать задачу";
            Size = new Size(620, 636);
            ShowCloseButton = true;

            AddLabel("Название *", 72, 24);
            _title = new FieldBox(false);
            _title.Placeholder = "Например: Курсовая по БД";
            _title.SetBounds(24, 92, Width - 48, 36);
            Controls.Add(_title);

            AddLabel("Описание", 138, 24);
            _description = new FieldBox(true);
            _description.Placeholder = "Что нужно сделать, критерии готовности…";
            _description.SetBounds(24, 158, Width - 48, 64);
            Controls.Add(_description);

            AddLabel("Предмет", 234, 24);
            _subject = new SelectBox();
            _subject.SetBounds(24, 254, 272, 36);
            _subjectIds.Add(null);
            _subject.Items.Add("Без предмета");
            for (int i = 0; i < AppState.Subjects.Count; i++)
            {
                _subjectIds.Add(AppState.Subjects[i].Id);
                _subject.Items.Add(AppState.Subjects[i].Name);
            }
            _subject.SelectedIndex = 0;
            _subject.SelectedIndexChanged += delegate { RebuildLessons(); };
            Controls.Add(_subject);

            AddLabel("Приоритет", 234, 316);
            _priority = new SelectBox();
            _priority.SetBounds(316, 254, Width - 340, 36);
            _priority.Items.AddRange(new string[] { "Высокий", "Средний", "Низкий" });
            _priority.SelectedIndex = 1;
            Controls.Add(_priority);

            AddLabel("Пара", 300, 24);
            _lesson = new SelectBox();
            _lesson.SetBounds(24, 320, Width - 48, 36);
            _lesson.Placeholder = "— не привязана —";
            Controls.Add(_lesson);

            AddLabel("Дедлайн *", 366, 24);
            _date = new DateBox();
            _date.SetBounds(24, 386, 190, 36);
            _date.Value = AppState.DemoToday.AddDays(7);
            _date.ValueChanged += delegate { _date.Invalidate(); ClearError(); };
            Controls.Add(_date);

            _time = new SelectBox();
            _time.SetBounds(226, 386, 112, 36);
            for (int h = 0; h < 24; h++)
            {
                _time.Items.Add(string.Format("{0:00}:00", h));
                _time.Items.Add(string.Format("{0:00}:30", h));
            }
            _time.SelectedIndex = 36; // 18:00
            Controls.Add(_time);

            AddLabel("План, мин", 432, 24);
            _plan = new FieldBox(false);
            _plan.SetBounds(24, 452, 140, 36);
            _plan.Placeholder = "120";
            _plan.Value = "120";
            Controls.Add(_plan);

            _remindCheck = new CheckRow();
            _remindCheck.Text = "Напомнить за";
            _remindCheck.SetBounds(192, 459, 148, 24);
            _remindCheck.SetCheckedSilent(true);
            Controls.Add(_remindCheck);

            _remind = new SelectBox();
            _remind.SetBounds(344, 452, 104, 36);
            _remind.Items.AddRange(new string[] { "5 мин", "10 мин", "15 мин", "30 мин", "1 час", "2 часа", "1 день" });
            _remind.SelectedIndex = 3;
            Controls.Add(_remind);

            Label minLabel = new Label();
            minLabel.Text = "до дедлайна";
            minLabel.Font = Ui.Font(9f);
            minLabel.ForeColor = Ui.Muted;
            minLabel.BackColor = Color.Transparent;
            minLabel.SetBounds(456, 452, 140, 36);
            minLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(minLabel);

            _error = new Label();
            _error.AutoSize = false;
            _error.SetBounds(24, 496, Width - 48, 18);
            _error.Font = Ui.Font(8.5f);
            _error.ForeColor = Ui.Red;
            _error.BackColor = Color.Transparent;
            Controls.Add(_error);

            FlatButton cancel = new FlatButton("Отмена", null, ButtonVariant.Ghost, 106, 36);
            cancel.Location = new Point(Width - 24 - 106, Height - 58);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            FlatButton save = new FlatButton(existing == null ? "Создать задачу" : "Сохранить", "check", ButtonVariant.Primary, 150, 36);
            save.Location = new Point(Width - 24 - 106 - 10 - 150, Height - 58);
            save.Click += delegate { Accept(); };
            Controls.Add(save);

            RebuildLessons();

            if (existing != null)
            {
                _title.Value = existing.Title;
                _description.Value = existing.Description;
                int si = 0;
                for (int i = 0; i < _subjectIds.Count; i++)
                {
                    if (_subjectIds[i] == existing.SubjectId) { si = i; break; }
                }
                _subject.SelectedIndex = si;
                RebuildLessons();
                if (existing.LessonId.HasValue)
                {
                    for (int i = 0; i < _lessonIds.Count; i++)
                    {
                        if (_lessonIds[i] == existing.LessonId) { _lesson.SelectedIndex = i; break; }
                    }
                }
                if (existing.Priority == "high") _priority.SelectedIndex = 0;
                else if (existing.Priority == "low") _priority.SelectedIndex = 2;
                else _priority.SelectedIndex = 1;
                _date.Value = existing.Deadline.Date;
                int idx = existing.Deadline.Hour * 2 + (existing.Deadline.Minute >= 30 ? 1 : 0);
                _time.SelectedIndex = idx;
                _plan.Value = existing.PlannedMinutes.ToString();
                _remindCheck.SetCheckedSilent(existing.RemindMinutes > 0);
                _remind.SelectedIndex = RemindIndex(existing.RemindMinutes);
            }
        }

        private void AddLabel(string text, int y, int x)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = Ui.Font(8.5f, FontStyle.Bold);
            l.ForeColor = Ui.TextSoft;
            l.BackColor = Color.Transparent;
            l.SetBounds(x, y, 240, 18);
            Controls.Add(l);
        }

        private int RemindIndex(int minutes)
        {
            int[] values = new int[] { 5, 10, 15, 30, 60, 120, 1440 };
            int best = 3;
            for (int i = 0; i < values.Length; i++) if (values[i] == minutes) best = i;
            return best;
        }

        private int RemindMinutes()
        {
            int[] values = new int[] { 5, 10, 15, 30, 60, 120, 1440 };
            int idx = _remind.SelectedIndex;
            if (idx < 0 || idx >= values.Length) return 30;
            return values[idx];
        }

        private void RebuildLessons()
        {
            int? subjectId = null;
            if (_subject.SelectedIndex >= 0 && _subject.SelectedIndex < _subjectIds.Count)
            {
                subjectId = _subjectIds[_subject.SelectedIndex];
            }
            _lessonIds.Clear();
            _lesson.Items.Clear();
            _lessonIds.Add(null);
            _lesson.Items.Add("— не привязана —");
            for (int i = 0; i < AppState.Lessons.Count; i++)
            {
                Lesson l = AppState.Lessons[i];
                if (subjectId.HasValue && l.SubjectId != subjectId.Value) continue;
                _lessonIds.Add(l.Id);
                _lesson.Items.Add(AppState.SubjectName(l.SubjectId) + ", " +
                    Ui.DayShort((DayOfWeek)(l.DayOfWeek == 7 ? 0 : l.DayOfWeek)) + " " + Ui.Time(l.Start));
            }
            _lesson.SelectedIndex = 0;
        }

        private void ClearError()
        {
            _error.Text = "";
            _title.SetError(false);
            _date.Invalidate();
        }

        private void Accept()
        {
            string title = _title.Value.Trim();
            if (title.Length == 0)
            {
                _title.SetError(true);
                _error.Text = "Введите название задачи";
                _title.Box.Focus();
                return;
            }

            int plan;
            if (!int.TryParse(_plan.Value.Trim(), out plan) || plan <= 0)
            {
                _plan.SetError(true);
                _error.Text = "План должен быть положительным числом минут";
                _plan.Box.Focus();
                return;
            }
            _plan.SetError(false);

            DateTime deadline = _date.Value.Date.AddHours(_time.SelectedIndex / 2).AddMinutes((_time.SelectedIndex % 2) * 30);
            if (deadline < AppState.DemoNow)
            {
                _date.Invalidate();
                _error.Text = "Дедлайн не может быть в прошлом";
                return;
            }

            int? subjectId = null;
            if (_subject.SelectedIndex > 0 && _subject.SelectedIndex < _subjectIds.Count)
                subjectId = _subjectIds[_subject.SelectedIndex];
            int? lessonId = null;
            if (_lesson.SelectedIndex > 0 && _lesson.SelectedIndex < _lessonIds.Count)
                lessonId = _lessonIds[_lesson.SelectedIndex];

            TaskItem t = _existing;
            if (t == null)
            {
                t = new TaskItem();
                t.Id = AppState.NextTaskId();
                t.Status = "new";
                t.CreatedAt = AppState.DemoNow;
                t.ActualMinutes = 0;
            }
            t.Title = title;
            t.Description = _description.Value.Trim();
            t.SubjectId = subjectId;
            t.LessonId = lessonId;
            t.Deadline = deadline;
            t.Priority = _priority.SelectedIndex == 0 ? "high" : (_priority.SelectedIndex == 2 ? "low" : "medium");
            t.PlannedMinutes = plan;
            t.RemindMinutes = _remindCheck.Checked ? RemindMinutes() : 0;
            t.DynamicPriority = t.Priority == "high" ? 9.0 : (t.Priority == "medium" ? 6.0 : 3.0);
            t.PriorityReason = "Рассчитан по дедлайну и приоритету";
            if (_existing == null) AppState.Tasks.Add(t);

            Result = t;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
