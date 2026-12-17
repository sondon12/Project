using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class StatsScreen : ScreenBase
    {
        private readonly Card _toolbar;
        private readonly Card _barsCard;
        private readonly Card _trafficCard;
        private readonly Card _planCard;
        private readonly Card _problemsCard;
        private readonly Card _activityCard;
        private readonly Card _footer;
        private readonly StatsBars _bars;
        private readonly TrafficLights _traffic;
        private readonly PlanFactList _planFact;
        private readonly ProblemsList _problems;
        private readonly ActivityMap _activity;
        private readonly PauseSummary _pause;
        private readonly Label _title;
        private readonly Label _subtitle;
        private readonly Label _rangeLabel;
        private readonly FlatButton _prev;
        private readonly FlatButton _next;
        private readonly FlatButton _levelButton;
        private readonly SegmentedControl _period;
        private readonly Label _periodLabel;

        private List<SubjectStat> _stats = new List<SubjectStat>();
        private DateTime _anchor = AppState.InitialWeekStart;
        private int _periodIndex;
        private double _scale = 1.0;

        public StatsScreen()
        {
            ScreenKey = "stats";
            ScreenTitle = "Статистика";
            Padding = new Padding(22, 18, 22, 18);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Color.Transparent;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            Controls.Add(root);

            _toolbar = new Card();
            _toolbar.ShowTitle = false;
            _toolbar.Dock = DockStyle.Fill;
            _toolbar.Margin = new Padding(0, 0, 0, 10);
            root.Controls.Add(_toolbar, 0, 0);

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.ColumnCount = 2;
            grid.RowCount = 3;
            grid.BackColor = Color.Transparent;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
            grid.Margin = new Padding(0);
            root.Controls.Add(grid, 0, 1);

            _barsCard = MakeCard("Время по предметам", "Фактическое время за период", new Padding(0, 0, 10, 10));
            grid.Controls.Add(_barsCard, 0, 0);
            _bars = new StatsBars();
            _bars.Dock = DockStyle.Fill;
            _barsCard.Controls.Add(_bars);

            _trafficCard = MakeCard("«Светофор» знаний", "Текущий уровень освоения предметов", new Padding(10, 0, 0, 10));
            grid.Controls.Add(_trafficCard, 1, 0);
            _traffic = new TrafficLights();
            _traffic.Dock = DockStyle.Fill;
            _trafficCard.Controls.Add(_traffic);

            _levelButton = new FlatButton("Обновить уровень", "chevron-down", ButtonVariant.Ghost, 156, 28);
            _levelButton.Click += delegate { ShowLevelMenu(); };
            _trafficCard.Controls.Add(_levelButton);
            _trafficCard.Resize += delegate
            {
                _levelButton.Location = new Point(Math.Max(0, _trafficCard.Width - 18 - 156), 10);
            };

            _planCard = MakeCard("План / Факт", "Сравнение запланированного и фактического времени", new Padding(0, 10, 10, 10));
            grid.Controls.Add(_planCard, 0, 1);
            _planFact = new PlanFactList();
            _planFact.Dock = DockStyle.Fill;
            _planCard.Controls.Add(_planFact);

            _problemsCard = MakeCard("Проблемные предметы", "На что стоит обратить внимание", new Padding(10, 10, 0, 10));
            grid.Controls.Add(_problemsCard, 1, 1);
            _problems = new ProblemsList();
            _problems.Dock = DockStyle.Fill;
            _problemsCard.Controls.Add(_problems);

            _activityCard = MakeCard("Карта активности", "Интенсивность занятий по дням", new Padding(0, 10, 0, 0));
            grid.Controls.Add(_activityCard, 0, 2);
            grid.SetColumnSpan(_activityCard, 2);
            _activity = new ActivityMap();
            _activity.Dock = DockStyle.Fill;
            _activityCard.Controls.Add(_activity);

            _footer = new Card();
            _footer.ShowTitle = false;
            _footer.Dock = DockStyle.Fill;
            _footer.Margin = new Padding(0);
            root.Controls.Add(_footer, 0, 2);

            _pause = new PauseSummary();
            _pause.Dock = DockStyle.Fill;
            _footer.Controls.Add(_pause);

            _title = MakeLabel("Статистика", 14f, FontStyle.Bold, Ui.Text);
            _title.SetBounds(18, 8, 260, 26);
            _toolbar.Controls.Add(_title);

            _subtitle = MakeLabel("Учебная аналитика: время, план и проблемные зоны", 8.5f, FontStyle.Regular, Ui.Muted);
            _subtitle.SetBounds(18, 34, 380, 18);
            _toolbar.Controls.Add(_subtitle);

            _periodLabel = MakeLabel("Период", 8.5f, FontStyle.Bold, Ui.TextSoft);
            _periodLabel.TextAlign = ContentAlignment.MiddleRight;
            _toolbar.Controls.Add(_periodLabel);

            _period = new SegmentedControl();
            _period.Options.AddRange(new string[] { "Неделя", "Месяц", "Семестр" });
            _period.Strong = true;
            _period.SetSelectedSilent(0);
            _period.SelectedIndexChanged += delegate
            {
                _periodIndex = _period.SelectedIndex;
                _anchor = AppState.InitialWeekStart;
                UpdateStats();
            };
            _toolbar.Controls.Add(_period);

            _prev = new FlatButton("", "chevron-left", ButtonVariant.Secondary, 34, 34);
            _prev.Click += delegate { Shift(-1); };
            _toolbar.Controls.Add(_prev);

            _next = new FlatButton("", "chevron-right", ButtonVariant.Secondary, 34, 34);
            _next.Click += delegate { Shift(1); };
            _toolbar.Controls.Add(_next);

            _rangeLabel = MakeLabel("", 10f, FontStyle.Bold, Ui.Text);
            _rangeLabel.TextAlign = ContentAlignment.MiddleCenter;
            _toolbar.Controls.Add(_rangeLabel);

            _toolbar.Resize += delegate { LayoutToolbar(); };
            LayoutToolbar();
            UpdateStats();
        }

        private Card MakeCard(string title, string subtitle, Padding margin)
        {
            Card c = new Card();
            c.Title = title;
            c.Subtitle = subtitle;
            c.Dock = DockStyle.Fill;
            c.Margin = margin;
            c.Padding = new Padding(18, 58, 18, 12);
            return c;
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
            _next.Location = new Point(w - 18 - 34, 20);
            _rangeLabel.SetBounds(_next.Left - 8 - 196, 20, 196, 34);
            _prev.Location = new Point(_rangeLabel.Left - 8 - 34, 20);
            _period.SetBounds(_prev.Left - 14 - 246, 20, 246, 34);
            _periodLabel.SetBounds(_period.Left - 62, 20, 56, 34);
            _levelButton.Location = new Point(_trafficCard.Width - 18 - 156, 10);
        }

        private void Shift(int direction)
        {
            int step = _periodIndex == 0 ? 7 : (_periodIndex == 1 ? 28 : 84);
            _anchor = _anchor.AddDays(step * direction);
            UpdateStats();
        }

        private void ShowLevelMenu()
        {
            ContextMenuStrip menu = UiMenu.Create();
            for (int i = 0; i < _stats.Count; i++)
            {
                SubjectStat st = _stats[i];
                KnowledgeLevelItem k = AppState.GetKnowledge(st.SubjectId);
                string level = k == null ? "green" : k.Level;
                ToolStripMenuItem item = UiMenu.Item(
                    AppState.SubjectName(st.SubjectId) + " · " + Ui.LevelLabel(level), "dot", null);
                int subjectId = st.SubjectId;
                item.Click += delegate { CycleLevel(subjectId); };
                menu.Items.Add(item);
            }
            menu.Show(_levelButton, new Point(0, _levelButton.Height + 4));
        }

        private void CycleLevel(int subjectId)
        {
            KnowledgeLevelItem k = AppState.GetKnowledge(subjectId);
            if (k == null)
            {
                k = new KnowledgeLevelItem(subjectId, "green");
                AppState.Knowledge.Add(k);
            }
            if (k.Level == "green") k.Level = "yellow";
            else if (k.Level == "yellow") k.Level = "red";
            else k.Level = "green";
            _traffic.Invalidate();
            Main.ShowToast("Уровень обновлён", AppState.SubjectName(subjectId) + " · " + Ui.LevelLabel(k.Level), null);
        }

        private void UpdateStats()
        {
            _stats = AppState.GetSubjectStats();
            _scale = _periodIndex == 0 ? 1.0 : (_periodIndex == 1 ? 4.0 : 16.0);

            _bars.Stats = _stats;
            _bars.ScaleFactor = _scale;
            _bars.Invalidate();

            _traffic.Stats = _stats;
            _traffic.Invalidate();

            _planFact.Stats = _stats;
            _planFact.ScaleFactor = _scale;
            _planFact.Invalidate();

            _problems.Problems = AppState.GetProblems();
            _problems.Invalidate();

            int days = _periodIndex == 0 ? 7 : (_periodIndex == 1 ? 28 : 84);
            _activity.Cells = AppState.GetActivityCells(_anchor, days);
            _activity.Columns = 7;
            _activity.Invalidate();

            _pause.Data = AppState.PauseBreakdown;
            _pause.ScaleFactor = _scale;
            _pause.Invalidate();

            DateTime end = _anchor.AddDays(days - 1);
            string text;
            if (_anchor.Year == end.Year)
                text = _anchor.ToString("dd.MM", Ui.Ru) + " – " + end.ToString("dd.MM.yyyy", Ui.Ru);
            else
                text = _anchor.ToString("dd.MM.yyyy", Ui.Ru) + " – " + end.ToString("dd.MM.yyyy", Ui.Ru);
            _rangeLabel.Text = text;
            _subtitle.Text = "Учебная аналитика · " + (_periodIndex == 0 ? "неделя" :
                (_periodIndex == 1 ? "месяц" : "семестр")) + " · данные прототипа";
        }

        public override void OnActivated()
        {
            UpdateStats();
        }

        public override void OnDataChanged()
        {
            UpdateStats();
        }
    }
}
