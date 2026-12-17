using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public class NotesScreen : ScreenBase
    {
        private readonly Card _toolbar;
        private readonly Card _listCard;
        private readonly Card _editorCard;
        private readonly Card _footer;
        private readonly NotesList _list;
        private readonly FlatButton _newButton;
        private readonly FlatButton _attachButton;
        private readonly FlatButton _saveButton;
        private readonly FlatButton _deleteButton;
        private readonly FlatButton _openButton;
        private readonly FlatButton _checkButton;
        private readonly SearchBox _search;
        private readonly SelectBox _subjectFilter;
        private readonly SelectBox _lessonFilter;
        private readonly Label _titleLabel;
        private readonly Label _subtitleLabel;
        private readonly Label _editorCaption;
        private readonly Label _dirtyLabel;
        private readonly FieldBox _title;
        private readonly FieldBox _topic;
        private readonly SelectBox _subject;
        private readonly SelectBox _lesson;
        private readonly SelectBox _student;
        private readonly FieldBox _content;
        private readonly Label _fileLabel;
        private readonly Label _fileStatus;
        private readonly Label _hint;

        private readonly List<int?> _editorSubjectIds = new List<int?>();
        private readonly List<int?> _editorLessonIds = new List<int?>();
        private readonly List<int?> _editorStudentIds = new List<int?>();

        private List<NoteItem> _filtered = new List<NoteItem>();
        private NoteItem _current;
        private bool _loading;
        private bool _dirty;

        public NotesScreen()
        {
            ScreenKey = "notes";
            ScreenTitle = "Заметки и конспекты";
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

            _listCard = new Card();
            _listCard.ShowTitle = false;
            _listCard.Dock = DockStyle.Fill;
            _listCard.Margin = new Padding(0, 0, 10, 10);
            _listCard.Padding = new Padding(1);
            root.Controls.Add(_listCard, 0, 1);

            TableLayoutPanel split = new TableLayoutPanel();
            split.Dock = DockStyle.Fill;
            split.ColumnCount = 2;
            split.RowCount = 1;
            split.BackColor = Color.Transparent;
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(split, 0, 1);
            split.Controls.Add(_listCard, 0, 0);

            _editorCard = new Card();
            _editorCard.ShowTitle = false;
            _editorCard.Dock = DockStyle.Fill;
            _editorCard.Margin = new Padding(0, 0, 0, 10);
            split.Controls.Add(_editorCard, 1, 0);

            _footer = new Card();
            _footer.ShowTitle = false;
            _footer.Dock = DockStyle.Fill;
            _footer.Margin = new Padding(0);
            root.Controls.Add(_footer, 0, 2);

            _titleLabel = MakeLabel("Заметки и конспекты", 14f, FontStyle.Bold, Ui.Text);
            _titleLabel.SetBounds(18, 8, 360, 26);
            _toolbar.Controls.Add(_titleLabel);

            _subtitleLabel = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _subtitleLabel.SetBounds(18, 34, 420, 18);
            _toolbar.Controls.Add(_subtitleLabel);

            _newButton = new FlatButton("Новая", "plus", ButtonVariant.Primary, 112, 34);
            _newButton.Click += delegate { NewNote(); };
            _toolbar.Controls.Add(_newButton);

            _attachButton = new FlatButton("Прикрепить .docx", "attach", ButtonVariant.Secondary, 176, 34);
            _attachButton.Click += delegate { AttachFile(); };
            _toolbar.Controls.Add(_attachButton);

            _search = new SearchBox();
            _search.Placeholder = "Поиск по названию, теме, тексту…";
            _search.SetBounds(18, 50, 260, 34);
            _search.ValueChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_search);

            Label subjectLabel = MakeLabel("Предмет", 8.5f, FontStyle.Bold, Ui.TextSoft);
            subjectLabel.SetBounds(292, 58, 56, 18);
            _toolbar.Controls.Add(subjectLabel);

            _subjectFilter = new SelectBox();
            _subjectFilter.SetBounds(350, 50, 150, 34);
            _subjectFilter.Items.Add("Все предметы");
            _subjectFilter.SelectedIndex = 0;
            _subjectFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_subjectFilter);

            Label lessonLabel = MakeLabel("Пара", 8.5f, FontStyle.Bold, Ui.TextSoft);
            lessonLabel.SetBounds(514, 58, 36, 18);
            _toolbar.Controls.Add(lessonLabel);

            _lessonFilter = new SelectBox();
            _lessonFilter.SetBounds(552, 50, 200, 34);
            _lessonFilter.Items.Add("Все пары");
            _lessonFilter.SelectedIndex = 0;
            _lessonFilter.SelectedIndexChanged += delegate { RefreshList(); };
            _toolbar.Controls.Add(_lessonFilter);

            _list = new NotesList();
            _list.Dock = DockStyle.Fill;
            _list.SelectionChanged += delegate { OnNoteSelected(); };
            _list.NoteDoubleClick += delegate(NoteItem n) { LoadNote(n); };
            _listCard.Controls.Add(_list);

            _editorCaption = MakeLabel("ПРЕДПРОСМОТР / РЕДАКТОР", 8f, FontStyle.Bold, Ui.Muted);
            _editorCaption.SetBounds(20, 14, 260, 18);
            _editorCard.Controls.Add(_editorCaption);

            _dirtyLabel = MakeLabel("● не сохранено", 8.5f, FontStyle.Regular, Ui.Accent);
            _dirtyLabel.TextAlign = ContentAlignment.MiddleRight;
            _dirtyLabel.Visible = false;
            _editorCard.Controls.Add(_dirtyLabel);

            AddLabel("Название", 42, 20);
            _title = new FieldBox(false);
            _title.Placeholder = "Например: Конспект: пределы функций";
            _title.SetBounds(20, 62, 500, 36);
            _title.ValueChanged += delegate { MarkDirty(); };
            _editorCard.Controls.Add(_title);

            AddLabel("Тема", 110, 20);
            _topic = new FieldBox(false);
            _topic.Placeholder = "Например: Матан · тема 3";
            _topic.SetBounds(20, 130, 500, 36);
            _topic.ValueChanged += delegate { MarkDirty(); };
            _editorCard.Controls.Add(_topic);

            AddLabel("Предмет", 178, 20);
            _subject = new SelectBox();
            _subject.SetBounds(20, 198, 200, 34);
            _editorSubjectIds.Add(null);
            _subject.Items.Add("Без предмета");
            for (int i = 0; i < AppState.Subjects.Count; i++)
            {
                _editorSubjectIds.Add(AppState.Subjects[i].Id);
                _subject.Items.Add(AppState.Subjects[i].Name);
            }
            _subject.SelectedIndex = 0;
            _subject.SelectedIndexChanged += delegate
            {
                RebuildEditorLessons();
                MarkDirty();
            };
            _editorCard.Controls.Add(_subject);

            AddLabel("Пара", 178, 240);
            _lesson = new SelectBox();
            _lesson.SetBounds(240, 198, 220, 34);
            _editorLessonIds.Add(null);
            _lesson.Items.Add("— не привязана —");
            _lesson.SelectedIndex = 0;
            _lesson.SelectedIndexChanged += delegate { MarkDirty(); };
            _editorCard.Controls.Add(_lesson);

            AddLabel("Ученик", 178, 480);
            _student = new SelectBox();
            _student.SetBounds(480, 198, 200, 34);
            _editorStudentIds.Add(null);
            _student.Items.Add("— не выбран —");
            for (int i = 0; i < AppState.Students.Count; i++)
            {
                _editorStudentIds.Add(AppState.Students[i].Id);
                _student.Items.Add(AppState.Students[i].Name);
            }
            _student.SelectedIndex = 0;
            _student.SelectedIndexChanged += delegate { MarkDirty(); };
            _editorCard.Controls.Add(_student);

            AddLabel("Текст заметки", 246, 20);
            _content = new FieldBox(true);
            _content.Placeholder = "Текст заметки, конспект, ссылки…";
            _content.SetBounds(20, 266, 600, 220);
            _content.ValueChanged += delegate { MarkDirty(); };
            _editorCard.Controls.Add(_content);

            _fileLabel = MakeLabel("Файл не прикреплён", 9f, FontStyle.Regular, Ui.TextSoft);
            _fileLabel.SetBounds(20, 0, 320, 24);
            _editorCard.Controls.Add(_fileLabel);

            _fileStatus = MakeLabel("", 8.5f, FontStyle.Regular, Ui.Muted);
            _fileStatus.SetBounds(344, 0, 200, 24);
            _editorCard.Controls.Add(_fileStatus);

            _openButton = new FlatButton("Открыть", "open", ButtonVariant.Ghost, 100, 32);
            _openButton.Click += delegate { OpenFile(); };
            _editorCard.Controls.Add(_openButton);

            _checkButton = new FlatButton("Проверить", "check", ButtonVariant.Ghost, 112, 32);
            _checkButton.Click += delegate { CheckFile(); };
            _editorCard.Controls.Add(_checkButton);

            _saveButton = new FlatButton("Сохранить", "save", ButtonVariant.Soft, 126, 32);
            _saveButton.Click += delegate { SaveCurrent(true); };
            _editorCard.Controls.Add(_saveButton);

            _footer.Controls.Add(MakeFooterButton("Новая", "plus", ButtonVariant.Ghost, 10, 112, delegate { NewNote(); }));
            _deleteButton = MakeFooterButton("Удалить", "trash", ButtonVariant.Danger, 130, 100, delegate { DeleteNote(); });
            _footer.Controls.Add(_deleteButton);
            _footer.Controls.Add(MakeFooterButton("Прикрепить .docx", "attach", ButtonVariant.Ghost, 238, 164, delegate { AttachFile(); }));
            FlatButton footerSave = MakeFooterButton("Сохранить", "save", ButtonVariant.Primary, 410, 128, delegate { SaveCurrent(true); });
            _footer.Controls.Add(footerSave);

            _hint = MakeLabel("Ctrl+S — сохранить заметку", 8.5f, FontStyle.Regular, Ui.Muted);
            _hint.Dock = DockStyle.Right;
            _hint.Width = 190;
            _hint.TextAlign = ContentAlignment.MiddleRight;
            _hint.Padding = new Padding(0, 0, 16, 0);
            _footer.Controls.Add(_hint);

            _toolbar.Resize += delegate { LayoutToolbar(); };
            _editorCard.Resize += delegate { LayoutEditor(); };
            LayoutToolbar();
            LayoutEditor();
            RefreshFilters();
            RefreshList();
            LoadNote(null);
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

        private FlatButton MakeFooterButton(string text, string icon, ButtonVariant variant, int x, int w, EventHandler click)
        {
            FlatButton b = new FlatButton(text, icon, variant, w, 32);
            b.Location = new Point(x, 8);
            b.Click += click;
            return b;
        }

        private void AddLabel(string text, int y, int x)
        {
            Label l = MakeLabel(text, 8.5f, FontStyle.Bold, Ui.TextSoft);
            l.SetBounds(x, y, 220, 18);
            _editorCard.Controls.Add(l);
        }

        private void LayoutToolbar()
        {
            int w = _toolbar.Width;
            if (w <= 0) return;
            _newButton.Location = new Point(w - 18 - 112, 10);
            _attachButton.Location = new Point(_newButton.Left - 10 - 176, 10);
        }

        private void LayoutEditor()
        {
            int w = _editorCard.Width;
            int h = _editorCard.Height;
            if (w <= 0) return;
            int col = Math.Max(150, (w - 40 - 24) / 3);
            _title.Width = w - 40;
            _topic.Width = w - 40;
            _subject.SetBounds(20, 198, col, 34);
            _lesson.SetBounds(20 + col + 12, 198, col, 34);
            _student.SetBounds(20 + 2 * (col + 12), 198, col, 34);
            _dirtyLabel.SetBounds(w - 190, 14, 170, 18);

            int contentH = Math.Max(120, h - 266 - 92);
            _content.SetBounds(20, 266, w - 40, contentH);

            int fileY = h - 62;
            _fileLabel.SetBounds(20, fileY, 300, 24);
            _fileStatus.SetBounds(324, fileY, 190, 24);
            _saveButton.Location = new Point(w - 20 - 126, fileY);
            _checkButton.Location = new Point(_saveButton.Left - 8 - 112, fileY);
            _openButton.Location = new Point(_checkButton.Left - 8 - 100, fileY);
        }

        private void RebuildEditorSubjects()
        {
            int? keep = null;
            if (_subject.SelectedIndex >= 0 && _subject.SelectedIndex < _editorSubjectIds.Count)
                keep = _editorSubjectIds[_subject.SelectedIndex];

            bool wasLoading = _loading;
            _loading = true;
            _editorSubjectIds.Clear();
            _subject.Items.Clear();
            _editorSubjectIds.Add(null);
            _subject.Items.Add("Без предмета");
            for (int i = 0; i < AppState.Subjects.Count; i++)
            {
                _editorSubjectIds.Add(AppState.Subjects[i].Id);
                _subject.Items.Add(AppState.Subjects[i].Name);
            }
            int idx = 0;
            for (int i = 0; i < _editorSubjectIds.Count; i++)
            {
                if (_editorSubjectIds[i] == keep) { idx = i; break; }
            }
            _subject.SelectedIndex = idx;
            _loading = wasLoading;
        }

        private void RefreshFilters()
        {
            RebuildEditorSubjects();

            string subject = _subjectFilter.SelectedItem;
            _subjectFilter.Items.Clear();
            _subjectFilter.Items.Add("Все предметы");
            for (int i = 0; i < AppState.Subjects.Count; i++) _subjectFilter.Items.Add(AppState.Subjects[i].Name);
            _subjectFilter.SelectedItem = subject;
            if (_subjectFilter.SelectedIndex < 0) _subjectFilter.SelectedIndex = 0;

            string lesson = _lessonFilter.SelectedItem;
            _lessonFilter.Items.Clear();
            _lessonFilter.Items.Add("Все пары");
            for (int i = 0; i < AppState.Lessons.Count; i++)
            {
                Lesson l = AppState.Lessons[i];
                _lessonFilter.Items.Add(AppState.SubjectName(l.SubjectId) + ", " +
                    Ui.DayShort((DayOfWeek)(l.DayOfWeek == 7 ? 0 : l.DayOfWeek)) + " " + Ui.Time(l.Start));
            }
            _lessonFilter.SelectedItem = lesson;
            if (_lessonFilter.SelectedIndex < 0) _lessonFilter.SelectedIndex = 0;
        }

        private void RefreshList()
        {
            int? subjectId = null;
            if (_subjectFilter.SelectedIndex > 0) subjectId = AppState.Subjects[_subjectFilter.SelectedIndex - 1].Id;
            int? lessonId = null;
            if (_lessonFilter.SelectedIndex > 0 && _lessonFilter.SelectedIndex - 1 < AppState.Lessons.Count)
                lessonId = AppState.Lessons[_lessonFilter.SelectedIndex - 1].Id;
            string q = _search.Value.Trim().ToLowerInvariant();

            _filtered = new List<NoteItem>();
            for (int i = 0; i < AppState.Notes.Count; i++)
            {
                NoteItem n = AppState.Notes[i];
                if (subjectId.HasValue && n.SubjectId != subjectId) continue;
                if (lessonId.HasValue && n.LessonId != lessonId) continue;
                if (q.Length > 0)
                {
                    string hay = (n.Title + " " + n.Topic + " " + n.Content + " " + AppState.SubjectFullName(n.SubjectId)).ToLowerInvariant();
                    if (hay.IndexOf(q) < 0) continue;
                }
                _filtered.Add(n);
            }
            _list.SetNotes(_filtered);
            _subtitleLabel.Text = _filtered.Count + " " + Ui.Plural(_filtered.Count, "заметка", "заметки", "заметок") +
                " · " + AppState.Notes.Count + " всего";
            if (_current == null || (_current.Id > 0 && !_filtered.Contains(_current)))
            {
                LoadNote(_list.SelectedNote);
            }
        }

        private void OnNoteSelected()
        {
            if (_loading) return;
            NoteItem n = _list.SelectedNote;
            if (n == null) { LoadNote(null); return; }
            if (_current != null && _current.Id == n.Id) return;
            if (_dirty && _current != null)
            {
                DialogResult r = ConfirmDialog.Show(FindForm(), "Несохранённые изменения",
                    "Сохранить изменения в заметке «" + _current.Title + "»?",
                    "Сохранить", "Не сохранять", false, "Отмена");
                if (r == DialogResult.Cancel)
                {
                    _loading = true;
                    _list.SelectedNoteId = _current.Id > 0 ? _current.Id : (int?)null;
                    _loading = false;
                    return;
                }
                if (r == DialogResult.Yes)
                {
                    if (!SaveCurrent(false)) return;
                }
            }
            LoadNote(n);
        }

        private void LoadNote(NoteItem n)
        {
            _loading = true;
            _current = n;
            if (n == null)
            {
                _title.Value = "";
                _topic.Value = "";
                _content.Value = "";
                _subject.SelectedIndex = 0;
                RebuildEditorLessons();
                _lesson.SelectedIndex = 0;
                _student.SelectedIndex = 0;
                _fileLabel.Text = "Файл не прикреплён";
                _fileStatus.Text = "";
                SetEditorEnabled(false);
                _dirty = false;
                _dirtyLabel.Visible = false;
                _loading = false;
                return;
            }
            SetEditorEnabled(true);
            _title.Value = n.Title;
            _topic.Value = n.Topic;
            _content.Value = n.Content;
            int si = 0;
            for (int i = 0; i < _editorSubjectIds.Count; i++) if (_editorSubjectIds[i] == n.SubjectId) { si = i; break; }
            _subject.SelectedIndex = si;
            RebuildEditorLessons();
            int li = 0;
            for (int i = 0; i < _editorLessonIds.Count; i++) if (_editorLessonIds[i] == n.LessonId) { li = i; break; }
            _lesson.SelectedIndex = li;
            int sti = 0;
            for (int i = 0; i < _editorStudentIds.Count; i++) if (_editorStudentIds[i] == n.StudentId) { sti = i; break; }
            _student.SelectedIndex = sti;
            UpdateFileInfo();
            _dirty = false;
            _dirtyLabel.Visible = false;
            _loading = false;
        }

        private void SetEditorEnabled(bool enabled)
        {
            _title.Enabled = enabled;
            _topic.Enabled = enabled;
            _content.Enabled = enabled;
            _subject.Enabled = enabled;
            _lesson.Enabled = enabled;
            _student.Enabled = enabled;
            _saveButton.Enabled = enabled;
            _openButton.Enabled = enabled;
            _checkButton.Enabled = enabled;
            _deleteButton.Enabled = enabled && _current != null && _current.Id > 0;
        }

        private void RebuildEditorLessons()
        {
            int? subjectId = null;
            if (_subject.SelectedIndex > 0 && _subject.SelectedIndex < _editorSubjectIds.Count)
                subjectId = _editorSubjectIds[_subject.SelectedIndex];
            int? keep = null;
            if (_lesson.SelectedIndex > 0 && _lesson.SelectedIndex < _editorLessonIds.Count)
                keep = _editorLessonIds[_lesson.SelectedIndex];

            _editorLessonIds.Clear();
            _lesson.Items.Clear();
            _editorLessonIds.Add(null);
            _lesson.Items.Add("— не привязана —");
            for (int i = 0; i < AppState.Lessons.Count; i++)
            {
                Lesson l = AppState.Lessons[i];
                if (subjectId.HasValue && l.SubjectId != subjectId.Value) continue;
                _editorLessonIds.Add(l.Id);
                _lesson.Items.Add(AppState.SubjectName(l.SubjectId) + ", " +
                    Ui.DayShort((DayOfWeek)(l.DayWeekSafe())) + " " + Ui.Time(l.Start));
            }
            int idx = 0;
            for (int i = 0; i < _editorLessonIds.Count; i++) if (_editorLessonIds[i] == keep) { idx = i; break; }
            _lesson.SelectedIndex = idx;
        }

        private void MarkDirty()
        {
            if (_loading || _current == null) return;
            _dirty = true;
            _dirtyLabel.Visible = true;
        }

        private void UpdateFileInfo()
        {
            if (_current == null) return;
            if (string.IsNullOrEmpty(_current.FilePath))
            {
                _fileLabel.Text = "Файл не прикреплён";
                _fileStatus.Text = "";
                _fileStatus.ForeColor = Ui.Muted;
                return;
            }
            _fileLabel.Text = "Файл: " + _current.FileName;
            string full = AppState.ResolvePath(_current.FilePath);
            if (File.Exists(full))
            {
                _fileStatus.Text = "Файл найден";
                _fileStatus.ForeColor = Ui.Green;
            }
            else
            {
                _fileStatus.Text = "Файл не найден";
                _fileStatus.ForeColor = Ui.Red;
            }
        }

        public void NewNote()
        {
            if (_dirty && _current != null)
            {
                DialogResult r = ConfirmDialog.Show(FindForm(), "Несохранённые изменения",
                    "Сохранить изменения перед созданием новой заметки?",
                    "Сохранить", "Не сохранять", false, "Отмена");
                if (r == DialogResult.Cancel) return;
                if (r == DialogResult.Yes && !SaveCurrent(false)) return;
            }
            NoteItem n = new NoteItem();
            n.Id = 0;
            n.Title = "";
            n.Topic = "";
            n.Content = "";
            n.SubjectId = _subjectFilter.SelectedIndex > 0 ? (int?)AppState.Subjects[_subjectFilter.SelectedIndex - 1].Id : null;
            n.CreatedAt = AppState.DemoNow;
            n.UpdatedAt = AppState.DemoNow;
            _loading = true;
            _list.SelectedNoteId = null;
            _loading = false;
            LoadNote(n);
            _dirty = true;
            _dirtyLabel.Visible = true;
            _title.Box.Focus();
        }

        public bool SaveCurrent(bool showToast)
        {
            if (_current == null) return false;
            string title = _title.Value.Trim();
            if (title.Length == 0)
            {
                _title.SetError(true);
                Main.ShowToast("Не удалось сохранить", "Введите название заметки", null);
                _title.Box.Focus();
                return false;
            }
            _title.SetError(false);
            _current.Title = title;
            _current.Topic = _topic.Value.Trim();
            _current.Content = _content.Value;
            _current.SubjectId = _subject.SelectedIndex > 0 ? _editorSubjectIds[_subject.SelectedIndex] : null;
            _current.LessonId = _lesson.SelectedIndex > 0 ? _editorLessonIds[_lesson.SelectedIndex] : null;
            _current.StudentId = _student.SelectedIndex > 0 ? _editorStudentIds[_student.SelectedIndex] : null;
            _current.UpdatedAt = AppState.DemoNow;
            if (_current.Id == 0)
            {
                _current.Id = AppState.NextNoteId();
                _current.CreatedAt = AppState.DemoNow;
                AppState.Notes.Add(_current);
                _list.SelectedNoteId = _current.Id;
            }
            _dirty = false;
            _dirtyLabel.Visible = false;
            _list.Invalidate();
            RefreshFilters();
            RefreshList();
            if (showToast) Main.ShowToast("Заметка сохранена", _current.Title, null);
            Main.DataChanged();
            return true;
        }

        private void DeleteNote()
        {
            if (_current == null || _current.Id == 0) return;
            DialogResult r = ConfirmDialog.Show(FindForm(), "Удалить заметку?",
                "Заметка «" + _current.Title + "» будет удалена. Файл конспекта на диске останется.",
                "Удалить", "Отмена", true, null);
            if (r != DialogResult.Yes) return;
            NoteItem n = _current;
            AppState.Notes.Remove(n);
            _current = null;
            _dirty = false;
            _dirtyLabel.Visible = false;
            RefreshList();
            LoadNote(_list.SelectedNote);
            Main.DataChanged();
            Main.ShowToast("Заметка удалена", n.Title, null);
        }

        private void AttachFile()
        {
            if (_current == null) return;
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "Прикрепить конспект Word";
                d.Filter = "Документы Word (*.docx)|*.docx|Все файлы (*.*)|*.*";
                if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    string docsDir = Path.Combine(AppState.ProjectDirectory, "docs");
                    if (!Directory.Exists(docsDir)) Directory.CreateDirectory(docsDir);
                    string target = Path.Combine(docsDir, Path.GetFileName(d.FileName));
                    if (!string.Equals(Path.GetFullPath(target), Path.GetFullPath(d.FileName), StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(d.FileName, target, true);
                    }
                    _current.FilePath = Path.Combine("docs", Path.GetFileName(target));
                }
                catch
                {
                    _current.FilePath = d.FileName;
                }
                UpdateFileInfo();
                MarkDirty();
                Main.ShowToast("Файл прикреплён", _current.FileName, null);
            }
        }

        private void OpenFile()
        {
            if (_current == null || string.IsNullOrEmpty(_current.FilePath))
            {
                Main.ShowToast("Файл не прикреплён", "Нажмите «Прикрепить .docx»", null);
                return;
            }
            string full = AppState.ResolvePath(_current.FilePath);
            if (!File.Exists(full))
            {
                UpdateFileInfo();
                Main.ShowToast("Файл не найден", _current.FileName, null);
                return;
            }
            try { System.Diagnostics.Process.Start(full); }
            catch (Exception ex) { Main.ShowToast("Не удалось открыть файл", ex.Message, null); }
        }

        private void CheckFile()
        {
            if (_current == null) return;
            if (string.IsNullOrEmpty(_current.FilePath))
            {
                Main.ShowToast("Файл не прикреплён", "Сначала прикрепите .docx", null);
                return;
            }
            UpdateFileInfo();
            string full = AppState.ResolvePath(_current.FilePath);
            Main.ShowToast(File.Exists(full) ? "Файл найден" : "Файл не найден", full, null);
        }

        public void FilterBySubject(int? subjectId)
        {
            if (!subjectId.HasValue)
            {
                _subjectFilter.SelectedIndex = 0;
                return;
            }
            for (int i = 0; i < AppState.Subjects.Count; i++)
            {
                if (AppState.Subjects[i].Id == subjectId.Value)
                {
                    _subjectFilter.SelectedIndex = i + 1;
                    break;
                }
            }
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

    internal static class LessonDayExtensions
    {
        public static int DayWeekSafe(this Lesson l)
        {
            return l.DayOfWeek == 7 ? 0 : l.DayOfWeek;
        }
    }
}
