using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class SettingsScreen : ScreenBase
    {
        private readonly Card _tabsCard;
        private readonly Card _contentCard;
        private readonly Card _footer;
        private readonly SegmentedControl _tabs;
        private readonly Panel _pageHost;
        private readonly Panel[] _pages = new Panel[7];
        private readonly FlatButton _apply;
        private readonly FlatButton _cancel;
        private readonly FlatButton _reset;
        private readonly Label _status;

        private int _pageIndex;

        private SelectBox _language;
        private SelectBox _profile;
        private SelectBox _lead;
        private CheckRow _notifications;
        private CheckRow _autostart;

        private CheckRow _remindEnabled;
        private CheckRow _sound;
        private CheckRow _repeat;
        private SelectBox _remindLead;

        private FieldBox _dbPath;

        private ColorSwatch[] _swatches;
        private Color[] _swatchColors;
        private SelectBox _theme;
        private SegmentedControl _scale;
        private CheckRow _showPast;
        private CheckRow _compact;

        private FieldBox _name;
        private FieldBox _email;
        private SelectBox _accountProfile;

        private static readonly string[] TabTitles = new string[]
        {
            "Общие", "Напоминания", "Хранение", "Горячие клавиши",
            "Внешний вид", "Учётная запись", "О программе"
        };

        public SettingsScreen()
        {
            ScreenKey = "settings";
            ScreenTitle = "Настройки";
            Padding = new Padding(22, 18, 22, 18);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Color.Transparent;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            Controls.Add(root);

            _tabsCard = new Card();
            _tabsCard.ShowTitle = false;
            _tabsCard.Dock = DockStyle.Fill;
            _tabsCard.Margin = new Padding(0, 0, 0, 10);
            root.Controls.Add(_tabsCard, 0, 0);

            _tabs = new SegmentedControl();
            _tabs.Options.AddRange(TabTitles);
            _tabs.Strong = true;
            _tabs.SetSelectedSilent(0);
            _tabs.SelectedIndexChanged += delegate { ShowPage(_tabs.SelectedIndex); };
            _tabs.SetBounds(16, 13, 640, 36);
            _tabsCard.Controls.Add(_tabs);
            _tabsCard.Resize += delegate
            {
                _tabs.SetBounds(16, 13, Math.Max(200, _tabsCard.Width - 32), 36);
            };

            _contentCard = new Card();
            _contentCard.ShowTitle = false;
            _contentCard.Dock = DockStyle.Fill;
            _contentCard.Margin = new Padding(0, 0, 0, 10);
            _contentCard.Padding = new Padding(1);
            root.Controls.Add(_contentCard, 0, 1);

            _pageHost = new Panel();
            _pageHost.Dock = DockStyle.Fill;
            _pageHost.BackColor = Color.Transparent;
            _contentCard.Controls.Add(_pageHost);

            for (int i = 0; i < _pages.Length; i++)
            {
                Panel p = new Panel();
                p.Dock = DockStyle.Fill;
                p.BackColor = Color.Transparent;
                p.AutoScroll = true;
                p.Visible = false;
                _pageHost.Controls.Add(p);
                _pages[i] = p;
            }

            BuildGeneral(_pages[0]);
            BuildReminders(_pages[1]);
            BuildStorage(_pages[2]);
            BuildHotkeys(_pages[3]);
            BuildAppearance(_pages[4]);
            BuildAccount(_pages[5]);
            BuildAbout(_pages[6]);

            _footer = new Card();
            _footer.ShowTitle = false;
            _footer.Dock = DockStyle.Fill;
            _footer.Margin = new Padding(0);
            root.Controls.Add(_footer, 0, 2);

            _reset = new FlatButton("Сбросить", "refresh", ButtonVariant.Danger, 118, 32);
            _reset.Location = new Point(10, 8);
            _reset.Click += delegate { ResetSettings(); };
            _footer.Controls.Add(_reset);

            _status = new Label();
            _status.Font = Ui.Font(8.5f);
            _status.ForeColor = Ui.Muted;
            _status.BackColor = Color.Transparent;
            _status.TextAlign = ContentAlignment.MiddleLeft;
            _status.SetBounds(140, 0, 420, 48);
            _footer.Controls.Add(_status);

            _apply = new FlatButton("Применить", "check", ButtonVariant.Primary, 132, 32);
            _apply.Location = new Point(700, 8);
            _apply.Click += delegate { ApplySettings(); };
            _footer.Controls.Add(_apply);

            _cancel = new FlatButton("Отмена", null, ButtonVariant.Ghost, 106, 32);
            _cancel.Location = new Point(560, 8);
            _cancel.Click += delegate { LoadSettings(); _status.Text = "Изменения отменены"; };
            _footer.Controls.Add(_cancel);

            _footer.Resize += delegate
            {
                _apply.Location = new Point(Math.Max(0, _footer.Width - 18 - 132), 8);
                _cancel.Location = new Point(Math.Max(0, _apply.Left - 10 - 106), 8);
                _status.Width = Math.Max(120, _cancel.Left - 150);
            };

            ShowPage(0);
            LoadSettings();
        }

        private Label AddText(Panel page, string text, int x, int y, int w, int h,
            float size, FontStyle style, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = Ui.Font(size, style);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.SetBounds(x, y, w, h);
            page.Controls.Add(l);
            return l;
        }

        private Label AddFieldLabel(Panel page, string text, int y)
        {
            return AddText(page, text, 24, y + 8, 200, 20, 9f, FontStyle.Bold, Ui.TextSoft);
        }

        private void AddDivider(Panel page, int y)
        {
            Divider d = new Divider();
            d.SetBounds(24, y, 640, 1);
            page.Controls.Add(d);
            page.Resize += delegate
            {
                d.Width = Math.Max(200, page.ClientSize.Width - 48);
            };
        }

        private void AddPageTitle(Panel page, string title, string subtitle)
        {
            AddText(page, title, 24, 14, 400, 26, 13f, FontStyle.Bold, Ui.Text);
            AddText(page, subtitle, 24, 40, 520, 20, 8.5f, FontStyle.Regular, Ui.Muted);
            AddDivider(page, 70);
        }

        private void BuildGeneral(Panel page)
        {
            AddPageTitle(page, "Общие", "Основные параметры работы органайзера");

            AddFieldLabel(page, "Язык", 92);
            _language = new SelectBox();
            _language.Items.AddRange(new string[] { "Русский", "English" });
            _language.SetBounds(240, 90, 240, 36);
            page.Controls.Add(_language);

            AddFieldLabel(page, "Профиль", 142);
            _profile = new SelectBox();
            _profile.Items.AddRange(new string[] { "Студент", "Школьник", "Преподаватель" });
            _profile.SetBounds(240, 140, 240, 36);
            page.Controls.Add(_profile);
            AddText(page, "Студент / Школьник / Преподаватель", 494, 148, 300, 20, 8.5f,
                FontStyle.Regular, Ui.Muted);

            AddFieldLabel(page, "Напомнить за", 192);
            _lead = new SelectBox();
            _lead.Items.AddRange(new string[] { "5 мин", "10 мин", "15 мин", "30 мин", "1 час", "2 часа", "1 день" });
            _lead.SetBounds(240, 190, 120, 36);
            page.Controls.Add(_lead);
            AddText(page, "мин по умолчанию", 372, 198, 200, 20, 9f, FontStyle.Regular, Ui.Muted);

            _notifications = new CheckRow();
            _notifications.Text = "Уведомления в трее";
            _notifications.SetBounds(24, 246, 360, 24);
            page.Controls.Add(_notifications);

            _autostart = new CheckRow();
            _autostart.Text = "Автозапуск с Windows";
            _autostart.SetBounds(24, 282, 360, 24);
            page.Controls.Add(_autostart);

            AddText(page,
                "Прототип работает с демонстрационными данными в памяти. Настройки применяются сразу и действуют до закрытия приложения.",
                24, 330, 660, 44, 8.5f, FontStyle.Regular, Ui.Muted);
        }

        private void BuildReminders(Panel page)
        {
            AddPageTitle(page, "Напоминания", "Когда и как напоминать о дедлайнах");

            _remindEnabled = new CheckRow();
            _remindEnabled.Text = "Уведомления в трее";
            _remindEnabled.SetBounds(24, 94, 400, 24);
            page.Controls.Add(_remindEnabled);

            _sound = new CheckRow();
            _sound.Text = "Звук уведомления";
            _sound.SetBounds(24, 130, 400, 24);
            page.Controls.Add(_sound);

            _repeat = new CheckRow();
            _repeat.Text = "Повторять напоминание каждые 5 минут";
            _repeat.SetBounds(24, 166, 420, 24);
            page.Controls.Add(_repeat);

            AddFieldLabel(page, "Напоминать за", 206);
            _remindLead = new SelectBox();
            _remindLead.Items.AddRange(new string[] { "5 мин", "10 мин", "15 мин", "30 мин", "1 час", "2 часа", "1 день" });
            _remindLead.SetBounds(240, 204, 120, 36);
            page.Controls.Add(_remindLead);
            AddText(page, "мин до дедлайна", 372, 212, 200, 20, 9f, FontStyle.Regular, Ui.Muted);

            FlatButton test = new FlatButton("Показать тестовое уведомление", "bell", ButtonVariant.Soft, 254, 36);
            test.Location = new Point(240, 270);
            test.Click += delegate { Main.ShowDemoToast(); };
            page.Controls.Add(test);

            AddText(page,
                "Уведомление появляется в правом нижнем углу экрана и содержит кнопку быстрого перехода к задаче.",
                24, 330, 660, 44, 8.5f, FontStyle.Regular, Ui.Muted);
        }

        private void BuildStorage(Panel page)
        {
            AddPageTitle(page, "Хранение", "Расположение базы данных и резервные копии");

            AddFieldLabel(page, "Путь к файлу БД", 92);
            _dbPath = new FieldBox(false);
            _dbPath.SetBounds(240, 90, 420, 36);
            page.Controls.Add(_dbPath);

            FlatButton check = new FlatButton("Проверить подключение", "database", ButtonVariant.Soft, 214, 36);
            check.Location = new Point(240, 142);
            check.Click += delegate { CheckDatabase(); };
            page.Controls.Add(check);

            FlatButton error = new FlatButton("Показать ошибку БД", "warning", ButtonVariant.Danger, 200, 36);
            error.Location = new Point(466, 142);
            error.Click += delegate { ShowDbError(); };
            page.Controls.Add(error);

            AddText(page,
                "В прототипе используется демонстрационное хранилище в памяти. В финальной версии — SQLite с проверкой прав и блокировок.",
                24, 198, 660, 44, 8.5f, FontStyle.Regular, Ui.Muted);

            FlatButton backup = new FlatButton("Создать резервную копию", "save", ButtonVariant.Secondary, 236, 36);
            backup.Location = new Point(240, 258);
            backup.Click += delegate
            {
                Main.ShowToast("Резервная копия создана", "data/backup_" +
                    AppState.DemoToday.ToString("yyyyMMdd_HHmm", Ui.Ru) + ".db", null);
            };
            page.Controls.Add(backup);

            FlatButton restore = new FlatButton("Восстановить демо-данные", "refresh", ButtonVariant.Secondary, 250, 36);
            restore.Location = new Point(488, 258);
            restore.Click += delegate { RestoreDemo(); };
            page.Controls.Add(restore);

            FlatButton folder = new FlatButton("Открыть папку проекта", "open", ButtonVariant.Ghost, 214, 36);
            folder.Location = new Point(240, 306);
            folder.Click += delegate
            {
                try { System.Diagnostics.Process.Start(AppState.ProjectDirectory); }
                catch { }
            };
            page.Controls.Add(folder);
        }

        private void BuildHotkeys(Panel page)
        {
            AddPageTitle(page, "Горячие клавиши", "Быстрые команды для работы без мыши");

            string[,] rows = new string[,]
            {
                { "Ctrl + 1", "Открыть расписание" },
                { "Ctrl + 2", "Открыть расписание на день" },
                { "Ctrl + 3", "Открыть задачи" },
                { "Ctrl + 4", "Открыть заметки" },
                { "Ctrl + 5", "Открыть статистику" },
                { "Ctrl + 6", "Открыть предметы" },
                { "Ctrl + 7", "Открыть настройки" },
                { "Ctrl + N", "Создать новую задачу" },
                { "Ctrl + S", "Сохранить заметку" },
                { "Ctrl + W", "Закрыть активную вкладку" },
                { "F5", "Обновить данные" }
            };

            for (int i = 0; i < rows.GetLength(0); i++)
            {
                int y = 88 + i * 34;
                PillLabel pill = new PillLabel();
                pill.Text = rows[i, 0];
                pill.PillColor = Ui.Accent;
                pill.PillBack = Ui.AccentSoft;
                pill.SetBounds(24, y, 104, 24);
                page.Controls.Add(pill);
                AddText(page, rows[i, 1], 144, y, 480, 24, 9.5f, FontStyle.Regular, Ui.TextSoft);
            }

            FlatButton reset = new FlatButton("Сбросить горячие клавиши", "refresh", ButtonVariant.Ghost, 220, 34);
            reset.Location = new Point(24, 88 + rows.GetLength(0) * 34 + 8);
            reset.Click += delegate { Main.ShowToast("Горячие клавиши сброшены", "Используются стандартные сочетания", null); };
            page.Controls.Add(reset);
        }

        private void BuildAppearance(Panel page)
        {
            AddPageTitle(page, "Внешний вид", "Цветовая схема и отображение списков");

            AddFieldLabel(page, "Акцентный цвет", 92);
            _swatchColors = new Color[]
            {
                Color.FromArgb(61, 111, 229),
                Color.FromArgb(31, 169, 113),
                Color.FromArgb(227, 148, 52),
                Color.FromArgb(122, 90, 248),
                Color.FromArgb(217, 83, 79),
                Color.FromArgb(23, 162, 184)
            };
            _swatches = new ColorSwatch[_swatchColors.Length];
            for (int i = 0; i < _swatchColors.Length; i++)
            {
                ColorSwatch sw = new ColorSwatch(_swatchColors[i]);
                sw.SetBounds(240 + i * 40, 86, 32, 32);
                Color c = _swatchColors[i];
                sw.SelectedChanged += delegate
                {
                    SetAccent(c);
                    for (int j = 0; j < _swatches.Length; j++)
                        _swatches[j].Selected = _swatches[j] == sw;
                };
                _swatches[i] = sw;
                page.Controls.Add(sw);
            }

            AddFieldLabel(page, "Тема", 142);
            _theme = new SelectBox();
            _theme.Items.AddRange(new string[] { "Светлая", "Системная" });
            _theme.SetBounds(240, 140, 220, 36);
            page.Controls.Add(_theme);

            AddFieldLabel(page, "Масштаб интерфейса", 192);
            _scale = new SegmentedControl();
            _scale.Options.AddRange(new string[] { "90%", "100%", "110%" });
            _scale.Strong = true;
            _scale.SetSelectedSilent(1);
            _scale.SetBounds(240, 192, 246, 34);
            page.Controls.Add(_scale);

            _showPast = new CheckRow();
            _showPast.Text = "Показывать прошедшие пары в расписании";
            _showPast.SetBounds(24, 250, 440, 24);
            page.Controls.Add(_showPast);

            _compact = new CheckRow();
            _compact.Text = "Компактный список задач";
            _compact.SetBounds(24, 286, 440, 24);
            page.Controls.Add(_compact);

            AddText(page,
                "Цветовой акцент применяется ко всем экранам и модальным окнам сразу после выбора.",
                24, 334, 660, 40, 8.5f, FontStyle.Regular, Ui.Muted);
        }

        private void BuildAccount(Panel page)
        {
            AddPageTitle(page, "Учётная запись", "Профиль пользователя и данные для синхронизации");

            Avatar avatar = new Avatar();
            avatar.Size = new Size(54, 54);
            avatar.SetBounds(24, 90, 54, 54);
            page.Controls.Add(avatar);
            AddText(page, AppState.UserName, 94, 90, 360, 26, 12f, FontStyle.Bold, Ui.Text);
            AddText(page, AppState.UserEmail, 94, 116, 360, 20, 9f, FontStyle.Regular, Ui.Muted);

            AddFieldLabel(page, "Имя", 172);
            _name = new FieldBox(false);
            _name.SetBounds(240, 170, 340, 36);
            page.Controls.Add(_name);

            AddFieldLabel(page, "Email", 222);
            _email = new FieldBox(false);
            _email.SetBounds(240, 220, 340, 36);
            page.Controls.Add(_email);

            AddFieldLabel(page, "Профиль", 272);
            _accountProfile = new SelectBox();
            _accountProfile.Items.AddRange(new string[] { "Студент", "Школьник", "Преподаватель" });
            _accountProfile.SetBounds(240, 270, 240, 36);
            page.Controls.Add(_accountProfile);

            FlatButton save = new FlatButton("Сохранить профиль", "check", ButtonVariant.Primary, 196, 36);
            save.Location = new Point(240, 326);
            save.Click += delegate { SaveAccount(); };
            page.Controls.Add(save);

            FlatButton logout = new FlatButton("Выйти", "logout", ButtonVariant.Ghost, 110, 36);
            logout.Location = new Point(448, 326);
            logout.Click += delegate
            {
                ConfirmDialog.Show(FindForm(), "Выйти из учётной записи?",
                    "В прототипе выход из локальной учётной записи недоступен. Данные останутся на этом компьютере.",
                    "Понятно", "Отмена", false, null);
            };
            page.Controls.Add(logout);
        }

        private void BuildAbout(Panel page)
        {
            AddPageTitle(page, "О программе", "Версия, стек технологий и сведения о прототипе");

            AddText(page, "Организатор учёбы", 24, 92, 420, 30, 16f, FontStyle.Bold, Ui.Text);
            AddText(page, "Десктопный органайзер для учебы · прототип 1.0", 24, 124, 500, 20,
                9f, FontStyle.Regular, Ui.Muted);

            string[] lines = new string[]
            {
                "Платформа: C# / WinForms, .NET 8 (совместимо с .NET Framework 4.8)",
                "Графика: GDI+, собственные векторные иконки",
                "Данные прототипа: демонстрационные, хранятся в памяти",
                "Дата демонстрации: вторник, 04.11.2025",
                "Лабораторная работа №2 · Еланцев"
            };
            for (int i = 0; i < lines.Length; i++)
            {
                IconView icon = new IconView();
                icon.IconName = "check";
                icon.IconColor = Ui.Green;
                icon.Weight = 2.2f;
                icon.SetBounds(24, 166 + i * 28, 12, 12);
                page.Controls.Add(icon);
                AddText(page, lines[i], 44, 160 + i * 28, 620, 22, 9f, FontStyle.Regular, Ui.TextSoft);
            }

            FlatButton about = new FlatButton("О программе", "info", ButtonVariant.Soft, 168, 36);
            about.Location = new Point(24, 330);
            about.Click += delegate
            {
                using (AboutDialog d = new AboutDialog())
                {
                    d.ShowDialog(FindForm());
                }
            };
            page.Controls.Add(about);

            FlatButton folder = new FlatButton("Папка проекта", "open", ButtonVariant.Ghost, 168, 36);
            folder.Location = new Point(204, 330);
            folder.Click += delegate
            {
                try { System.Diagnostics.Process.Start(AppState.ProjectDirectory); }
                catch { }
            };
            page.Controls.Add(folder);

            FlatButton update = new FlatButton("Проверить обновления", "refresh", ButtonVariant.Ghost, 200, 36);
            update.Location = new Point(384, 330);
            update.Click += delegate { Main.ShowToast("Обновления", "Установлена последняя версия прототипа", null); };
            page.Controls.Add(update);
        }

        private void SetAccent(Color c)
        {
            Ui.Accent = c;
            Ui.AccentSoft = Ui.Soft(c);
            Main.RefreshTheme();
        }

        private void CheckDatabase()
        {
            string path = _dbPath.Value.Trim();
            if (path.Length == 0 || path.IndexOf("locked", StringComparison.OrdinalIgnoreCase) >= 0 ||
                !path.EndsWith(".db", StringComparison.OrdinalIgnoreCase))
            {
                ShowDbError();
                return;
            }
            Main.ShowToast("Подключение к БД установлено", path, null);
        }

        private void ShowDbError()
        {
            DialogResult r = DbErrorDialog.Show(FindForm(), "Ошибка сохранения",
                "Не удалось сохранить задачу.",
                "Проверьте доступ к файлу БД (файл заблокирован / нет прав).",
                "DB_LOCKED");
            if (r == DialogResult.Retry)
            {
                Main.ShowToast("Повторная попытка", "Файл БД всё ещё заблокирован другим процессом", null);
            }
        }

        private void RestoreDemo()
        {
            DialogResult r = ConfirmDialog.Show(FindForm(), "Восстановить демо-данные?",
                "Все изменения, сделанные в прототипе, будут потеряны. Расписание, задачи и заметки вернутся к исходному состоянию.",
                "Восстановить", "Отмена", true, null);
            if (r != DialogResult.Yes) return;
            AppState.Seed();
            LoadSettings();
            Main.DataChanged();
            Main.RefreshSidebar();
            Main.ShowToast("Демо-данные восстановлены", "Расписание, задачи и заметки сброшены", null);
        }

        private void SaveAccount()
        {
            string name = _name.Value.Trim();
            if (name.Length == 0)
            {
                _name.SetError(true);
                Main.ShowToast("Не удалось сохранить профиль", "Введите имя", null);
                return;
            }
            _name.SetError(false);
            AppState.UserName = name;
            AppState.UserEmail = _email.Value.Trim();
            AppState.Profile = _accountProfile.SelectedItem;
            AppState.SetSetting("userName", AppState.UserName);
            AppState.SetSetting("email", AppState.UserEmail);
            AppState.SetSetting("profile", AppState.Profile);
            Main.RefreshSidebar();
            Main.ShowToast("Профиль сохранён", AppState.UserName + " · " + AppState.Profile, null);
        }

        private void ResetSettings()
        {
            DialogResult r = ConfirmDialog.Show(FindForm(), "Сбросить настройки?",
                "Все параметры будут возвращены к значениям по умолчанию.",
                "Сбросить", "Отмена", true, null);
            if (r != DialogResult.Yes) return;
            AppState.SetSetting("language", "Русский");
            AppState.SetSetting("profile", "Студент");
            AppState.SetSetting("lead", "30");
            AppState.SetSetting("notifications", "1");
            AppState.SetSetting("autostart", "0");
            AppState.SetSetting("sound", "1");
            AppState.SetSetting("repeat", "1");
            AppState.SetSetting("dbPath", "data/organizer.db");
            AppState.SetSetting("theme", "Светлая");
            AppState.SetSetting("scale", "100");
            AppState.SetSetting("showPast", "1");
            AppState.SetSetting("compact", "0");
            AppState.Profile = "Студент";
            LoadSettings();
            Main.RefreshSidebar();
            _status.Text = "Настройки сброшены";
            Main.ShowToast("Настройки сброшены", "Значения по умолчанию применены", null);
        }

        private int LeadIndex(string value)
        {
            switch (value)
            {
                case "5": return 0;
                case "10": return 1;
                case "15": return 2;
                case "60": return 4;
                case "120": return 5;
                case "1440": return 6;
                default: return 3;
            }
        }

        private int LeadValue(int index)
        {
            int[] values = new int[] { 5, 10, 15, 30, 60, 120, 1440 };
            if (index < 0 || index >= values.Length) return 30;
            return values[index];
        }

        private void LoadSettings()
        {
            string language = AppState.GetSetting("language", "Русский");
            _language.SelectedItem = language == "English" ? "English" : "Русский";

            string profile = AppState.GetSetting("profile", "Студент");
            _profile.SelectedItem = profile;
            if (_profile.SelectedIndex < 0) _profile.SelectedIndex = 0;
            _accountProfile.SelectedItem = profile;
            if (_accountProfile.SelectedIndex < 0) _accountProfile.SelectedIndex = 0;

            _lead.SelectedIndex = LeadIndex(AppState.GetSetting("lead", "30"));
            _remindLead.SelectedIndex = _lead.SelectedIndex;

            _notifications.SetCheckedSilent(AppState.GetSetting("notifications", "1") == "1");
            _autostart.SetCheckedSilent(AppState.GetSetting("autostart", "0") == "1");
            _remindEnabled.SetCheckedSilent(_notifications.Checked);
            _sound.SetCheckedSilent(AppState.GetSetting("sound", "1") == "1");
            _repeat.SetCheckedSilent(AppState.GetSetting("repeat", "1") == "1");

            _dbPath.Value = AppState.GetSetting("dbPath", "data/organizer.db");
            _dbPath.SetError(false);

            _name.Value = AppState.UserName;
            _email.Value = AppState.UserEmail;

            string theme = AppState.GetSetting("theme", "Светлая");
            _theme.SelectedItem = theme;
            if (_theme.SelectedIndex < 0) _theme.SelectedIndex = 0;

            string scale = AppState.GetSetting("scale", "100");
            _scale.SetSelectedSilent(scale == "90" ? 0 : (scale == "110" ? 2 : 1));

            _showPast.SetCheckedSilent(AppState.GetSetting("showPast", "1") == "1");
            _compact.SetCheckedSilent(AppState.GetSetting("compact", "0") == "1");

            for (int i = 0; i < _swatches.Length; i++)
            {
                _swatches[i].Selected = _swatchColors[i].ToArgb() == Ui.Accent.ToArgb();
            }
        }

        private void ApplySettings()
        {
            AppState.SetSetting("language", _language.SelectedItem);
            AppState.Profile = _profile.SelectedItem;
            AppState.SetSetting("profile", AppState.Profile);
            AppState.SetSetting("lead", LeadValue(_lead.SelectedIndex).ToString());
            AppState.SetSetting("notifications", _notifications.Checked ? "1" : "0");
            AppState.SetSetting("autostart", _autostart.Checked ? "1" : "0");
            AppState.SetSetting("sound", _sound.Checked ? "1" : "0");
            AppState.SetSetting("repeat", _repeat.Checked ? "1" : "0");
            AppState.SetSetting("dbPath", _dbPath.Value.Trim());
            AppState.SetSetting("theme", _theme.SelectedItem);
            AppState.SetSetting("scale", _scale.SelectedIndex == 0 ? "90" : (_scale.SelectedIndex == 2 ? "110" : "100"));
            AppState.SetSetting("showPast", _showPast.Checked ? "1" : "0");
            AppState.SetSetting("compact", _compact.Checked ? "1" : "0");
            AppState.UserName = _name.Value.Trim();
            AppState.UserEmail = _email.Value.Trim();
            AppState.SetSetting("userName", AppState.UserName);
            AppState.SetSetting("email", AppState.UserEmail);

            Main.RefreshSidebar();
            Main.DataChanged();
            _status.Text = "Настройки сохранены · " + AppState.DemoNow.ToString("HH:mm", Ui.Ru);
            Main.ShowToast("Настройки сохранены", "Параметры применены", null);
        }

        public void ShowPage(int index)
        {
            if (index < 0 || index >= _pages.Length) index = 0;
            _pageIndex = index;
            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i].Visible = i == index;
            }
            _tabs.SetSelectedSilent(index);
            if (_status != null)
            {
                _status.Text = "Раздел: " + TabTitles[index];
            }
        }

        public override void OnActivated()
        {
            LoadSettings();
        }

        public override void OnDataChanged()
        {
            LoadSettings();
        }
    }
}
