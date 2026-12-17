using System;
using System.Collections.Generic;
using System.Drawing;

namespace StudyOrganizer
{
    public class Subject
    {
        public int Id;
        public string Name;
        public string ShortName;
        public string Type;          // school / university / student_lesson
        public Color Color;
        public DateTime CreatedAt;

        public Subject(int id, string name, string shortName, string type, Color color)
        {
            Id = id;
            Name = name;
            ShortName = shortName;
            Type = type;
            Color = color;
            CreatedAt = AppState.DemoToday;
        }
    }

    public class Lesson
    {
        public int Id;
        public int SubjectId;
        public int DayOfWeek;        // 1 = понедельник ... 7 = воскресенье
        public TimeSpan Start;
        public TimeSpan End;
        public string WeekType;      // odd / even / both
        public string LessonType;    // lecture / seminar / lab / exam / lesson / extra
        public string Room;
        public string Teacher;
        public bool IsRecurring;
        public int? StudentId;

        public int DurationMinutes
        {
            get { return (int)Math.Round((End - Start).TotalMinutes); }
        }
    }

    public class TaskItem
    {
        public int Id;
        public int? SubjectId;
        public int? LessonId;
        public string Title;
        public string Description;
        public DateTime Deadline;
        public string Priority;      // high / medium / low
        public double DynamicPriority;
        public string PriorityReason;
        public int PlannedMinutes;
        public int ActualMinutes;
        public string Status;        // new / in_progress / done / cancelled
        public int RemindMinutes;
        public bool ReminderSent;
        public DateTime CreatedAt;
        public int PausedSeconds;

        public bool IsOverdue
        {
            get { return Status != "done" && Status != "cancelled" && Deadline < AppState.DemoNow; }
        }
    }

    public class NoteItem
    {
        public int Id;
        public int? SubjectId;
        public int? LessonId;
        public int? StudentId;
        public string Title;
        public string Topic;
        public string Content;
        public string FilePath;
        public DateTime CreatedAt;
        public DateTime UpdatedAt;

        public string FileName
        {
            get
            {
                if (string.IsNullOrEmpty(FilePath)) return "";
                try { return System.IO.Path.GetFileName(FilePath); }
                catch { return FilePath; }
            }
        }
    }

    public class StudentProfile
    {
        public int Id;
        public string Name;
        public int? SubjectId;
        public string NotesSummary;

        public StudentProfile(int id, string name, int? subjectId, string summary)
        {
            Id = id;
            Name = name;
            SubjectId = subjectId;
            NotesSummary = summary;
        }
    }

    public class KnowledgeLevelItem
    {
        public int SubjectId;
        public string Level; // red / yellow / green

        public KnowledgeLevelItem(int subjectId, string level)
        {
            SubjectId = subjectId;
            Level = level;
        }
    }

    public class TimeWindow
    {
        public TimeSpan From;
        public TimeSpan To;
        public string BeforeTitle;
        public string AfterTitle;

        public TimeWindow(TimeSpan from, TimeSpan to, string before, string after)
        {
            From = from;
            To = to;
            BeforeTitle = before;
            AfterTitle = after;
        }

        public int Minutes
        {
            get { return (int)Math.Round((To - From).TotalMinutes); }
        }

        public string BetweenText
        {
            get
            {
                if (string.IsNullOrEmpty(BeforeTitle) && string.IsNullOrEmpty(AfterTitle))
                    return "свободное время";
                if (string.IsNullOrEmpty(BeforeTitle))
                    return "до «" + AfterTitle + "»";
                if (string.IsNullOrEmpty(AfterTitle))
                    return "после «" + BeforeTitle + "»";
                return "между «" + BeforeTitle + "» и «" + AfterTitle + "»";
            }
        }
    }

    public class DayLayout
    {
        public DateTime Date;
        public TimeSpan DayStart;
        public TimeSpan DayEnd;
        public List<Lesson> Lessons = new List<Lesson>();
        public List<TimeWindow> Windows = new List<TimeWindow>();

        public int BusyMinutes
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < Lessons.Count; i++) sum += Lessons[i].DurationMinutes;
                return sum;
            }
        }

        public int WindowMinutes
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < Windows.Count; i++) sum += Windows[i].Minutes;
                return sum;
            }
        }
    }

    public class LessonOccurrence
    {
        public DateTime Date;
        public Lesson Lesson;

        public LessonOccurrence(DateTime date, Lesson lesson)
        {
            Date = date;
            Lesson = lesson;
        }
    }

    public class SubjectStat
    {
        public int SubjectId;
        public int PlannedMinutes;
        public int ActualMinutes;
        public int PausedSeconds;

        public double Ratio
        {
            get
            {
                if (PlannedMinutes <= 0) return 0;
                return (double)ActualMinutes / PlannedMinutes;
            }
        }

        public int Percent
        {
            get { return (int)Math.Round(Ratio * 100); }
        }
    }

    public class ActivityCell
    {
        public DateTime Date;
        public int Intensity; // 0..4
        public string Label;

        public ActivityCell(DateTime date, int intensity, string label)
        {
            Date = date;
            Intensity = intensity;
            Label = label;
        }
    }
}
