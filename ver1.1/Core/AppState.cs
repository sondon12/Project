using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace StudyOrganizer
{
    /// <summary>Демо-состояние приложения: данные, настройки, таймер.</summary>
    public static class AppState
    {
        public static readonly DateTime DemoToday = new DateTime(2025, 11, 4, 9, 30, 0);

        public static List<Subject> Subjects = new List<Subject>();
        public static List<Lesson> Lessons = new List<Lesson>();
        public static List<TaskItem> Tasks = new List<TaskItem>();
        public static List<NoteItem> Notes = new List<NoteItem>();
        public static List<StudentProfile> Students = new List<StudentProfile>();
        public static List<KnowledgeLevelItem> Knowledge = new List<KnowledgeLevelItem>();
        public static List<string> CancelledOccurrences = new List<string>();
        public static Dictionary<string, string> Settings = new Dictionary<string, string>();
        public static Dictionary<string, int> PauseBreakdown = new Dictionary<string, int>();
        public static Dictionary<int, int> TrackedActual = new Dictionary<int, int>();
        public static Dictionary<int, int> TrackedPlanned = new Dictionary<int, int>();

        public static string Profile = "Студент";
        public static string UserName = "Алексей Еланцев";
        public static string UserEmail = "student@example.ru";

        public static int? ActiveTaskId;
        public static int SessionSeconds = 2535;   // 00:42:15 — активная сессия по «Курсовой по БД»
        public static int DemoClockSeconds = 2535; // виртуальные часы приложения, идут независимо от таймера задачи
        public static bool IsPaused;
        public static int PauseSecondsToday;
        public static string ActivePauseReason = "phone";

        public static DateTime DemoNow
        {
            get { return DemoToday.AddSeconds(DemoClockSeconds); }
        }

        public static DateTime InitialWeekStart
        {
            get { return GetWeekStart(DemoToday); }
        }

        private static int _nextLessonId = 1;
        private static int _nextTaskId = 1;
        private static int _nextNoteId = 1;

        static AppState()
        {
            Seed();
        }

        public static void Seed()
        {
            _nextLessonId = 1;
            _nextTaskId = 1;
            _nextNoteId = 1;

            Subjects.Clear();
            Lessons.Clear();
            Tasks.Clear();
            Notes.Clear();
            Students.Clear();
            Knowledge.Clear();
            CancelledOccurrences.Clear();
            Settings.Clear();
            PauseBreakdown.Clear();
            TrackedActual.Clear();
            TrackedPlanned.Clear();

            Color blue = Color.FromArgb(61, 111, 229);
            Color orange = Color.FromArgb(227, 148, 52);
            Color green = Color.FromArgb(31, 169, 113);
            Color purple = Color.FromArgb(122, 90, 248);
            Color red = Color.FromArgb(217, 83, 79);
            Color teal = Color.FromArgb(23, 162, 184);
            Color pink = Color.FromArgb(224, 92, 138);
            Color indigo = Color.FromArgb(92, 110, 220);

            Subject math = new Subject(1, "Математический анализ", "Матан", "university", blue);
            Subject physics = new Subject(2, "Физика", "Физика", "university", orange);
            Subject db = new Subject(3, "Базы данных", "БД", "university", green);
            Subject english = new Subject(4, "Английский язык", "Англ.", "university", purple);
            Subject history = new Subject(5, "История", "История", "university", red);
            Subject programming = new Subject(6, "Программирование", "Программирование", "university", teal);
            Subject sport = new Subject(7, "Физическая культура", "Физ-ра", "university", pink);
            Subject os = new Subject(8, "Операционные системы", "ОС", "university", indigo);
            Subjects.AddRange(new Subject[] { math, physics, db, english, history, programming, sport, os });

            Students.Add(new StudentProfile(1, "Петров Алексей", 1, "Подтянуть пределы и производные, готовимся к ОГЭ."));
            Students.Add(new StudentProfile(2, "Смирнова Мария", 4, "Разговорный английский, подготовка к PET."));

            // Понедельник
            AddLesson(1, 1, 8, 30, 10, 0, "both", "lecture", "1-2", "Иванов И.И.", true, null);
            AddLesson(2, 1, 10, 10, 11, 40, "both", "lab", "3-204", "Петров С.А.", true, null);
            AddLesson(4, 1, 12, 10, 13, 40, "even", "seminar", "2-15", "Смирнова О.В.", true, null);
            // Вторник
            AddLesson(1, 2, 8, 30, 10, 0, "odd", "seminar", "1-403", "Иванов И.И.", true, null);
            AddLesson(4, 2, 10, 10, 11, 40, "both", "lesson", "2-15", "Смирнова О.В.", true, null);
            AddLesson(6, 2, 12, 10, 13, 40, "both", "lab", "4-12", "Кузнецов Д.М.", true, null);
            // Среда
            AddLesson(5, 3, 8, 30, 10, 0, "both", "seminar", "1-304", "Орлова Е.П.", true, null);
            AddLesson(5, 3, 10, 10, 11, 40, "both", "lecture", "2-3", "Орлова Е.П.", true, null);
            AddLesson(3, 3, 12, 10, 13, 40, "both", "lecture", "3-1", "Соколов А.В.", true, null);
            AddLesson(7, 3, 14, 0, 15, 30, "both", "extra", "Спортзал 2", "Егоров П.Н.", true, null);
            // Четверг
            AddLesson(7, 4, 8, 30, 10, 0, "both", "extra", "Бассейн", "Егоров П.Н.", true, null);
            AddLesson(3, 4, 10, 10, 11, 40, "odd", "lab", "3-5", "Соколов А.В.", true, null);
            AddLesson(1, 4, 12, 10, 13, 40, "even", "lecture", "1-2", "Иванов И.И.", true, null);
            // Пятница
            AddLesson(7, 5, 9, 40, 11, 10, "both", "extra", "Бассейн", "Егоров П.Н.", true, null);
            AddLesson(6, 5, 11, 30, 13, 0, "both", "seminar", "4-12", "Кузнецов Д.М.", true, null);
            AddLesson(4, 5, 13, 10, 14, 40, "odd", "seminar", "2-15", "Смирнова О.В.", true, null);
            // Суббота
            AddLesson(8, 6, 8, 30, 10, 0, "both", "lecture", "3-1", "Соколов А.В.", true, null);
            AddLesson(7, 6, 10, 10, 11, 40, "both", "extra", "Спортзал 2", "Егоров П.Н.", true, null);

            TaskItem t1 = new TaskItem();
            t1.Id = _nextTaskId++;
            t1.SubjectId = 3;
            t1.LessonId = 9;
            t1.Title = "Курсовая по БД";
            t1.Description = "Подготовить главу 2: проектирование ER-модели, индексы и нормализация. Проверить требования методички и оформить список литературы.";
            t1.Deadline = new DateTime(2025, 11, 15, 18, 0, 0);
            t1.Priority = "high";
            t1.DynamicPriority = 9.4;
            t1.PriorityReason = "Дедлайн близко, статус «В работе», высокий вес предмета";
            t1.PlannedMinutes = 120;
            t1.ActualMinutes = 84;
            t1.Status = "in_progress";
            t1.RemindMinutes = 30;
            t1.PausedSeconds = 720;
            t1.CreatedAt = new DateTime(2025, 10, 28, 12, 0, 0);
            Tasks.Add(t1);

            TaskItem t2 = new TaskItem();
            t2.Id = _nextTaskId++;
            t2.SubjectId = 2;
            t2.Title = "Лаба №3 по физике";
            t2.Description = "Отчёт по лабораторной: обработка погрешностей, графики, вывод формул.";
            t2.Deadline = new DateTime(2025, 12, 10, 0, 0, 0);
            t2.Priority = "medium";
            t2.DynamicPriority = 5.1;
            t2.PlannedMinutes = 90;
            t2.Status = "new";
            t2.RemindMinutes = 60;
            t2.CreatedAt = new DateTime(2025, 11, 1, 10, 0, 0);
            Tasks.Add(t2);

            TaskItem t3 = new TaskItem();
            t3.Id = _nextTaskId++;
            t3.SubjectId = 1;
            t3.LessonId = 4;
            t3.Title = "Конспект лекции";
            t3.Description = "Перенести лекцию по пределам функций в Word, добавить примеры.";
            t3.Deadline = new DateTime(2025, 12, 5, 0, 0, 0);
            t3.Priority = "low";
            t3.DynamicPriority = 2.2;
            t3.PlannedMinutes = 60;
            t3.ActualMinutes = 55;
            t3.Status = "done";
            t3.RemindMinutes = 0;
            t3.CreatedAt = new DateTime(2025, 10, 30, 9, 0, 0);
            Tasks.Add(t3);

            TaskItem t4 = new TaskItem();
            t4.Id = _nextTaskId++;
            t4.SubjectId = 5;
            t4.Title = "Подготовка к экзамену";
            t4.Description = "Билеты 1–20, повторить реформы XIX века, выписать даты.";
            t4.Deadline = new DateTime(2025, 12, 20, 9, 0, 0);
            t4.Priority = "high";
            t4.DynamicPriority = 7.8;
            t4.PlannedMinutes = 180;
            t4.ActualMinutes = 40;
            t4.Status = "new";
            t4.RemindMinutes = 1440;
            t4.CreatedAt = new DateTime(2025, 11, 2, 15, 0, 0);
            Tasks.Add(t4);

            TaskItem t5 = new TaskItem();
            t5.Id = _nextTaskId++;
            t5.SubjectId = 4;
            t5.Title = "Эссе по английскому";
            t5.Description = "Essay: Is online education as effective as offline? 250 words.";
            t5.Deadline = new DateTime(2025, 11, 8, 23, 59, 0);
            t5.Priority = "medium";
            t5.DynamicPriority = 6.3;
            t5.PlannedMinutes = 75;
            t5.Status = "in_progress";
            t5.RemindMinutes = 120;
            t5.CreatedAt = new DateTime(2025, 11, 2, 18, 0, 0);
            Tasks.Add(t5);

            TaskItem t6 = new TaskItem();
            t6.Id = _nextTaskId++;
            t6.SubjectId = 6;
            t6.Title = "Проект по программированию";
            t6.Description = "Собрать MVP органайзера: экранные формы и навигация.";
            t6.Deadline = new DateTime(2025, 12, 1, 12, 0, 0);
            t6.Priority = "high";
            t6.DynamicPriority = 8.1;
            t6.PlannedMinutes = 240;
            t6.ActualMinutes = 30;
            t6.Status = "in_progress";
            t6.RemindMinutes = 30;
            t6.CreatedAt = new DateTime(2025, 10, 29, 11, 0, 0);
            Tasks.Add(t6);

            TaskItem t7 = new TaskItem();
            t7.Id = _nextTaskId++;
            t7.SubjectId = 8;
            t7.Title = "Реферат по ОС";
            t7.Description = "Сравнить планировщики Windows и Linux.";
            t7.Deadline = new DateTime(2025, 11, 25, 18, 0, 0);
            t7.Priority = "medium";
            t7.PlannedMinutes = 120;
            t7.Status = "cancelled";
            t7.RemindMinutes = 0;
            t7.CreatedAt = new DateTime(2025, 10, 25, 8, 0, 0);
            Tasks.Add(t7);

            AddNote(1, 1, 4, null, "Пределы функций", "Матан · тема 3",
                "Определение предела по Коши и Гейне. Основные свойства, теоремы о пределах суммы и произведения. Примеры раскрытия неопределённостей 0/0 и ∞/∞.",
                "docs/lectures_math3.docx");
            AddNote(2, 3, 9, null, "СУБД: индексы", "БД · лаба 2",
                "B-дерево, хеш-индекс, составные индексы. План запроса EXPLAIN QUERY PLAN. Когда индекс не используется.",
                "docs/sql_indexes.docx");
            AddNote(3, 2, null, null, "Формулы физики", "Физика · кинематика",
                "v = v0 + at, s = v0t + at²/2. Сложение скоростей, относительность движения.",
                "docs/physics_formulas.docx");
            AddNote(4, 1, 4, 1, "Ученик: Петров", "Репетитор · 8 класс",
                "Разобрали пределы последовательностей. Домашнее задание: № 4.12–4.18. Следующее занятие — четверг, 16:00.",
                "");
            AddNote(5, 4, 5, null, "Английский: времена", "Grammar · tenses",
                "Present Perfect vs Past Simple. Маркеры: already, yet, just, ever, never, ago, last week.",
                "");
            AddNote(6, 5, 7, null, "История: реформы", "История · XIX век",
                "Реформы Александра II: отмена крепостного права, земская, судебная, военная. Значение и последствия.",
                "");

            Knowledge.Add(new KnowledgeLevelItem(1, "red"));
            Knowledge.Add(new KnowledgeLevelItem(2, "red"));
            Knowledge.Add(new KnowledgeLevelItem(3, "yellow"));
            Knowledge.Add(new KnowledgeLevelItem(4, "green"));
            Knowledge.Add(new KnowledgeLevelItem(5, "yellow"));
            Knowledge.Add(new KnowledgeLevelItem(6, "green"));
            Knowledge.Add(new KnowledgeLevelItem(7, "green"));
            Knowledge.Add(new KnowledgeLevelItem(8, "yellow"));

            TrackedActual[1] = 390;
            TrackedActual[2] = 250;
            TrackedActual[3] = 165;
            TrackedActual[4] = 80;
            TrackedActual[5] = 100;
            TrackedActual[6] = 140;
            TrackedActual[7] = 60;
            TrackedActual[8] = 45;

            TrackedPlanned[1] = 480;
            TrackedPlanned[2] = 360;
            TrackedPlanned[3] = 240;
            TrackedPlanned[4] = 120;
            TrackedPlanned[5] = 150;
            TrackedPlanned[6] = 180;
            TrackedPlanned[7] = 90;
            TrackedPlanned[8] = 60;

            PauseBreakdown["phone"] = 22;
            PauseBreakdown["called"] = 7;
            PauseBreakdown["break"] = 15;
            PauseBreakdown["other"] = 8;

            Settings["language"] = "Русский";
            Settings["profile"] = "Студент";
            Settings["lead"] = "30";
            Settings["notifications"] = "1";
            Settings["autostart"] = "0";
            Settings["accent"] = "Синий";
            Settings["sound"] = "1";
            Settings["repeat"] = "1";
            Settings["dbPath"] = "data/organizer.db";
            Settings["userName"] = "Алексей Еланцев";
            Settings["email"] = "student@example.ru";

            ActiveTaskId = 1;
            SessionSeconds = 2535;
            DemoClockSeconds = 2535;
            IsPaused = false;
            PauseSecondsToday = 0;
            ActivePauseReason = "phone";
        }

        private static void AddLesson(int subjectId, int day, int sh, int sm, int eh, int em,
            string weekType, string type, string room, string teacher, bool recurring, int? studentId)
        {
            Lesson l = new Lesson();
            l.Id = _nextLessonId++;
            l.SubjectId = subjectId;
            l.DayOfWeek = day;
            l.Start = new TimeSpan(sh, sm, 0);
            l.End = new TimeSpan(eh, em, 0);
            l.WeekType = weekType;
            l.LessonType = type;
            l.Room = room;
            l.Teacher = teacher;
            l.IsRecurring = recurring;
            l.StudentId = studentId;
            Lessons.Add(l);
        }

        private static void AddNote(int id, int subjectId, int? lessonId, int? studentId, string title, string topic,
            string content, string file)
        {
            NoteItem n = new NoteItem();
            n.Id = id;
            if (id >= _nextNoteId) _nextNoteId = id + 1;
            n.SubjectId = subjectId;
            n.LessonId = lessonId;
            n.StudentId = studentId;
            n.Title = title;
            n.Topic = topic;
            n.Content = content;
            n.FilePath = file;
            n.CreatedAt = DemoToday.AddDays(-5);
            n.UpdatedAt = DemoToday.AddDays(-1);
            Notes.Add(n);
        }

        public static Subject GetSubject(int? id)
        {
            if (!id.HasValue) return null;
            for (int i = 0; i < Subjects.Count; i++)
            {
                if (Subjects[i].Id == id.Value) return Subjects[i];
            }
            return null;
        }

        public static string SubjectName(int? id)
        {
            Subject s = GetSubject(id);
            return s == null ? "Без предмета" : s.ShortName;
        }

        public static string SubjectFullName(int? id)
        {
            Subject s = GetSubject(id);
            return s == null ? "Без предмета" : s.Name;
        }

        public static Color SubjectColor(int? id)
        {
            Subject s = GetSubject(id);
            return s == null ? Ui.Muted : s.Color;
        }

        public static Lesson GetLesson(int? id)
        {
            if (!id.HasValue) return null;
            for (int i = 0; i < Lessons.Count; i++)
            {
                if (Lessons[i].Id == id.Value) return Lessons[i];
            }
            return null;
        }

        public static TaskItem GetTask(int id)
        {
            for (int i = 0; i < Tasks.Count; i++)
            {
                if (Tasks[i].Id == id) return Tasks[i];
            }
            return null;
        }

        public static NoteItem GetNote(int id)
        {
            for (int i = 0; i < Notes.Count; i++)
            {
                if (Notes[i].Id == id) return Notes[i];
            }
            return null;
        }

        public static StudentProfile GetStudent(int? id)
        {
            if (!id.HasValue) return null;
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].Id == id.Value) return Students[i];
            }
            return null;
        }

        public static KnowledgeLevelItem GetKnowledge(int subjectId)
        {
            for (int i = 0; i < Knowledge.Count; i++)
            {
                if (Knowledge[i].SubjectId == subjectId) return Knowledge[i];
            }
            return null;
        }

        public static int NextSubjectId()
        {
            int max = 0;
            for (int i = 0; i < Subjects.Count; i++) if (Subjects[i].Id > max) max = Subjects[i].Id;
            return max + 1;
        }

        public static int NextLessonId()
        {
            int max = 0;
            for (int i = 0; i < Lessons.Count; i++) if (Lessons[i].Id > max) max = Lessons[i].Id;
            return max + 1;
        }

        public static int NextTaskId()
        {
            int max = 0;
            for (int i = 0; i < Tasks.Count; i++) if (Tasks[i].Id > max) max = Tasks[i].Id;
            return max + 1;
        }

        public static int NextNoteId()
        {
            int max = 0;
            for (int i = 0; i < Notes.Count; i++) if (Notes[i].Id > max) max = Notes[i].Id;
            return max + 1;
        }

        public static DateTime GetWeekStart(DateTime d)
        {
            int diff = ((int)d.DayOfWeek + 6) % 7;
            return d.Date.AddDays(-diff);
        }

        public static int IsoWeek(DateTime d)
        {
            DayOfWeek dow = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(d);
            if (dow >= DayOfWeek.Monday && dow <= DayOfWeek.Wednesday)
            {
                d = d.AddDays(3);
            }
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
                d, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        public static bool IsOddWeek(DateTime d)
        {
            return IsoWeek(d) % 2 == 1;
        }

        public static int DayNumber(DateTime d)
        {
            return d.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)d.DayOfWeek;
        }

        public static bool WeekTypeMatches(string weekType, bool oddParity)
        {
            if (weekType == "both") return true;
            if (oddParity) return weekType == "odd";
            return weekType == "even";
        }

        public static List<Lesson> GetLessonsForDate(DateTime date, bool oddParity, bool includeExtra)
        {
            List<Lesson> result = new List<Lesson>();
            int day = DayNumber(date);
            for (int i = 0; i < Lessons.Count; i++)
            {
                Lesson l = Lessons[i];
                if (l.DayOfWeek != day) continue;
                if (!WeekTypeMatches(l.WeekType, oddParity)) continue;
                if (!includeExtra && l.LessonType == "extra") continue;
                if (IsCancelled(l.Id, date)) continue;
                result.Add(l);
            }
            result.Sort(delegate (Lesson a, Lesson b) { return a.Start.CompareTo(b.Start); });
            return result;
        }

        public static string OccurrenceKey(int lessonId, DateTime date)
        {
            return lessonId.ToString() + "|" + date.ToString("yyyyMMdd");
        }

        public static bool IsCancelled(int lessonId, DateTime date)
        {
            return CancelledOccurrences.Contains(OccurrenceKey(lessonId, date));
        }

        public static void CancelOccurrence(int lessonId, DateTime date)
        {
            string key = OccurrenceKey(lessonId, date);
            if (!CancelledOccurrences.Contains(key)) CancelledOccurrences.Add(key);
        }

        public static int RestoreWeekOccurrences(DateTime weekStart)
        {
            int removed = 0;
            for (int i = CancelledOccurrences.Count - 1; i >= 0; i--)
            {
                string[] parts = CancelledOccurrences[i].Split('|');
                if (parts.Length != 2) continue;
                DateTime d;
                if (!DateTime.TryParseExact(parts[1], "yyyyMMdd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out d)) continue;
                if (d >= weekStart.Date && d < weekStart.Date.AddDays(7))
                {
                    CancelledOccurrences.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public static List<LessonOccurrence> GetWeekLessons(DateTime weekStart, bool oddParity,
            int? subjectId, string type, string search)
        {
            List<LessonOccurrence> result = new List<LessonOccurrence>();
            for (int d = 0; d < 7; d++)
            {
                DateTime date = weekStart.AddDays(d);
                List<Lesson> list = GetLessonsForDate(date, oddParity, true);
                for (int i = 0; i < list.Count; i++)
                {
                    Lesson l = list[i];
                    if (subjectId.HasValue && l.SubjectId != subjectId.Value) continue;
                    if (!string.IsNullOrEmpty(type) && type != "all" && l.LessonType != type) continue;
                    if (!string.IsNullOrEmpty(search))
                    {
                        string q = search.Trim().ToLowerInvariant();
                        string hay = (SubjectFullName(l.SubjectId) + " " + SubjectName(l.SubjectId) + " " +
                            l.Room + " " + l.Teacher + " " + Ui.LessonTypeLabel(l.LessonType)).ToLowerInvariant();
                        if (hay.IndexOf(q) < 0) continue;
                    }
                    result.Add(new LessonOccurrence(date, l));
                }
            }
            return result;
        }

        public static DayLayout BuildDayLayout(DateTime date, bool oddParity, bool includeExtra,
            TimeSpan dayStart, TimeSpan dayEnd)
        {
            DayLayout layout = new DayLayout();
            layout.Date = date;
            layout.DayStart = dayStart;
            layout.DayEnd = dayEnd;

            List<Lesson> all = GetLessonsForDate(date, oddParity, includeExtra);
            for (int i = 0; i < all.Count; i++)
            {
                Lesson l = all[i];
                if (l.End <= dayStart || l.Start >= dayEnd) continue;
                layout.Lessons.Add(l);
            }

            TimeSpan cursor = dayStart;
            string previous = null;
            for (int i = 0; i < layout.Lessons.Count; i++)
            {
                Lesson l = layout.Lessons[i];
                if (l.Start > cursor)
                {
                    layout.Windows.Add(new TimeWindow(cursor, l.Start, previous, SubjectName(l.SubjectId)));
                }
                if (l.End > cursor) cursor = l.End;
                previous = SubjectName(l.SubjectId);
            }
            if (cursor < dayEnd)
            {
                layout.Windows.Add(new TimeWindow(cursor, dayEnd, previous, null));
            }
            return layout;
        }

        public static List<SubjectStat> GetSubjectStats()
        {
            List<SubjectStat> result = new List<SubjectStat>();
            for (int i = 0; i < Subjects.Count; i++)
            {
                Subject s = Subjects[i];
                SubjectStat st = new SubjectStat();
                st.SubjectId = s.Id;
                int a;
                int p;
                if (!TrackedActual.TryGetValue(s.Id, out a)) a = 0;
                if (!TrackedPlanned.TryGetValue(s.Id, out p)) p = 0;
                st.ActualMinutes = a;
                st.PlannedMinutes = p;
                st.PausedSeconds = s.Id == 1 ? 1320 : (s.Id == 2 ? 540 : (s.Id == 3 ? 300 : 120));
                result.Add(st);
            }
            result.Sort(delegate (SubjectStat x, SubjectStat y) { return y.ActualMinutes.CompareTo(x.ActualMinutes); });
            return result;
        }

        public static List<string> GetProblems()
        {
            List<string> list = new List<string>();
            List<SubjectStat> stats = GetSubjectStats();
            for (int i = 0; i < stats.Count; i++)
            {
                SubjectStat st = stats[i];
                if (st.PlannedMinutes > 0 && st.Ratio < 0.75)
                {
                    int gap = (int)Math.Round((1 - st.Ratio) * 100);
                    list.Add(SubjectName(st.SubjectId) + ": факт меньше плана на " + gap + "%");
                }
            }
            Dictionary<int, int> overdue = new Dictionary<int, int>();
            for (int i = 0; i < Tasks.Count; i++)
            {
                TaskItem t = Tasks[i];
                if (!t.IsOverdue || !t.SubjectId.HasValue) continue;
                int n;
                overdue.TryGetValue(t.SubjectId.Value, out n);
                overdue[t.SubjectId.Value] = n + 1;
            }
            foreach (KeyValuePair<int, int> pair in overdue)
            {
                list.Add(SubjectName(pair.Key) + ": " + pair.Value + " " +
                    Ui.Plural(pair.Value, "просроченный дедлайн", "просроченных дедлайна", "просроченных дедлайнов"));
            }
            if (list.Count == 0)
            {
                list.Add("Проблемных предметов не найдено — отличная работа!");
            }
            return list;
        }

        public static List<ActivityCell> GetActivityCells(DateTime start, int days)
        {
            List<ActivityCell> list = new List<ActivityCell>();
            int[] demoWeek = new int[] { 3, 1, 2, 3, 0, 2, 1 };
            for (int i = 0; i < days; i++)
            {
                DateTime date = start.Date.AddDays(i);
                int value;
                if (date >= new DateTime(2025, 11, 3) && date <= new DateTime(2025, 11, 9))
                {
                    value = demoWeek[(date - new DateTime(2025, 11, 3)).Days];
                }
                else
                {
                    int seed = Math.Abs(date.DayOfYear * 37 + date.Day * 11 + date.Month * 7);
                    value = seed % 5;
                }
                string label = Ui.DayShort(date.DayOfWeek) + " " + date.ToString("dd", Ui.Ru);
                list.Add(new ActivityCell(date, value, label));
            }
            return list;
        }

        public static void RecordPause(string reason, int seconds)
        {
            int v;
            PauseBreakdown.TryGetValue(reason, out v);
            PauseBreakdown[reason] = v + seconds / 60;
        }

        public static void StartTask(TaskItem task)
        {
            if (task == null) return;
            if (ActiveTaskId.HasValue && ActiveTaskId.Value != task.Id)
            {
                StopActiveTask();
            }
            ActiveTaskId = task.Id;
            SessionSeconds = 0;
            PauseSecondsToday = 0;
            IsPaused = false;
            ActivePauseReason = "phone";
            task.Status = "in_progress";
        }

        public static void PauseActiveTask()
        {
            PauseActiveTask("phone");
        }

        public static void PauseActiveTask(string reason)
        {
            if (!ActiveTaskId.HasValue || IsPaused) return;
            IsPaused = true;
            ActivePauseReason = string.IsNullOrEmpty(reason) ? "phone" : reason;
        }

        public static void ResumeActiveTask()
        {
            if (!ActiveTaskId.HasValue || !IsPaused) return;
            TaskItem t = GetTask(ActiveTaskId.Value);
            if (t != null) t.PausedSeconds += PauseSecondsToday;
            RecordPause(ActivePauseReason, PauseSecondsToday);
            PauseSecondsToday = 0;
            IsPaused = false;
        }

        public static void StopActiveTask()
        {
            if (ActiveTaskId.HasValue)
            {
                TaskItem t = GetTask(ActiveTaskId.Value);
                if (t != null)
                {
                    t.ActualMinutes += SessionSeconds / 60;
                    if (IsPaused)
                    {
                        t.PausedSeconds += PauseSecondsToday;
                        RecordPause(ActivePauseReason, PauseSecondsToday);
                    }
                }
            }
            ActiveTaskId = null;
            SessionSeconds = 0;
            PauseSecondsToday = 0;
            IsPaused = false;
            ActivePauseReason = "phone";
        }

        public static string GetSetting(string key, string fallback)
        {
            string v;
            if (Settings.TryGetValue(key, out v)) return v;
            return fallback;
        }

        public static void SetSetting(string key, string value)
        {
            Settings[key] = value;
        }

        public static int CountTasksInProgress()
        {
            int n = 0;
            for (int i = 0; i < Tasks.Count; i++) if (Tasks[i].Status == "in_progress") n++;
            return n;
        }

        public static string ProjectDirectory
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        public static string ResolvePath(string relative)
        {
            if (string.IsNullOrEmpty(relative)) return "";
            if (Path.IsPathRooted(relative)) return relative;
            return Path.Combine(ProjectDirectory, relative);
        }
    }
}
