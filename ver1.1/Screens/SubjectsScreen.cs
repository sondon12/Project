using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class SubjectsScreen : ScreenBase
    {
        private readonly Card _toolbar;
        private readonly Card _listCard;
        private readonly Card _detailsCard;
        private readonly Card _footer;
        private readonly SubjectsList _list;
        private readonly FlatButton _newButton;
        private readonly FlatButton _editButton;
        private readonly FlatButton _deleteButton;
        private readonly FlatButton _scheduleButton;
        private readonly FlatButton _footerEdit;
        private readonly FlatButton _footerDelete;
        private readonly SearchBox _search;
        private readonly Label _title;
        private readonly Label _subtitle;
        private readonly Label _hint;
        private readonly Label _empty;
        private readonly ColorBadge _badge;
        private readonly Label _name;
        private readonly Label _fullName;
        private readonly PillLabel _type;
        private readonly Label _created;
        private readonly Label _lessons;
        private readonly Label _tasks;
        private readonly Label _notes;
        private readonly Label _level;
        private readonly Label _planLabel;
        private readonly Label _planText;
        private readonly ProgressBarEx _progress;

        private List<Subject> _filtered = new List<Subject>();
        private Subject _selected;

        public SubjectsScreen()
        {
            ScreenKey = "subjects";
            ScreenTitle = "Предметы";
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

            TableLayoutPanel split = new TableLayoutPanel();
            split.Dock = DockStyle.Fill;
            split.ColumnCount = 2;
            split.RowCount = 1;
            split.BackColor = Color.Transparent;
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            root.Controls.Add(split, 0, 1);

            _listCard = new Card();
            _listCard.ShowTitle = false;
            _listCard.Dock = DockStyle.Fill;
            _listCard.Margin = new Padding(0, 0, 10, 10);
            _listCard.Padding = new Padding(1);
            split.Controls.Add(_listCard, 0, 0);

            _detailsCard = new Card();
            _detailsCard.Title = "Карточка предмета";
            _detailsCard.Subtitle = "Сводка по занятиям, задачам и заметкам";
            _detailsCard.Dock = DockStyle.Fill;
            _detailsCard.Margin = new Padding(0, 0, 0, 10);
            _detailsCard.Padding = new Padding(18, 58, 18, 12);
            split.Controls.Add(_detailsCard, 1, 0);

            _footer = new Card();
            _footer.ShowTitle = false;
            _footer.Dock = DockStyle.Fill;
            _footer.Margin = new Padding(0);
            root.Controls.Add(_footer, 0, 2);

            _title = MakeLabel("Предметы", 14f, FontStyle.Bold, Ui.Text);
            _title.SetBounds(18, 8, 300, 26);
            _toolbar.Controls.Add(_title);

            _subtitle = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _subtitle.SetBounds(18, 34, 420, 18);
            _toolbar.Controls.Add(_subtitle);

            _newButton = new FlatButton("Новый предмет", "plus", ButtonVariant.Primary, 160, 34);
            _newButton.Click += delegate { NewSubject(); };
            _toolbar.Controls.Add(_newButton);

            _search = new SearchBox();
            _search.Placeholder = "Поиск по названию…";
            _search.SetBounds(0, 14, 220, 34);
            _search.ValueChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_search);

            _list = new SubjectsList();
            _list.Dock = DockStyle.Fill;
            _list.SelectionChanged += delegate
            {
                _selected = _list.SelectedSubject;
                UpdateDetails();
            };
            _list.SubjectDoubleClick += delegate(Subject s) { EditSubject(s); };
            _listCard.Controls.Add(_list);

            _badge = new ColorBadge();
            _badge.SetBounds(0, 62, 48, 48);
            _detailsCard.Controls.Add(_badge);

            _name = MakeLabel("", 15f, FontStyle.Bold, Ui.Text);
            _name.SetBounds(62, 60, 320, 28);
            _detailsCard.Controls.Add(_name);

            _fullName = MakeLabel("", 9f, FontStyle.Regular, Ui.Muted);
            _fullName.SetBounds(62, 87, 320, 22);
            _detailsCard.Controls.Add(_fullName);

            _type = new PillLabel();
            _type.SetBounds(0, 122, 106, 24);
            _detailsCard.Controls.Add(_type);

            _created = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _created.SetBounds(116, 122, 240, 24);
            _detailsCard.Controls.Add(_created);

            _lessons = MakeLabel("", 9f, FontStyle.Regular, Ui.TextSoft);
            _lessons.SetBounds(0, 160, 340, 22);
            _detailsCard.Controls.Add(_lessons);

            _tasks = MakeLabel("", 9f, FontStyle.Regular, Ui.TextSoft);
            _tasks.SetBounds(0, 186, 340, 22);
            _detailsCard.Controls.Add(_tasks);

            _notes = MakeLabel("", 9f, FontStyle.Regular, Ui.TextSoft);
            _notes.SetBounds(0, 212, 340, 22);
            _detailsCard.Controls.Add(_notes);

            _level = MakeLabel("", 9f, FontStyle.Bold, Ui.TextSoft);
            _level.SetBounds(0, 238, 340, 22);
            _detailsCard.Controls.Add(_level);

            _planLabel = MakeLabel("План / факт по времени", 8.5f, FontStyle.Bold, Ui.TextSoft);
            _planLabel.SetBounds(0, 272, 340, 20);
            _detailsCard.Controls.Add(_planLabel);

            _progress = new ProgressBarEx();
            _progress.SetBounds(0, 296, 300, 8);
            _detailsCard.Controls.Add(_progress);

            _planText = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _planText.SetBounds(0, 310, 340, 20);
            _detailsCard.Controls.Add(_planText);

            _scheduleButton = new FlatButton("В расписании", "calendar", ButtonVariant.Ghost, 150, 32);
            _scheduleButton.Click += delegate { ShowInSchedule(); };
            _detailsCard.Controls.Add(_scheduleButton);

            _editButton = new FlatButton("Изменить", "edit", ButtonVariant.Soft, 122, 32);
            _editButton.Click += delegate { EditSubject(_selected); };
            _detailsCard.Controls.Add(_editButton);

            _deleteButton = new FlatButton("Удалить", "trash", ButtonVariant.Danger, 108, 32);
            _deleteButton.Click += delegate { DeleteSubject(); };
            _detailsCard.Controls.Add(_deleteButton);

            _empty = MakeLabel("Выберите предмет в списке", 10f, FontStyle.Regular, Ui.Muted);
            _empty.TextAlign = ContentAlignment.MiddleCenter;
            _empty.Dock = DockStyle.Fill;
            _detailsCard.Controls.Add(_empty);

            FlatButton footerNew = new FlatButton("Добавить", "plus", ButtonVariant.Soft, 116, 32);
            footerNew.Location = new Point(10, 8);
            footerNew.Click += delegate { NewSubject(); };
            _footer.Controls.Add(footerNew);

            _footerEdit = new FlatButton("Изменить", "edit", ButtonVariant.Ghost, 110, 32);
            _footerEdit.Location = new Point(136, 8);
            _footerEdit.Click += delegate { EditSubject(_selected); };
            _footer.Controls.Add(_footerEdit);

            _footerDelete = new FlatButton("Удалить", "trash", ButtonVariant.Danger, 104, 32);
            _footerDelete.Location = new Point(256, 8);
            _footerDelete.Click += delegate { DeleteSubject(); };
            _footer.Controls.Add(_footerDelete);

            _hint = MakeLabel("Двойной клик по предмету — редактирование", 8.5f, FontStyle.Regular, Ui.Muted);
            _hint.Dock = DockStyle.Right;
            _hint.Width = 320;
            _hint.TextAlign = ContentAlignment.MiddleRight;
            _hint.Padding = new Padding(0, 0, 16, 0);
            _footer.Controls.Add(_hint);

            _toolbar.Resize += delegate { LayoutToolbar(); };
            _detailsCard.Resize += delegate { LayoutDetails(); };
            LayoutToolbar();
            LayoutDetails();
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

        private void LayoutToolbar()
        {
            int w = _toolbar.Width;
            if (w <= 0) return;
            _newButton.Location = new Point(w - 18 - 160, 12);
            _search.SetBounds(_newButton.Left - 10 - 220, 14, 220, 34);
        }

        private void LayoutDetails()
        {
            int w = _detailsCard.Width;
            int h = _detailsCard.Height;
            if (w <= 0) return;
            int contentW = Math.Max(180, w - 36);
            _name.Width = contentW - 62;
            _fullName.Width = contentW - 62;
            _lessons.Width = contentW;
            _tasks.Width = contentW;
            _notes.Width = contentW;
            _level.Width = contentW;
            _planLabel.Width = contentW;
            _progress.Width = contentW;
            _planText.Width = contentW;
            _created.Width = contentW - 116;

            int by = h - 44;
            _deleteButton.Location = new Point(contentW - 108, by);
            _editButton.Location = new Point(_deleteButton.Left - 8 - 122, by);
            _scheduleButton.Location = new Point(_editButton.Left - 8 - 150, by);
            _empty.BringToFront();
        }

        private void RefreshList()
        {
            string q = _search.Value.Trim().ToLowerInvariant();
            _filtered = new List<Subject>();
            for (int i = 0; i < AppState.Subjects.Count; i++)
            {
                Subject s = AppState.Subjects[i];
                if (q.Length > 0 && (s.Name + " " + s.ShortName).ToLowerInvariant().IndexOf(q) < 0) continue;
                _filtered.Add(s);
            }
            _list.SetSubjects(_filtered);
            _selected = _list.SelectedSubject;
            UpdateDetails();
            _subtitle.Text = AppState.Subjects.Count + " " +
                Ui.Plural(AppState.Subjects.Count, "предмет", "предмета", "предметов") + " · " +
                AppState.Lessons.Count + " " + Ui.Plural(AppState.Lessons.Count, "пара", "пары", "пар") +
                " в расписании";
        }

        private void UpdateDetails()
        {
            Subject s = _selected;
            bool has = s != null;
            _empty.Visible = !has;
            _badge.Visible = has;
            _name.Visible = has;
            _fullName.Visible = has;
            _type.Visible = has;
            _created.Visible = has;
            _lessons.Visible = has;
            _tasks.Visible = has;
            _notes.Visible = has;
            _level.Visible = has;
            _planLabel.Visible = has;
            _progress.Visible = has;
            _planText.Visible = has;
            _scheduleButton.Visible = has;
            _editButton.Visible = has;
            _deleteButton.Visible = has;
            _footerEdit.Enabled = has;
            _footerDelete.Enabled = has;

            if (!has) return;

            _badge.BadgeColor = s.Color;
            _badge.Invalidate();
            _name.Text = s.Name;
            _fullName.Text = s.ShortName;
            _type.Text = s.Type == "school" ? "Школа" : (s.Type == "student_lesson" ? "Репетитор" : "Вуз");
            _type.PillColor = s.Color;
            _type.PillBack = Ui.Soft(s.Color);
            _type.Invalidate();
            _created.Text = "Создан " + s.CreatedAt.ToString("dd.MM.yyyy", Ui.Ru);

            int lessons = 0;
            int tasks = 0;
            int tasksInProgress = 0;
            int notes = 0;
            for (int i = 0; i < AppState.Lessons.Count; i++)
                if (AppState.Lessons[i].SubjectId == s.Id) lessons++;
            for (int i = 0; i < AppState.Tasks.Count; i++)
            {
                if (AppState.Tasks[i].SubjectId != s.Id) continue;
                tasks++;
                if (AppState.Tasks[i].Status == "in_progress") tasksInProgress++;
            }
            for (int i = 0; i < AppState.Notes.Count; i++)
                if (AppState.Notes[i].SubjectId == s.Id) notes++;

            _lessons.Text = "Пар в неделю: " + lessons;
            _tasks.Text = "Задач: " + tasks + (tasksInProgress > 0 ? " (" + tasksInProgress + " в работе)" : "");
            _notes.Text = "Заметок: " + notes;

            KnowledgeLevelItem k = AppState.GetKnowledge(s.Id);
            string level = k == null ? "green" : k.Level;
            _level.Text = "Уровень знаний: " + Ui.LevelLabel(level);
            _level.ForeColor = Ui.LevelColor(level);

            int actual;
            int planned;
            if (!AppState.TrackedActual.TryGetValue(s.Id, out actual)) actual = 0;
            if (!AppState.TrackedPlanned.TryGetValue(s.Id, out planned)) planned = 0;
            _progress.Value = planned <= 0 ? 0 : (double)actual / planned;
            _progress.BarColor = s.Color;
            _progress.Invalidate();
            _planText.Text = "факт " + Ui.Duration(actual) + " из " + Ui.Duration(planned) +
                (planned > 0 ? " · " + (int)Math.Round((double)actual / planned * 100) + "%" : "");
            _scheduleButton.Enabled = lessons > 0;
        }

        private void NewSubject()
        {
            using (SubjectDialog d = new SubjectDialog(null))
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK || d.Result == null) return;
                AppState.Subjects.Add(d.Result);
                RefreshList();
                _list.SelectSubject(d.Result.Id);
                _selected = d.Result;
                UpdateDetails();
                Main.DataChanged();
                Main.ShowToast("Предмет добавлен", d.Result.Name, null);
            }
        }

        private void EditSubject(Subject subject)
        {
            if (subject == null) return;
            using (SubjectDialog d = new SubjectDialog(subject))
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK || d.Result == null) return;
                for (int i = 0; i < AppState.Subjects.Count; i++)
                {
                    if (AppState.Subjects[i].Id == subject.Id)
                    {
                        AppState.Subjects[i] = d.Result;
                        break;
                    }
                }
                RefreshList();
                _list.SelectSubject(d.Result.Id);
                _selected = d.Result;
                UpdateDetails();
                Main.DataChanged();
                Main.ShowToast("Предмет обновлён", d.Result.Name, null);
            }
        }

        private void DeleteSubject()
        {
            Subject s = _selected;
            if (s == null) return;
            int lessons = 0;
            for (int i = 0; i < AppState.Lessons.Count; i++)
                if (AppState.Lessons[i].SubjectId == s.Id) lessons++;
            string message = "Предмет «" + s.Name + "» будет удалён.";
            if (lessons > 0)
                message += " Из расписания исчезнут " + lessons + " " +
                    Ui.Plural(lessons, "пара", "пары", "пар") + ".";
            message += " Задачи и заметки останутся, но потеряют привязку к предмету.";
            DialogResult r = ConfirmDialog.Show(FindForm(), "Удалить предмет?", message,
                "Удалить", "Отмена", true, null);
            if (r != DialogResult.Yes) return;

            AppState.Subjects.Remove(s);
            List<int> removedLessonIds = new List<int>();
            for (int i = AppState.Lessons.Count - 1; i >= 0; i--)
            {
                if (AppState.Lessons[i].SubjectId == s.Id)
                {
                    removedLessonIds.Add(AppState.Lessons[i].Id);
                    AppState.Lessons.RemoveAt(i);
                }
            }
            for (int i = 0; i < AppState.Tasks.Count; i++)
            {
                if (AppState.Tasks[i].SubjectId == s.Id) AppState.Tasks[i].SubjectId = null;
                if (AppState.Tasks[i].LessonId.HasValue && removedLessonIds.Contains(AppState.Tasks[i].LessonId.Value))
                    AppState.Tasks[i].LessonId = null;
            }
            for (int i = 0; i < AppState.Notes.Count; i++)
            {
                if (AppState.Notes[i].SubjectId == s.Id) AppState.Notes[i].SubjectId = null;
                if (AppState.Notes[i].LessonId.HasValue && removedLessonIds.Contains(AppState.Notes[i].LessonId.Value))
                    AppState.Notes[i].LessonId = null;
            }
            for (int i = AppState.Knowledge.Count - 1; i >= 0; i--)
                if (AppState.Knowledge[i].SubjectId == s.Id) AppState.Knowledge.RemoveAt(i);
            AppState.TrackedActual.Remove(s.Id);
            AppState.TrackedPlanned.Remove(s.Id);

            _selected = null;
            RefreshList();
            Main.DataChanged();
            Main.ShowToast("Предмет удалён", s.Name, null);
        }

        private void ShowInSchedule()
        {
            if (_selected == null) return;
            Main.OpenSchedule(AppState.InitialWeekStart);
            Main.FilterScheduleBySubject(_selected.Id);
        }

        public override void OnActivated()
        {
            RefreshList();
        }

        public override void OnDataChanged()
        {
            RefreshList();
        }
    }
}
