using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class LessonDialog : BaseDialog
    {
        public Lesson Result;

        private readonly SelectBox _subject;
        private readonly SelectBox _day;
        private readonly SelectBox _type;
        private readonly SelectBox _start;
        private readonly SelectBox _end;
        private readonly SegmentedControl _parity;
        private readonly FieldBox _room;
        private readonly SelectBox _teacher;
        private readonly CheckRow _recurring;
        private readonly SelectBox _student;
        private readonly Label _error;

        private readonly List<int> _subjectIds = new List<int>();
        private readonly List<string> _teacherNames = new List<string>();
        private readonly List<int?> _studentIds = new List<int?>();
        private readonly Lesson _existing;

        public LessonDialog(Lesson existing)
        {
            _existing = existing;
            DialogTitle = existing == null ? "Новая пара" : "Редактировать пару";
            Size = new Size(640, 612);
            ShowCloseButton = true;

            AddLabel("Предмет", 72, 24);
            _subject = new SelectBox();
            _subject.SetBounds(24, 92, Width - 48 - 128, 36);
            Controls.Add(_subject);

            FlatButton newSubject = new FlatButton("Новый", "plus", ButtonVariant.Secondary, 112, 36);
            newSubject.Location = new Point(Width - 24 - 112, 92);
            newSubject.Click += delegate { CreateSubject(); };
            Controls.Add(newSubject);

            AddLabel("День недели", 138, 24);
            _day = new SelectBox();
            _day.SetBounds(24, 158, 272, 36);
            _day.Items.AddRange(new string[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" });
            _day.SelectedIndex = 0;
            Controls.Add(_day);

            AddLabel("Тип занятия", 138, 316);
            _type = new SelectBox();
            _type.SetBounds(316, 158, Width - 340, 36);
            _type.Items.AddRange(new string[] { "Лекция", "Практика", "Лабораторная", "Экзамен", "Урок", "Кружок" });
            _type.SelectedIndex = 0;
            Controls.Add(_type);

            AddLabel("Время", 204, 24);
            _start = new SelectBox();
            _start.SetBounds(24, 224, 124, 36);
            FillTimes(_start);
            _start.SelectedIndex = 17; // 08:30
            Controls.Add(_start);

            Label dash = new Label();
            dash.Text = "—";
            dash.Font = Ui.Font(10f);
            dash.ForeColor = Ui.Muted;
            dash.BackColor = Color.Transparent;
            dash.SetBounds(152, 224, 20, 36);
            dash.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(dash);

            _end = new SelectBox();
            _end.SetBounds(176, 224, 124, 36);
            FillTimes(_end);
            _end.SelectedIndex = 20; // 10:00
            Controls.Add(_end);

            AddLabel("Чётность", 204, 330);
            _parity = new SegmentedControl();
            _parity.SetBounds(330, 226, Width - 354, 32);
            _parity.Options.AddRange(new string[] { "Нечётная", "Чётная", "Каждая" });
            _parity.SetSelectedSilent(2);
            _parity.Strong = true;
            Controls.Add(_parity);

            AddLabel("Аудитория", 272, 24);
            _room = new FieldBox(false);
            _room.Placeholder = "Например: 201";
            _room.SetBounds(24, 292, 172, 36);
            Controls.Add(_room);

            AddLabel("Преподаватель", 272, 212);
            _teacher = new SelectBox();
            _teacher.SetBounds(212, 292, Width - 212 - 24 - 122, 36);
            string[] teachers = new string[] { "Иванов И.И.", "Петров С.А.", "Смирнова О.В.", "Кузнецов Д.М.", "Орлова Е.П.", "Соколов А.В.", "Егоров П.Н." };
            _teacherNames.AddRange(teachers);
            _teacher.Items.AddRange(teachers);
            _teacher.SelectedIndex = 0;
            Controls.Add(_teacher);

            FlatButton newTeacher = new FlatButton("Новый", "plus", ButtonVariant.Secondary, 112, 36);
            newTeacher.Location = new Point(Width - 24 - 112, 292);
            newTeacher.Click += delegate
            {
                string name = InputDialog.Show(this, "Новый преподаватель", "ФИО преподавателя", "");
                if (!string.IsNullOrEmpty(name))
                {
                    if (!_teacherNames.Contains(name)) _teacherNames.Add(name);
                    _teacher.Items.Clear();
                    _teacher.Items.AddRange(_teacherNames.ToArray());
                    _teacher.SelectedItem = name;
                }
            };
            Controls.Add(newTeacher);

            _recurring = new CheckRow();
            _recurring.Text = "Повторяющееся занятие (для репетитора)";
            _recurring.SetBounds(24, 344, Width - 48, 24);
            _recurring.SetCheckedSilent(true);
            Controls.Add(_recurring);

            AddLabel("Ученик", 378, 24);
            _student = new SelectBox();
            _student.SetBounds(24, 398, Width - 48, 36);
            _studentIds.Add(null);
            _student.Items.Add("— не выбрано —");
            for (int i = 0; i < AppState.Students.Count; i++)
            {
                _studentIds.Add(AppState.Students[i].Id);
                _student.Items.Add(AppState.Students[i].Name);
            }
            _student.SelectedIndex = 0;
            Controls.Add(_student);

            _error = new Label();
            _error.AutoSize = false;
            _error.SetBounds(24, 444, Width - 48, 18);
            _error.Font = Ui.Font(8.5f);
            _error.ForeColor = Ui.Red;
            _error.BackColor = Color.Transparent;
            Controls.Add(_error);

            FlatButton cancel = new FlatButton("Отмена", null, ButtonVariant.Ghost, 106, 36);
            cancel.Location = new Point(Width - 24 - 106, Height - 58);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            FlatButton save = new FlatButton("Сохранить", "check", ButtonVariant.Primary, 132, 36);
            save.Location = new Point(Width - 24 - 106 - 10 - 132, Height - 58);
            save.Click += delegate { Accept(); };
            Controls.Add(save);

            RebuildSubjects();
            if (existing != null)
            {
                int si = _subjectIds.IndexOf(existing.SubjectId);
                if (si >= 0) _subject.SelectedIndex = si;
                _day.SelectedIndex = existing.DayOfWeek - 1;
                _type.SelectedIndex = TypeIndex(existing.LessonType);
                _start.SelectedIndex = TimeIndex(existing.Start);
                _end.SelectedIndex = TimeIndex(existing.End);
                _parity.SetSelectedSilent(existing.WeekType == "odd" ? 0 : (existing.WeekType == "even" ? 1 : 2));
                _room.Value = existing.Room;
                _teacher.SelectedItem = existing.Teacher;
                if (_teacher.SelectedIndex < 0 && !string.IsNullOrEmpty(existing.Teacher))
                {
                    _teacherNames.Add(existing.Teacher);
                    _teacher.Items.Add(existing.Teacher);
                    _teacher.SelectedItem = existing.Teacher;
                }
                _recurring.SetCheckedSilent(existing.IsRecurring);
                if (existing.StudentId.HasValue)
                {
                    int sti = _studentIds.IndexOf(existing.StudentId);
                    if (sti >= 0) _student.SelectedIndex = sti;
                }
            }
        }

        public void SetInitial(int dayOfWeek, TimeSpan start)
        {
            if (dayOfWeek >= 1 && dayOfWeek <= 7) _day.SelectedIndex = dayOfWeek - 1;
            int si = TimeIndex(start);
            _start.SelectedIndex = si;
            int ei = Math.Min(47, si + 3);
            if (ei <= si) ei = Math.Min(47, si + 1);
            _end.SelectedIndex = ei;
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

        private void FillTimes(SelectBox box)
        {
            for (int h = 0; h < 24; h++)
            {
                box.Items.Add(string.Format("{0:00}:00", h));
                box.Items.Add(string.Format("{0:00}:30", h));
            }
        }

        private static int TimeIndex(TimeSpan t)
        {
            return t.Hours * 2 + (t.Minutes >= 30 ? 1 : 0);
        }

        private static TimeSpan IndexTime(int index)
        {
            return new TimeSpan(index / 2, (index % 2) * 30, 0);
        }

        private static int TypeIndex(string type)
        {
            switch (type)
            {
                case "seminar": return 1;
                case "lab": return 2;
                case "exam": return 3;
                case "lesson": return 4;
                case "extra": return 5;
                default: return 0;
            }
        }

        private static string TypeCode(int index)
        {
            switch (index)
            {
                case 1: return "seminar";
                case 2: return "lab";
                case 3: return "exam";
                case 4: return "lesson";
                case 5: return "extra";
                default: return "lecture";
            }
        }

        private void RebuildSubjects()
        {
            _subjectIds.Clear();
            _subject.Items.Clear();
            for (int i = 0; i < AppState.Subjects.Count; i++)
            {
                _subjectIds.Add(AppState.Subjects[i].Id);
                _subject.Items.Add(AppState.Subjects[i].Name);
            }
            _subject.SelectedIndex = 0;
        }

        private void CreateSubject()
        {
            using (SubjectDialog d = new SubjectDialog(null))
            {
                if (d.ShowDialog(this) == DialogResult.OK && d.Result != null)
                {
                    AppState.Subjects.Add(d.Result);
                    RebuildSubjects();
                    _subject.SelectedItem = d.Result.Name;
                }
            }
        }

        private void Accept()
        {
            if (_subject.SelectedIndex < 0)
            {
                _error.Text = "Выберите предмет";
                return;
            }
            TimeSpan start = IndexTime(_start.SelectedIndex);
            TimeSpan end = IndexTime(_end.SelectedIndex);
            if (end <= start)
            {
                _error.Text = "Время окончания должно быть позже начала";
                return;
            }
            int day = _day.SelectedIndex + 1;
            string weekType = _parity.SelectedIndex == 0 ? "odd" : (_parity.SelectedIndex == 1 ? "even" : "both");
            for (int i = 0; i < AppState.Lessons.Count; i++)
            {
                Lesson l = AppState.Lessons[i];
                if (_existing != null && l.Id == _existing.Id) continue;
                if (l.DayOfWeek != day) continue;
                bool weekOverlap = l.WeekType == "both" || weekType == "both" || l.WeekType == weekType;
                if (!weekOverlap) continue;
                if (start < l.End && end > l.Start)
                {
                    _error.Text = "Пересечение с «" + AppState.SubjectName(l.SubjectId) + "» " +
                        Ui.Time(l.Start) + "–" + Ui.Time(l.End);
                    return;
                }
            }

            Lesson lesson = _existing;
            if (lesson == null)
            {
                lesson = new Lesson();
                lesson.Id = AppState.NextLessonId();
            }
            lesson.SubjectId = _subjectIds[_subject.SelectedIndex];
            lesson.DayOfWeek = day;
            lesson.Start = start;
            lesson.End = end;
            lesson.WeekType = weekType;
            lesson.LessonType = TypeCode(_type.SelectedIndex);
            lesson.Room = _room.Value.Trim();
            lesson.Teacher = _teacher.SelectedItem ?? "";
            lesson.IsRecurring = _recurring.Checked;
            lesson.StudentId = _student.SelectedIndex > 0 && _student.SelectedIndex < _studentIds.Count
                ? _studentIds[_student.SelectedIndex] : null;
            if (_existing == null) AppState.Lessons.Add(lesson);

            Result = lesson;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
