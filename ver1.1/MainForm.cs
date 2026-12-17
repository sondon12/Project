using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class MainForm : Form
    {
        private readonly Panel _header;
        private readonly Panel _sidebar;
        private readonly Panel _contentHost;
        private readonly TabStrip _tabs;
        private readonly Panel _emptyPanel;
        private readonly Card _emptyCard;

        private readonly BrandMark _brand;
        private readonly Label _appTitle;
        private readonly Label _appSubtitle;
        private readonly FlatButton _menuFile;
        private readonly FlatButton _menuEdit;
        private readonly FlatButton _menuView;
        private readonly FlatButton _menuSettings;
        private readonly FlatButton _menuHelp;
        private readonly FlatButton _bell;
        private readonly Panel _bellDot;
        private readonly FlatButton _userButton;
        private readonly Avatar _avatar;

        private readonly SidebarItem _navSchedule;
        private readonly SidebarItem _navTasks;
        private readonly SidebarItem _navNotes;
        private readonly SidebarItem _navStats;
        private readonly SidebarItem _navSubjects;
        private readonly SidebarItem _navSettings;
        private readonly Label _studyLabel;
        private readonly Label _manageLabel;
        private readonly StatusBox _status;

        private readonly Timer _clock;
        private readonly Timer _demoTimer;
        private readonly Dictionary<string, ScreenBase> _screens = new Dictionary<string, ScreenBase>();
        private string _activeKey;
        private ToastForm _toast;

        public MainForm()
        {
            Text = "Десктопный органайзер для учебы";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1380, 880);
            MinimumSize = new Size(1180, 760);
            BackColor = Ui.Bg;
            Font = Ui.Font(9.5f);
            ForeColor = Ui.Text;
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;
            DoubleBuffered = true;
            try { Icon = CreateAppIcon(); }
            catch { }

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Ui.Bg;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            _header = new Panel();
            _header.Dock = DockStyle.Fill;
            _header.BackColor = Ui.Surface;
            _header.Margin = new Padding(0);
            root.Controls.Add(_header, 0, 0);
            _header.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Ui.Border, 1f))
                {
                    e.Graphics.DrawLine(p, 0, _header.Height - 1, _header.Width, _header.Height - 1);
                }
            };

            _tabs = new TabStrip();
            _tabs.Dock = DockStyle.Fill;
            _tabs.Margin = new Padding(0);
            root.Controls.Add(_tabs, 0, 1);
            _tabs.TabSelected += delegate(string key) { ShowScreen(key); };
            _tabs.TabClosed += delegate(string key) { OnTabClosed(key); };

            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = Ui.Bg;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 238));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(body, 0, 2);

            _sidebar = new Panel();
            _sidebar.Dock = DockStyle.Fill;
            _sidebar.BackColor = Ui.Surface;
            _sidebar.Margin = new Padding(0);
            _sidebar.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Ui.Border, 1f))
                {
                    e.Graphics.DrawLine(p, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
                }
            };
            body.Controls.Add(_sidebar, 0, 0);

            _contentHost = new Panel();
            _contentHost.Dock = DockStyle.Fill;
            _contentHost.BackColor = Ui.Bg;
            _contentHost.Margin = new Padding(0);
            body.Controls.Add(_contentHost, 1, 0);

            // ---------- header ----------
            _brand = new BrandMark();
            _brand.SetBounds(18, 11, 36, 36);
            _header.Controls.Add(_brand);

            _appTitle = new Label();
            _appTitle.Text = "Десктопный органайзер";
            _appTitle.Font = Ui.Font(11.5f, FontStyle.Bold);
            _appTitle.ForeColor = Ui.Text;
            _appTitle.BackColor = Color.Transparent;
            _appTitle.TextAlign = ContentAlignment.MiddleLeft;
            _appTitle.SetBounds(64, 6, 230, 24);
            _header.Controls.Add(_appTitle);

            _appSubtitle = new Label();
            _appSubtitle.Text = "для учебы · прототип 1.0";
            _appSubtitle.Font = Ui.Font(8.5f);
            _appSubtitle.ForeColor = Ui.Muted;
            _appSubtitle.BackColor = Color.Transparent;
            _appSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            _appSubtitle.SetBounds(64, 28, 230, 18);
            _header.Controls.Add(_appSubtitle);

            _menuFile = MakeMenuButton("Файл");
            _menuEdit = MakeMenuButton("Правка");
            _menuView = MakeMenuButton("Вид");
            _menuSettings = MakeMenuButton("Настройки");
            _menuHelp = MakeMenuButton("Помощь");
            _header.Controls.Add(_menuFile);
            _header.Controls.Add(_menuEdit);
            _header.Controls.Add(_menuView);
            _header.Controls.Add(_menuSettings);
            _header.Controls.Add(_menuHelp);

            _menuFile.Click += delegate { ShowMenu(_menuFile, BuildFileMenu()); };
            _menuEdit.Click += delegate { ShowMenu(_menuEdit, BuildEditMenu()); };
            _menuView.Click += delegate { ShowMenu(_menuView, BuildViewMenu()); };
            _menuSettings.Click += delegate { ShowMenu(_menuSettings, BuildSettingsMenu()); };
            _menuHelp.Click += delegate { ShowMenu(_menuHelp, BuildHelpMenu()); };

            _bell = new FlatButton("", "bell", ButtonVariant.Ghost, 34, 34);
            _bell.Click += delegate { ShowDemoToast(); };
            _header.Controls.Add(_bell);

            _bellDot = new Panel();
            _bellDot.Size = new Size(9, 9);
            _bellDot.BackColor = Ui.Surface;
            _bellDot.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(Ui.Red))
                {
                    e.Graphics.FillEllipse(b, 0, 0, 8, 8);
                }
            };
            _header.Controls.Add(_bellDot);
            _bellDot.BringToFront();

            _userButton = new FlatButton("Студент", "chevron-down", ButtonVariant.Ghost, 112, 34);
            _userButton.Click += delegate { ShowMenu(_userButton, BuildProfileMenu()); };
            _header.Controls.Add(_userButton);

            _avatar = new Avatar();
            _avatar.SetBounds(0, 12, 34, 34);
            _header.Controls.Add(_avatar);

            _header.Resize += delegate { LayoutHeader(); };

            // ---------- sidebar ----------
            _studyLabel = new Label();
            _studyLabel.Text = "УЧЁБА";
            _studyLabel.Font = Ui.Font(7.5f, FontStyle.Bold);
            _studyLabel.ForeColor = Ui.Muted;
            _studyLabel.BackColor = Color.Transparent;
            _studyLabel.TextAlign = ContentAlignment.MiddleLeft;
            _sidebar.Controls.Add(_studyLabel);

            _navSchedule = MakeNav("Расписание", "calendar", "schedule");
            _navTasks = MakeNav("Задачи", "tasks", "tasks");
            _navNotes = MakeNav("Заметки", "notes", "notes");
            _navStats = MakeNav("Статистика", "stats", "stats");

            _manageLabel = new Label();
            _manageLabel.Text = "УПРАВЛЕНИЕ";
            _manageLabel.Font = Ui.Font(7.5f, FontStyle.Bold);
            _manageLabel.ForeColor = Ui.Muted;
            _manageLabel.BackColor = Color.Transparent;
            _manageLabel.TextAlign = ContentAlignment.MiddleLeft;
            _sidebar.Controls.Add(_manageLabel);

            _navSubjects = MakeNav("Предметы", "book", "subjects");
            _navSettings = MakeNav("Настройки", "gear", "settings");

            _status = new StatusBox();
            _sidebar.Controls.Add(_status);

            _sidebar.Resize += delegate { LayoutSidebar(); };

            // ---------- empty state ----------
            _emptyPanel = new Panel();
            _emptyPanel.Dock = DockStyle.Fill;
            _emptyPanel.BackColor = Ui.Bg;
            _emptyPanel.Visible = false;
            _contentHost.Controls.Add(_emptyPanel);

            _emptyCard = new Card();
            _emptyCard.ShowTitle = false;
            _emptyCard.Size = new Size(540, 310);
            _emptyPanel.Controls.Add(_emptyCard);

            IconView emptyIcon = new IconView();
            emptyIcon.IconName = "grid";
            emptyIcon.IconColor = Color.FromArgb(180, 191, 210);
            emptyIcon.Weight = 1.5f;
            emptyIcon.SetBounds(244, 34, 52, 52);
            _emptyCard.Controls.Add(emptyIcon);

            Label emptyTitle = new Label();
            emptyTitle.Text = "Нет открытых вкладок";
            emptyTitle.Font = Ui.Font(13f, FontStyle.Bold);
            emptyTitle.ForeColor = Ui.Text;
            emptyTitle.BackColor = Color.Transparent;
            emptyTitle.TextAlign = ContentAlignment.MiddleCenter;
            emptyTitle.SetBounds(0, 96, _emptyCard.Width, 26);
            _emptyCard.Controls.Add(emptyTitle);

            Label emptySub = new Label();
            emptySub.Text = "Откройте раздел, чтобы продолжить работу";
            emptySub.Font = Ui.Font(9f);
            emptySub.ForeColor = Ui.Muted;
            emptySub.BackColor = Color.Transparent;
            emptySub.TextAlign = ContentAlignment.MiddleCenter;
            emptySub.SetBounds(0, 124, _emptyCard.Width, 20);
            _emptyCard.Controls.Add(emptySub);

            FlatButton emptySchedule = new FlatButton("Расписание", "calendar", ButtonVariant.Soft, 148, 36);
            emptySchedule.Location = new Point(44, 180);
            emptySchedule.Click += delegate { Navigate("schedule"); };
            _emptyCard.Controls.Add(emptySchedule);

            FlatButton emptyTasks = new FlatButton("Задачи", "tasks", ButtonVariant.Secondary, 132, 36);
            emptyTasks.Location = new Point(204, 180);
            emptyTasks.Click += delegate { Navigate("tasks"); };
            _emptyCard.Controls.Add(emptyTasks);

            FlatButton emptyNotes = new FlatButton("Заметки", "notes", ButtonVariant.Secondary, 132, 36);
            emptyNotes.Location = new Point(348, 180);
            emptyNotes.Click += delegate { Navigate("notes"); };
            _emptyCard.Controls.Add(emptyNotes);

            Label emptyHint = new Label();
            emptyHint.Text = "Ctrl+1…7 — быстрый переход между разделами";
            emptyHint.Font = Ui.Font(8.5f);
            emptyHint.ForeColor = Ui.Muted;
            emptyHint.BackColor = Color.Transparent;
            emptyHint.TextAlign = ContentAlignment.MiddleCenter;
            emptyHint.SetBounds(0, 248, _emptyCard.Width, 20);
            _emptyCard.Controls.Add(emptyHint);

            _emptyPanel.Resize += delegate
            {
                _emptyCard.Location = new Point(
                    Math.Max(0, (_emptyPanel.Width - _emptyCard.Width) / 2),
                    Math.Max(0, (_emptyPanel.Height - _emptyCard.Height) / 2));
            };

            _clock = new Timer();
            _clock.Interval = 1000;
            _clock.Tick += delegate { OnClock(); };
            _clock.Start();

            _demoTimer = new Timer();
            _demoTimer.Interval = 1700;
            _demoTimer.Tick += delegate
            {
                _demoTimer.Stop();
                if (AppState.GetSetting("notifications", "1") == "1") ShowDemoToast();
            };
            _demoTimer.Start();

            LayoutHeader();
            LayoutSidebar();
            RefreshSidebar();

            _tabs.Open("schedule", "Расписание");
            _tabs.Open("tasks", "Задачи");
            _tabs.Open("notes", "Заметки и конспекты");
            _tabs.Open("stats", "Статистика");
            ShowScreen("schedule");
        }

        private static Icon CreateAppIcon()
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (GraphicsPath path = Ui.RoundRect(new Rectangle(0, 0, 32, 32), 8))
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 32, 32), Color.FromArgb(99, 146, 255), Ui.Accent, 45f))
                {
                    g.FillPath(brush, path);
                }
                Icons.Draw(g, "cap", new Rectangle(7, 7, 18, 18), Color.White, 2f);
            }
            IntPtr handle = bmp.GetHicon();
            return Icon.FromHandle(handle);
        }

        private FlatButton MakeMenuButton(string text)
        {            FlatButton b = new FlatButton(text, null, ButtonVariant.Ghost, 58, 32);
            b.Font = Ui.Font(9.5f);
            return b;
        }

        private SidebarItem MakeNav(string text, string icon, string key)
        {
            SidebarItem item = new SidebarItem(text, icon);
            item.Click += delegate { Navigate(key); };
            _sidebar.Controls.Add(item);
            return item;
        }

        private void LayoutHeader()
        {
            int w = _header.Width;
            if (w <= 0) return;

            int x = 306;
            FlatButton[] buttons = new FlatButton[] { _menuFile, _menuEdit, _menuView, _menuSettings, _menuHelp };
            int[] widths = new int[] { 58, 66, 50, 86, 70 };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].SetBounds(x, 13, widths[i], 32);
                x += widths[i] + 2;
            }

            int avatarLeft = w - 18 - 34;
            _avatar.SetBounds(avatarLeft, 12, 34, 34);
            _userButton.SetBounds(avatarLeft - 4 - 112, 12, 112, 34);
            _bell.SetBounds(_userButton.Left - 8 - 34, 12, 34, 34);
            _bellDot.Location = new Point(_bell.Right - 10, _bell.Top + 4);
        }

        private void LayoutSidebar()
        {
            int w = _sidebar.Width;
            int h = _sidebar.Height;
            if (w <= 0 || h <= 0) return;

            _studyLabel.SetBounds(20, 12, w - 40, 18);
            int y = 32;
            _navSchedule.SetBounds(12, y, w - 24, 44); y += 48;
            _navTasks.SetBounds(12, y, w - 24, 44); y += 48;
            _navNotes.SetBounds(12, y, w - 24, 44); y += 48;
            _navStats.SetBounds(12, y, w - 24, 44); y += 48;

            _status.SetBounds(12, y + 12, w - 24, 132);

            int settingsY = h - 16 - 44;
            int subjectsY = settingsY - 8 - 44;
            _navSettings.SetBounds(12, settingsY, w - 24, 44);
            _navSubjects.SetBounds(12, subjectsY, w - 24, 44);
            _manageLabel.SetBounds(20, subjectsY - 24, w - 40, 18);
        }

        private ScreenBase GetScreen(string key)
        {
            ScreenBase screen;
            if (_screens.TryGetValue(key, out screen)) return screen;

            switch (key)
            {
                case "schedule": screen = new ScheduleScreen(); break;
                case "day": screen = new DayScreen(); break;
                case "tasks": screen = new TasksScreen(); break;
                case "notes": screen = new NotesScreen(); break;
                case "stats": screen = new StatsScreen(); break;
                case "subjects": screen = new SubjectsScreen(); break;
                default: screen = new SettingsScreen(); break;
            }
            screen.Main = this;
            screen.Visible = false;
            _contentHost.Controls.Add(screen);
            _screens[key] = screen;
            return screen;
        }

        private static string TitleFor(string key)
        {
            switch (key)
            {
                case "schedule": return "Расписание";
                case "day": return "Расписание на день";
                case "tasks": return "Задачи";
                case "notes": return "Заметки и конспекты";
                case "stats": return "Статистика";
                case "subjects": return "Предметы";
                default: return "Настройки";
            }
        }

        public void Navigate(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            ShowScreen(key);
        }

        private void ShowScreen(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                ShowEmpty();
                return;
            }

            ScreenBase target = GetScreen(key);
            foreach (KeyValuePair<string, ScreenBase> pair in _screens)
            {
                pair.Value.Visible = false;
            }
            _emptyPanel.Visible = false;
            target.Visible = true;
            target.BringToFront();
            _tabs.Open(key, TitleFor(key));
            _activeKey = key;
            target.OnActivated();
            UpdateSidebarActive();
        }

        private void ShowEmpty()
        {
            foreach (KeyValuePair<string, ScreenBase> pair in _screens)
            {
                pair.Value.Visible = false;
            }
            _emptyPanel.Visible = true;
            _emptyPanel.BringToFront();
            _activeKey = null;
            UpdateSidebarActive();
        }

        private void OnTabClosed(string key)
        {
            if (_tabs.Count == 0)
            {
                ShowEmpty();
                return;
            }
            string active = _tabs.ActiveKey;
            if (string.IsNullOrEmpty(active)) ShowEmpty();
            else ShowScreen(active);
        }

        private void UpdateSidebarActive()
        {
            _navSchedule.Active = _activeKey == "schedule" || _activeKey == "day";
            _navTasks.Active = _activeKey == "tasks";
            _navNotes.Active = _activeKey == "notes";
            _navStats.Active = _activeKey == "stats";
            _navSubjects.Active = _activeKey == "subjects";
            _navSettings.Active = _activeKey == "settings";
            _navSchedule.Invalidate();
            _navTasks.Invalidate();
            _navNotes.Invalidate();
            _navStats.Invalidate();
            _navSubjects.Invalidate();
            _navSettings.Invalidate();
        }

        public void NavigateDay(DateTime date)
        {
            DayScreen day = (DayScreen)GetScreen("day");
            day.ShowDate(date);
            ShowScreen("day");
        }

        public void OpenSchedule(DateTime date)
        {
            ScheduleScreen schedule = (ScheduleScreen)GetScreen("schedule");
            schedule.ShowWeek(date);
            ShowScreen("schedule");
        }

        public void FilterScheduleBySubject(int? subjectId)
        {
            ScheduleScreen schedule = (ScheduleScreen)GetScreen("schedule");
            schedule.FilterBySubject(subjectId);
        }

        public void NavigateNotes(int? subjectId)
        {
            NotesScreen notes = (NotesScreen)GetScreen("notes");
            notes.FilterBySubject(subjectId);
            ShowScreen("notes");
        }

        public void NavigateTasks(int? taskId)
        {
            TasksScreen tasks = (TasksScreen)GetScreen("tasks");
            if (taskId.HasValue) tasks.SelectTask(taskId.Value);
            ShowScreen("tasks");
        }

        public void DataChanged()
        {
            foreach (KeyValuePair<string, ScreenBase> pair in _screens)
            {
                pair.Value.OnDataChanged();
            }
            RefreshSidebar();
        }

        public void RefreshSidebar()
        {
            int inProgress = AppState.CountTasksInProgress();
            _navTasks.Badge = inProgress > 0 ? inProgress.ToString() : null;
            _navTasks.Invalidate();

            _status.TasksInProgress = inProgress;
            _status.TimerText = AppState.ActiveTaskId.HasValue ? Ui.Timer(AppState.SessionSeconds) : "00:00:00";
            _status.Paused = AppState.IsPaused;
            _status.Invalidate();

            _userButton.Text = AppState.Profile;
            _avatar.Initials = Initials(AppState.UserName);
            _avatar.Invalidate();
            _userButton.Invalidate();
        }

        private static string Initials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "??";
            string[] parts = name.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
            return (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpperInvariant();
        }

        public void RefreshTheme()
        {
            Invalidate(true);
            _header.Invalidate();
            _sidebar.Invalidate();
            _tabs.Invalidate();
            foreach (KeyValuePair<string, ScreenBase> pair in _screens)
            {
                pair.Value.Invalidate(true);
            }
            _emptyPanel.Invalidate(true);
        }

        private void OnClock()
        {
            AppState.DemoClockSeconds++;
            if (AppState.ActiveTaskId.HasValue)
            {
                if (AppState.IsPaused) AppState.PauseSecondsToday++;
                else AppState.SessionSeconds++;
            }
            RefreshSidebar();
            ScreenBase tasks;
            if (_screens.TryGetValue("tasks", out tasks))
            {
                ((TasksScreen)tasks).Tick();
            }
            CheckReminders();
        }

        private void CheckReminders()
        {
            DateTime now = AppState.DemoNow;
            for (int i = 0; i < AppState.Tasks.Count; i++)
            {
                TaskItem t = AppState.Tasks[i];
                if (t.ReminderSent || t.RemindMinutes <= 0) continue;
                if (t.Status == "done" || t.Status == "cancelled") continue;
                double minutes = (t.Deadline - now).TotalMinutes;
                if (minutes > t.RemindMinutes || minutes < -1) continue;
                t.ReminderSent = true;
                int left = Math.Max(0, (int)Math.Round(minutes));
                TaskItem captured = t;
                ShowToast(captured.Title,
                    "Дедлайн через " + left + " минут (" + captured.Deadline.ToString("dd.MM HH:mm", Ui.Ru) + ")",
                    delegate { NavigateTasks(captured.Id); });
            }
        }

        public void ShowDemoToast()
        {
            TaskItem t = AppState.GetTask(1);
            if (t == null)
            {
                ShowToast("Напоминание", "Демонстрационная задача не найдена", null);
                return;
            }
            int left = Math.Max(0, (int)Math.Round((t.Deadline - AppState.DemoNow).TotalMinutes));
            string leftText = left >= 1440
                ? (left / 1440) + " дн. " + (left % 1440 / 60) + " ч"
                : (left >= 60 ? (left / 60) + " ч " + (left % 60) + " мин" : left + " мин");
            ShowToast(t.Title, "Дедлайн " + t.Deadline.ToString("dd.MM HH:mm", Ui.Ru) +
                " · осталось " + leftText, delegate { NavigateTasks(t.Id); });
        }

        public void ShowToast(string headline, string message, Action openAction)
        {
            if (_toast != null)
            {
                try { _toast.CloseToast(); }
                catch { }
                _toast = null;
            }
            ToastForm toast = new ToastForm();
            toast.Headline = headline;
            toast.Message = message;
            toast.OpenAction = openAction;
            toast.FormClosed += delegate { if (_toast == toast) _toast = null; };
            _toast = toast;
            toast.ShowToast();
        }

        private void ShowDbError()
        {
            DialogResult r = DbErrorDialog.Show(this, "Ошибка сохранения",
                "Не удалось сохранить задачу.",
                "Проверьте доступ к файлу БД (файл заблокирован / нет прав).",
                "DB_LOCKED");
            if (r == DialogResult.Retry)
            {
                ShowToast("Повторная попытка", "Файл БД всё ещё заблокирован другим процессом", null);
            }
        }

        private void ShowMenu(Control anchor, ContextMenuStrip menu)
        {
            menu.Show(anchor, new Point(0, anchor.Height + 4));
        }

        private ContextMenuStrip BuildFileMenu()
        {
            ContextMenuStrip m = UiMenu.Create();
            m.Items.Add(UiMenu.Item("Новая задача", "plus", delegate { ((TasksScreen)GetScreen("tasks")).NewTask(); }));
            m.Items.Add(UiMenu.Item("Новая заметка", "notes", delegate
            {
                NotesScreen notes = (NotesScreen)GetScreen("notes");
                ShowScreen("notes");
                notes.NewNote();
            }));
            m.Items.Add(UiMenu.Item("Новая пара", "calendar", delegate
            {
                ScheduleScreen schedule = (ScheduleScreen)GetScreen("schedule");
                ShowScreen("schedule");
                schedule.NewLessonDefault();
            }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(UiMenu.Item("Проверить хранилище", "database", delegate { ShowDbError(); }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(UiMenu.Item("Выход", "logout", delegate { Close(); }));
            return m;
        }

        private ContextMenuStrip BuildEditMenu()
        {
            ContextMenuStrip m = UiMenu.Create();
            m.Items.Add(UiMenu.Item("Сохранить заметку", "save", delegate
            {
                NotesScreen notes = (NotesScreen)GetScreen("notes");
                ShowScreen("notes");
                notes.SaveCurrent(true);
            }));
            m.Items.Add(UiMenu.Item("Обновить данные", "refresh", delegate { DataChanged(); }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(UiMenu.Item("Настройки", "gear", delegate { Navigate("settings"); }));
            return m;
        }

        private ContextMenuStrip BuildViewMenu()
        {
            ContextMenuStrip m = UiMenu.Create();
            m.Items.Add(UiMenu.Item("Расписание", "calendar", delegate { Navigate("schedule"); }));
            m.Items.Add(UiMenu.Item("Расписание на день", "clock", delegate { NavigateDay(AppState.DemoToday); }));
            m.Items.Add(UiMenu.Item("Задачи", "tasks", delegate { Navigate("tasks"); }));
            m.Items.Add(UiMenu.Item("Заметки и конспекты", "notes", delegate { Navigate("notes"); }));
            m.Items.Add(UiMenu.Item("Статистика", "stats", delegate { Navigate("stats"); }));
            m.Items.Add(UiMenu.Item("Предметы", "book", delegate { Navigate("subjects"); }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(UiMenu.Item("Закрыть вкладку", "close", delegate
            {
                if (!string.IsNullOrEmpty(_tabs.ActiveKey)) _tabs.Close(_tabs.ActiveKey);
            }));
            return m;
        }

        private ContextMenuStrip BuildSettingsMenu()
        {
            ContextMenuStrip m = UiMenu.Create();
            string[] titles = new string[] { "Общие", "Напоминания", "Хранение", "Горячие клавиши", "Внешний вид", "Учётная запись", "О программе" };
            for (int i = 0; i < titles.Length; i++)
            {
                int index = i;
                m.Items.Add(UiMenu.Item(titles[i], "gear", delegate
                {
                    SettingsScreen settings = (SettingsScreen)GetScreen("settings");
                    ShowScreen("settings");
                    settings.ShowPage(index);
                }));
            }
            return m;
        }

        private ContextMenuStrip BuildHelpMenu()
        {
            ContextMenuStrip m = UiMenu.Create();
            m.Items.Add(UiMenu.Item("О программе", "info", delegate
            {
                using (AboutDialog d = new AboutDialog())
                {
                    d.ShowDialog(this);
                }
            }));
            m.Items.Add(UiMenu.Item("Горячие клавиши", "keyboard", delegate
            {
                SettingsScreen settings = (SettingsScreen)GetScreen("settings");
                ShowScreen("settings");
                settings.ShowPage(3);
            }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(UiMenu.Item("Показать уведомление", "bell", delegate { ShowDemoToast(); }));
            return m;
        }

        private ContextMenuStrip BuildProfileMenu()
        {
            ContextMenuStrip m = UiMenu.Create();
            m.Items.Add(UiMenu.Item("Профиль и учётная запись", "user", delegate
            {
                SettingsScreen settings = (SettingsScreen)GetScreen("settings");
                ShowScreen("settings");
                settings.ShowPage(5);
            }));
            m.Items.Add(UiMenu.Item("Общие настройки", "gear", delegate { Navigate("settings"); }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(UiMenu.Item("О программе", "info", delegate
            {
                using (AboutDialog d = new AboutDialog())
                {
                    d.ShowDialog(this);
                }
            }));
            m.Items.Add(UiMenu.Item("Выход", "logout", delegate { Close(); }));
            return m;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.D1)) { Navigate("schedule"); return true; }
            if (keyData == (Keys.Control | Keys.D2)) { NavigateDay(AppState.DemoToday); return true; }
            if (keyData == (Keys.Control | Keys.D3)) { Navigate("tasks"); return true; }
            if (keyData == (Keys.Control | Keys.D4)) { Navigate("notes"); return true; }
            if (keyData == (Keys.Control | Keys.D5)) { Navigate("stats"); return true; }
            if (keyData == (Keys.Control | Keys.D6)) { Navigate("subjects"); return true; }
            if (keyData == (Keys.Control | Keys.D7)) { Navigate("settings"); return true; }
            if (keyData == (Keys.Control | Keys.N))
            {
                TasksScreen tasks = (TasksScreen)GetScreen("tasks");
                ShowScreen("tasks");
                tasks.NewTask();
                return true;
            }
            if (keyData == (Keys.Control | Keys.S))
            {
                if (_activeKey == "notes") ((NotesScreen)GetScreen("notes")).SaveCurrent(true);
                return true;
            }
            if (keyData == (Keys.Control | Keys.W))
            {
                if (!string.IsNullOrEmpty(_tabs.ActiveKey)) _tabs.Close(_tabs.ActiveKey);
                return true;
            }
            if (keyData == Keys.F5)
            {
                DataChanged();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _clock.Stop();
            _demoTimer.Stop();
            if (_toast != null)
            {
                try { _toast.CloseToast(); }
                catch { }
            }
            base.OnFormClosing(e);
        }
    }
}
