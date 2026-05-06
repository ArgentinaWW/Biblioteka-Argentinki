using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    public class MainForm : Form
    {
        private const int MinLeftPanelWidth = 320;
        private const int MaxLeftPanelWidth = 520;
        private const int MinControlWidth = 220;
        private const int NarrowControlWidth = 220;
        private const int MinButtonWidth = 120;
        private const int ButtonHeight = 32;
        private const int ButtonGap = 8;

        private sealed class ButtonSpec
        {
            public string Text { get; private set; }
            public EventHandler Click { get; private set; }

            public ButtonSpec(string text, EventHandler click)
            {
                Text = text;
                Click = click;
            }
        }

        private readonly TabControl tabs = new TabControl();
        private readonly StatusStrip statusStrip = new StatusStrip();
        private readonly ToolStripStatusLabel statusLabel = new ToolStripStatusLabel();

        // Books
        private DataGridView dgvBooks;
        private TextBox txtBookTitle, txtBookSearch;
        private NumericUpDown numBookYear, numBookQty;
        private ComboBox cmbBookPublisher, cmbBookGenre;
        private int? selectedBookId;

        // Authors
        private DataGridView dgvAuthors;
        private TextBox txtAuthorName, txtAuthorCountry;
        private DateTimePicker dtAuthorBirth;
        private int? selectedAuthorId;

        // Publishers
        private DataGridView dgvPublishers;
        private TextBox txtPublisherName, txtPublisherCity, txtPublisherCountry;
        private int? selectedPublisherId;

        // Genres
        private DataGridView dgvGenres;
        private TextBox txtGenreName, txtGenreDescription;
        private int? selectedGenreId;

        // Readers
        private DataGridView dgvReaders;
        private TextBox txtReaderName, txtReaderContact;
        private DateTimePicker dtReaderRegDate;
        private int? selectedReaderId;

        // BookAuthors
        private DataGridView dgvBookAuthors;
        private ComboBox cmbLinkBook, cmbLinkAuthor;
        private int? selectedLinkBookId;
        private int? selectedLinkAuthorId;

        // Issues
        private DataGridView dgvIssues;
        private ComboBox cmbIssueBook, cmbIssueReader;
        private DateTimePicker dtIssueDate, dtDueDate;
        private int? selectedIssueId;

        // Returns
        private DataGridView dgvReturns;
        private ComboBox cmbReturnIssue;
        private DateTimePicker dtReturnDate;
        private int? selectedReturnId;

        public MainForm()
        {
            Text = "LibraryFinal — учет книг, авторов и читателей";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            InitializeLayout();
            Load += (s, e) => ReloadAll();
        }

        private void InitializeLayout()
        {
            tabs.Dock = DockStyle.Fill;
            Controls.Add(tabs);

            statusStrip.Items.Add(statusLabel);
            Controls.Add(statusStrip);

            tabs.TabPages.Add(CreateBooksTab());
            tabs.TabPages.Add(CreateAuthorsTab());
            tabs.TabPages.Add(CreatePublishersTab());
            tabs.TabPages.Add(CreateGenresTab());
            tabs.TabPages.Add(CreateReadersTab());
            tabs.TabPages.Add(CreateBookAuthorsTab());
            tabs.TabPages.Add(CreateIssuesTab());
            tabs.TabPages.Add(CreateReturnsTab());
        }

        private TabPage CreateBooksTab()
        {
            var page = new TabPage("Книги");
            dgvBooks = CreateGrid();
            dgvBooks.SelectionChanged += (s, e) => FillBookFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvBooks);

            txtBookTitle = AddTextBox(panel, "Название");
            numBookYear = AddNumericUpDown(panel, "Год издания", 1900, 2100);
            numBookYear.Value = DateTime.Now.Year;
            numBookQty = AddNumericUpDown(panel, "Количество экземпляров", 0, 100000);
            numBookQty.Value = 1;
            cmbBookPublisher = AddComboBox(panel, "Издательство");
            cmbBookGenre = AddComboBox(panel, "Жанр");
            txtBookSearch = AddTextBox(panel, "Поиск по названию");

            AddButtons(panel,
                Button("Добавить", (s, e) => AddBook()),
                Button("Изменить", (s, e) => UpdateBook()),
                Button("Удалить", (s, e) => DeleteBook()),
                Button("Обновить", (s, e) => { LoadBooks(); ClearBookFields(); }),
                Button("Поиск", (s, e) => SearchBooks()));

            return page;
        }

        private TabPage CreateAuthorsTab()
        {
            var page = new TabPage("Авторы");
            dgvAuthors = CreateGrid();
            dgvAuthors.SelectionChanged += (s, e) => FillAuthorFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvAuthors);

            txtAuthorName = AddTextBox(panel, "ФИО");
            dtAuthorBirth = AddDatePicker(panel, "Дата рождения");
            txtAuthorCountry = AddTextBox(panel, "Страна");

            AddButtons(panel,
                Button("Добавить", (s, e) => AddAuthor()),
                Button("Изменить", (s, e) => UpdateAuthor()),
                Button("Удалить", (s, e) => DeleteAuthor()),
                Button("Обновить", (s, e) => { LoadAuthors(); ClearAuthorFields(); }));

            return page;
        }

        private TabPage CreatePublishersTab()
        {
            var page = new TabPage("Издательства");
            dgvPublishers = CreateGrid();
            dgvPublishers.SelectionChanged += (s, e) => FillPublisherFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvPublishers);

            txtPublisherName = AddTextBox(panel, "Наименование");
            txtPublisherCity = AddTextBox(panel, "Город");
            txtPublisherCountry = AddTextBox(panel, "Страна");

            AddButtons(panel,
                Button("Добавить", (s, e) => AddPublisher()),
                Button("Изменить", (s, e) => UpdatePublisher()),
                Button("Удалить", (s, e) => DeletePublisher()),
                Button("Обновить", (s, e) => { LoadPublishers(); ClearPublisherFields(); }));

            return page;
        }

        private TabPage CreateGenresTab()
        {
            var page = new TabPage("Жанры");
            dgvGenres = CreateGrid();
            dgvGenres.SelectionChanged += (s, e) => FillGenreFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvGenres);

            txtGenreName = AddTextBox(panel, "Наименование жанра");
            txtGenreDescription = AddTextBox(panel, "Описание");

            AddButtons(panel,
                Button("Добавить", (s, e) => AddGenre()),
                Button("Изменить", (s, e) => UpdateGenre()),
                Button("Удалить", (s, e) => DeleteGenre()),
                Button("Обновить", (s, e) => { LoadGenres(); ClearGenreFields(); }));

            return page;
        }

        private TabPage CreateReadersTab()
        {
            var page = new TabPage("Читатели");
            dgvReaders = CreateGrid();
            dgvReaders.SelectionChanged += (s, e) => FillReaderFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvReaders);

            txtReaderName = AddTextBox(panel, "ФИО");
            txtReaderContact = AddTextBox(panel, "Контактные данные");
            dtReaderRegDate = AddDatePicker(panel, "Дата регистрации");
            dtReaderRegDate.Value = DateTime.Now;

            AddButtons(panel,
                Button("Добавить", (s, e) => AddReader()),
                Button("Изменить", (s, e) => UpdateReader()),
                Button("Удалить", (s, e) => DeleteReader()),
                Button("Обновить", (s, e) => { LoadReaders(); ClearReaderFields(); }));

            return page;
        }

        private TabPage CreateBookAuthorsTab()
        {
            var page = new TabPage("Связь книг и авторов");
            dgvBookAuthors = CreateGrid();
            dgvBookAuthors.SelectionChanged += (s, e) => FillBookAuthorSelectionFromGrid();
            var panel = CreateFormPanel(page, dgvBookAuthors);

            cmbLinkBook = AddComboBox(panel, "Книга");
            cmbLinkAuthor = AddComboBox(panel, "Автор");

            AddButtons(panel,
                Button("Добавить связь", (s, e) => AddBookAuthor()),
                Button("Удалить связь", (s, e) => DeleteBookAuthor()),
                Button("Обновить", (s, e) => { LoadBookAuthors(); ClearBookAuthorFields(); }));

            return page;
        }

        private TabPage CreateIssuesTab()
        {
            var page = new TabPage("Выдачи");
            dgvIssues = CreateGrid();
            dgvIssues.SelectionChanged += (s, e) => FillIssueFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvIssues);

            cmbIssueBook = AddComboBox(panel, "Книга");
            cmbIssueReader = AddComboBox(panel, "Читатель");
            dtIssueDate = AddDatePicker(panel, "Дата выдачи");
            dtIssueDate.Value = DateTime.Now;
            dtDueDate = AddDatePicker(panel, "Срок возврата");
            dtDueDate.Value = DateTime.Now.AddDays(14);

            AddButtons(panel,
                Button("Добавить", (s, e) => AddIssue()),
                Button("Изменить", (s, e) => UpdateIssue()),
                Button("Удалить", (s, e) => DeleteIssue()),
                Button("Обновить", (s, e) => { LoadIssues(); ClearIssueFields(); }));

            return page;
        }

        private TabPage CreateReturnsTab()
        {
            var page = new TabPage("Возвраты");
            dgvReturns = CreateGrid();
            dgvReturns.SelectionChanged += (s, e) => FillReturnFieldsFromSelection();
            var panel = CreateFormPanel(page, dgvReturns);

            cmbReturnIssue = AddComboBox(panel, "Выдача");
            dtReturnDate = AddDatePicker(panel, "Дата возврата");
            dtReturnDate.Value = DateTime.Now;

            AddButtons(panel,
                Button("Добавить", (s, e) => AddReturn()),
                Button("Изменить", (s, e) => UpdateReturn()),
                Button("Удалить", (s, e) => DeleteReturn()),
                Button("Обновить", (s, e) => { LoadReturns(); ClearReturnFields(); }));

            return page;
        }

        private FlowLayoutPanel CreateFormPanel(Control parent, Control grid)
        {
            var container = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 380,
                FixedPanel = FixedPanel.Panel1
            };
            container.Panel1MinSize = MinLeftPanelWidth;

            var left = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12) };
            var content = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };

            grid.Dock = DockStyle.Fill;
            right.Controls.Add(grid);

            left.Controls.Add(content);
            container.Panel1.Controls.Add(left);
            container.Panel2.Controls.Add(right);
            parent.Controls.Add(container);

            left.Resize += (s, e) => UpdateLeftPanelLayout(container, left, content);
            container.Resize += (s, e) => UpdateLeftPanelLayout(container, left, content);
            UpdateLeftPanelLayout(container, left, content);

            return content;
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Dock = DockStyle.Fill
            };
        }

        private void UpdateLeftPanelLayout(SplitContainer container, Panel host, FlowLayoutPanel content)
        {
            int availableTotalWidth = Math.Max(0, container.ClientSize.Width);
            int preferredLeftWidth = Math.Max(
                MinLeftPanelWidth,
                Math.Min(MaxLeftPanelWidth, availableTotalWidth / 3));

            int maxAllowedLeftWidth = Math.Max(MinLeftPanelWidth, availableTotalWidth - 260);
            container.SplitterDistance = Math.Min(preferredLeftWidth, maxAllowedLeftWidth);

            int contentWidth = Math.Max(
                MinControlWidth,
                host.ClientSize.Width - host.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);

            content.Width = contentWidth;

            foreach (Control child in content.Controls)
            {
                child.Width = contentWidth;

                var field = child as TableLayoutPanel;
                if (field != null)
                {
                    foreach (Control inner in field.Controls)
                    {
                        var label = inner as Label;
                        if (label != null)
                        {
                            label.MaximumSize = new Size(Math.Max(100, contentWidth - 4), 0);
                            continue;
                        }

                        if (inner is TextBox || inner is ComboBox)
                            inner.Width = Math.Max(MinControlWidth, contentWidth - 6);
                    }
                }

                var buttonsPanel = child as FlowLayoutPanel;
                if (buttonsPanel != null)
                {
                    int buttonCount = Math.Max(1, buttonsPanel.Controls.Count);
                    int columns = contentWidth >= 430 ? 3 : (contentWidth >= 280 ? 2 : 1);
                    columns = Math.Min(columns, buttonCount);

                    int buttonWidth = Math.Max(
                        MinButtonWidth,
                        (contentWidth - ((columns - 1) * ButtonGap)) / columns);

                    foreach (Control inner in buttonsPanel.Controls)
                        inner.Width = buttonWidth;
                }
            }
        }

        private TableLayoutPanel CreateFieldPanel(string labelText, Control control)
        {
            var field = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0)
            };
            field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var label = new Label
            {
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6),
                Text = labelText
            };

            control.Margin = new Padding(0);
            field.Controls.Add(label, 0, 0);
            field.Controls.Add(control, 0, 1);

            return field;
        }

        private TextBox AddTextBox(FlowLayoutPanel panel, string label)
        {
            var box = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right };
            panel.Controls.Add(CreateFieldPanel(label, box));
            return box;
        }

        private NumericUpDown AddNumericUpDown(FlowLayoutPanel panel, string label, int min, int max)
        {
            var nud = new NumericUpDown
            {
                Width = NarrowControlWidth,
                Minimum = min,
                Maximum = max,
                Anchor = AnchorStyles.Left
            };
            panel.Controls.Add(CreateFieldPanel(label, nud));
            return nud;
        }

        private ComboBox AddComboBox(FlowLayoutPanel panel, string label)
        {
            var cb = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            panel.Controls.Add(CreateFieldPanel(label, cb));
            return cb;
        }

        private DateTimePicker AddDatePicker(FlowLayoutPanel panel, string label)
        {
            var dt = new DateTimePicker
            {
                Width = NarrowControlWidth,
                Format = DateTimePickerFormat.Short,
                Anchor = AnchorStyles.Left
            };
            panel.Controls.Add(CreateFieldPanel(label, dt));
            return dt;
        }

        private ButtonSpec Button(string text, EventHandler click)
        {
            return new ButtonSpec(text, click);
        }

        private void AddButtons(FlowLayoutPanel panel, params ButtonSpec[] buttons)
        {
            var buttonsPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0)
            };

            foreach (var item in buttons)
            {
                var btn = new Button
                {
                    Text = item.Text,
                    Width = MinButtonWidth,
                    Height = ButtonHeight,
                    Margin = new Padding(0, 0, ButtonGap, ButtonGap)
                };
                btn.Click += item.Click;
                buttonsPanel.Controls.Add(btn);
            }

            panel.Controls.Add(buttonsPanel);
        }

        private void ReloadAll()
        {
            try
            {
                LoadPublishers();
                LoadGenres();
                LoadAuthors();
                LoadReaders();
                LoadBooks();
                LoadBookAuthors();
                LoadIssues();
                LoadReturns();
                LoadCombos();
                SetStatus("База данных LibraryFinal подключена успешно.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Ошибка загрузки данных.");
            }
        }

        private void LoadCombos()
        {
            LoadCombo(cmbBookPublisher, "SELECT Id_Publisher, PublisherName FROM Publishers ORDER BY PublisherName");
            LoadCombo(cmbBookGenre, "SELECT Id_Genre, GenreName FROM Genres ORDER BY GenreName");
            LoadCombo(cmbLinkBook, "SELECT Id_Book, Title FROM Books ORDER BY Title");
            LoadCombo(cmbLinkAuthor, "SELECT Id_Author, FullName FROM Authors ORDER BY FullName");
            LoadCombo(cmbIssueBook, "SELECT Id_Book, Title FROM Books ORDER BY Title");
            LoadCombo(cmbIssueReader, "SELECT Id_Reader, FullName FROM Readers ORDER BY FullName");
            LoadCombo(cmbReturnIssue, "SELECT I.Id_Issue, B.Title || ' / ' || R.FullName || ' / ' || IFNULL(I.IssueDate, '') AS Info " +
                                     "FROM Issues I INNER JOIN Books B ON B.Id_Book = I.Id_Book INNER JOIN Readers R ON R.Id_Reader = I.Id_Reader " +
                                     "ORDER BY I.Id_Issue");
        }

        private void LoadCombo(ComboBox combo, string sql)
        {
            if (combo == null) return;
            var dt = Db.Query(sql);
            combo.DataSource = dt;
            combo.DisplayMember = dt.Columns[1].ColumnName;
            combo.ValueMember = dt.Columns[0].ColumnName;
            combo.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
        }

        private void LoadPublishers()
        {
            dgvPublishers.DataSource = Db.Query("SELECT Id_Publisher, PublisherName, City, Country FROM Publishers ORDER BY PublisherName");
        }

        private void LoadGenres()
        {
            dgvGenres.DataSource = Db.Query("SELECT Id_Genre, GenreName, Description FROM Genres ORDER BY GenreName");
        }

        private void LoadAuthors()
        {
            dgvAuthors.DataSource = Db.Query("SELECT Id_Author, FullName, BirthDate, Country FROM Authors ORDER BY FullName");
        }

        private void LoadReaders()
        {
            dgvReaders.DataSource = Db.Query("SELECT Id_Reader, FullName, ContactInfo, RegistrationDate FROM Readers ORDER BY FullName");
        }

        private void LoadBooks(string filter = null)
        {
            string sql =
                "SELECT b.Id_Book, b.Title, b.YearPublished, b.Quantity, p.PublisherName AS [Издательство], g.GenreName AS [Жанр] " +
                "FROM Books b " +
                "INNER JOIN Publishers p ON p.Id_Publisher = b.Id_Publisher " +
                "INNER JOIN Genres g ON g.Id_Genre = b.Id_Genre ";
            if (!string.IsNullOrWhiteSpace(filter))
                sql += "WHERE b.Title LIKE @filter ";
            sql += "ORDER BY b.Title";

            dgvBooks.DataSource = string.IsNullOrWhiteSpace(filter)
                ? Db.Query(sql)
                : Db.Query(sql, new SQLiteParameter("@filter", "%" + filter + "%"));
        }

        private void LoadBookAuthors()
        {
            dgvBookAuthors.DataSource = Db.Query(
                "SELECT ba.Id_Book, b.Title AS [Книга], ba.Id_Author, a.FullName AS [Автор] " +
                "FROM BookAuthors ba " +
                "INNER JOIN Books b ON b.Id_Book = ba.Id_Book " +
                "INNER JOIN Authors a ON a.Id_Author = ba.Id_Author " +
                "ORDER BY b.Title, a.FullName");
        }

        private void LoadIssues()
        {
            dgvIssues.DataSource = Db.Query(
                "SELECT i.Id_Issue, b.Title AS [Книга], r.FullName AS [Читатель], i.IssueDate, i.DueDate " +
                "FROM Issues i " +
                "INNER JOIN Books b ON b.Id_Book = i.Id_Book " +
                "INNER JOIN Readers r ON r.Id_Reader = i.Id_Reader " +
                "ORDER BY i.Id_Issue DESC");
        }

        private void LoadReturns()
        {
            dgvReturns.DataSource = Db.Query(
                "SELECT rt.Id_Return, rt.Id_Issue, rt.ReturnDate " +
                "FROM Returns rt ORDER BY rt.Id_Return DESC");
        }

        private void FillBookFieldsFromSelection()
        {
            if (dgvBooks.CurrentRow == null) return;
            if (dgvBooks.CurrentRow.Cells[0].Value == null) return;
            selectedBookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells[0].Value);
            txtBookTitle.Text = Convert.ToString(dgvBooks.CurrentRow.Cells[1].Value);
            numBookYear.Value = SafeToDecimal(dgvBooks.CurrentRow.Cells[2].Value, DateTime.Now.Year);
            numBookQty.Value = SafeToDecimal(dgvBooks.CurrentRow.Cells[3].Value, 1);
        }

        private void FillAuthorFieldsFromSelection()
        {
            if (dgvAuthors.CurrentRow == null) return;
            if (dgvAuthors.CurrentRow.Cells[0].Value == null) return;
            selectedAuthorId = Convert.ToInt32(dgvAuthors.CurrentRow.Cells[0].Value);
            txtAuthorName.Text = Convert.ToString(dgvAuthors.CurrentRow.Cells[1].Value);
            dtAuthorBirth.Value = Convert.ToDateTime(dgvAuthors.CurrentRow.Cells[2].Value);
            txtAuthorCountry.Text = Convert.ToString(dgvAuthors.CurrentRow.Cells[3].Value);
        }

        private void FillPublisherFieldsFromSelection()
        {
            if (dgvPublishers.CurrentRow == null) return;
            if (dgvPublishers.CurrentRow.Cells[0].Value == null) return;
            selectedPublisherId = Convert.ToInt32(dgvPublishers.CurrentRow.Cells[0].Value);
            txtPublisherName.Text = Convert.ToString(dgvPublishers.CurrentRow.Cells[1].Value);
            txtPublisherCity.Text = Convert.ToString(dgvPublishers.CurrentRow.Cells[2].Value);
            txtPublisherCountry.Text = Convert.ToString(dgvPublishers.CurrentRow.Cells[3].Value);
        }

        private void FillGenreFieldsFromSelection()
        {
            if (dgvGenres.CurrentRow == null) return;
            if (dgvGenres.CurrentRow.Cells[0].Value == null) return;
            selectedGenreId = Convert.ToInt32(dgvGenres.CurrentRow.Cells[0].Value);
            txtGenreName.Text = Convert.ToString(dgvGenres.CurrentRow.Cells[1].Value);
            txtGenreDescription.Text = Convert.ToString(dgvGenres.CurrentRow.Cells[2].Value);
        }

        private void FillReaderFieldsFromSelection()
        {
            if (dgvReaders.CurrentRow == null) return;
            if (dgvReaders.CurrentRow.Cells[0].Value == null) return;
            selectedReaderId = Convert.ToInt32(dgvReaders.CurrentRow.Cells[0].Value);
            txtReaderName.Text = Convert.ToString(dgvReaders.CurrentRow.Cells[1].Value);
            txtReaderContact.Text = Convert.ToString(dgvReaders.CurrentRow.Cells[2].Value);
            dtReaderRegDate.Value = Convert.ToDateTime(dgvReaders.CurrentRow.Cells[3].Value);
        }

        private void FillBookAuthorSelectionFromGrid()
        {
            if (dgvBookAuthors.CurrentRow == null) return;
            if (dgvBookAuthors.CurrentRow.Cells[0].Value == null) return;
            selectedLinkBookId = Convert.ToInt32(dgvBookAuthors.CurrentRow.Cells[0].Value);
            selectedLinkAuthorId = Convert.ToInt32(dgvBookAuthors.CurrentRow.Cells[2].Value);
        }

        private void FillIssueFieldsFromSelection()
        {
            if (dgvIssues.CurrentRow == null) return;
            if (dgvIssues.CurrentRow.Cells[0].Value == null) return;
            selectedIssueId = Convert.ToInt32(dgvIssues.CurrentRow.Cells[0].Value);
            if (dgvIssues.CurrentRow.Cells[3].Value != DBNull.Value) dtIssueDate.Value = Convert.ToDateTime(dgvIssues.CurrentRow.Cells[3].Value);
            if (dgvIssues.CurrentRow.Cells[4].Value != DBNull.Value) dtDueDate.Value = Convert.ToDateTime(dgvIssues.CurrentRow.Cells[4].Value);
        }

        private void FillReturnFieldsFromSelection()
        {
            if (dgvReturns.CurrentRow == null) return;
            if (dgvReturns.CurrentRow.Cells[0].Value == null) return;
            selectedReturnId = Convert.ToInt32(dgvReturns.CurrentRow.Cells[0].Value);
            if (dgvReturns.CurrentRow.Cells[2].Value != DBNull.Value) dtReturnDate.Value = Convert.ToDateTime(dgvReturns.CurrentRow.Cells[2].Value);
        }

        private decimal SafeToDecimal(object value, decimal fallback)
        {
            try { return Convert.ToDecimal(value); }
            catch { return fallback; }
        }

        // Books
        private void AddBook()
        {
            Db.Execute(@"INSERT INTO Books (Title, YearPublished, Quantity, Id_Publisher, Id_Genre)
                         VALUES (@Title, @YearPublished, @Quantity, @Id_Publisher, @Id_Genre)",
                new SQLiteParameter("@Title", txtBookTitle.Text.Trim()),
                new SQLiteParameter("@YearPublished", (int)numBookYear.Value),
                new SQLiteParameter("@Quantity", (int)numBookQty.Value),
                new SQLiteParameter("@Id_Publisher", cmbBookPublisher.SelectedValue),
                new SQLiteParameter("@Id_Genre", cmbBookGenre.SelectedValue));
            ReloadAll();
            ClearBookFields();
        }

        private void UpdateBook()
        {
            if (!selectedBookId.HasValue) return;
            Db.Execute(@"UPDATE Books SET Title=@Title, YearPublished=@YearPublished, Quantity=@Quantity, Id_Publisher=@Id_Publisher, Id_Genre=@Id_Genre
                         WHERE Id_Book=@Id_Book",
                new SQLiteParameter("@Title", txtBookTitle.Text.Trim()),
                new SQLiteParameter("@YearPublished", (int)numBookYear.Value),
                new SQLiteParameter("@Quantity", (int)numBookQty.Value),
                new SQLiteParameter("@Id_Publisher", cmbBookPublisher.SelectedValue),
                new SQLiteParameter("@Id_Genre", cmbBookGenre.SelectedValue),
                new SQLiteParameter("@Id_Book", selectedBookId.Value));
            ReloadAll();
            ClearBookFields();
        }

        private void DeleteBook()
        {
            if (!selectedBookId.HasValue) return;
            if (MessageBox.Show("Удалить книгу?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Db.Execute("DELETE FROM Books WHERE Id_Book=@Id_Book",
                new SQLiteParameter("@Id_Book", selectedBookId.Value));
            ReloadAll();
            ClearBookFields();
        }

        private void SearchBooks()
        {
            LoadBooks(txtBookSearch.Text.Trim());
        }

        private void ClearBookFields()
        {
            selectedBookId = null;
            txtBookTitle.Clear();
            numBookYear.Value = DateTime.Now.Year;
            numBookQty.Value = 1;
        }

        // Authors
        private void AddAuthor()
        {
            Db.Execute(@"INSERT INTO Authors (FullName, BirthDate, Country)
                         VALUES (@FullName, @BirthDate, @Country)",
                new SQLiteParameter("@FullName", txtAuthorName.Text.Trim()),
                new SQLiteParameter("@BirthDate", dtAuthorBirth.Value.Date),
                new SQLiteParameter("@Country", txtAuthorCountry.Text.Trim()));
            ReloadAll();
            ClearAuthorFields();
        }

        private void UpdateAuthor()
        {
            if (!selectedAuthorId.HasValue) return;
            Db.Execute(@"UPDATE Authors SET FullName=@FullName, BirthDate=@BirthDate, Country=@Country
                         WHERE Id_Author=@Id_Author",
                new SQLiteParameter("@FullName", txtAuthorName.Text.Trim()),
                new SQLiteParameter("@BirthDate", dtAuthorBirth.Value.Date),
                new SQLiteParameter("@Country", txtAuthorCountry.Text.Trim()),
                new SQLiteParameter("@Id_Author", selectedAuthorId.Value));
            ReloadAll();
            ClearAuthorFields();
        }

        private void DeleteAuthor()
        {
            if (!selectedAuthorId.HasValue) return;
            if (MessageBox.Show("Удалить автора?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Db.Execute("DELETE FROM Authors WHERE Id_Author=@Id_Author",
                new SQLiteParameter("@Id_Author", selectedAuthorId.Value));
            ReloadAll();
            ClearAuthorFields();
        }

        private void ClearAuthorFields()
        {
            selectedAuthorId = null;
            txtAuthorName.Clear();
            txtAuthorCountry.Clear();
            dtAuthorBirth.Value = new DateTime(1990, 1, 1);
        }

        // Publishers
        private void AddPublisher()
        {
            Db.Execute(@"INSERT INTO Publishers (PublisherName, City, Country)
                         VALUES (@PublisherName, @City, @Country)",
                new SQLiteParameter("@PublisherName", txtPublisherName.Text.Trim()),
                new SQLiteParameter("@City", txtPublisherCity.Text.Trim()),
                new SQLiteParameter("@Country", txtPublisherCountry.Text.Trim()));
            ReloadAll();
            ClearPublisherFields();
        }

        private void UpdatePublisher()
        {
            if (!selectedPublisherId.HasValue) return;
            Db.Execute(@"UPDATE Publishers SET PublisherName=@PublisherName, City=@City, Country=@Country
                         WHERE Id_Publisher=@Id_Publisher",
                new SQLiteParameter("@PublisherName", txtPublisherName.Text.Trim()),
                new SQLiteParameter("@City", txtPublisherCity.Text.Trim()),
                new SQLiteParameter("@Country", txtPublisherCountry.Text.Trim()),
                new SQLiteParameter("@Id_Publisher", selectedPublisherId.Value));
            ReloadAll();
            ClearPublisherFields();
        }

        private void DeletePublisher()
        {
            if (!selectedPublisherId.HasValue) return;
            if (MessageBox.Show("Удалить издательство?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Db.Execute("DELETE FROM Publishers WHERE Id_Publisher=@Id_Publisher",
                new SQLiteParameter("@Id_Publisher", selectedPublisherId.Value));
            ReloadAll();
            ClearPublisherFields();
        }

        private void ClearPublisherFields()
        {
            selectedPublisherId = null;
            txtPublisherName.Clear();
            txtPublisherCity.Clear();
            txtPublisherCountry.Clear();
        }

        // Genres
        private void AddGenre()
        {
            Db.Execute(@"INSERT INTO Genres (GenreName, Description)
                         VALUES (@GenreName, @Description)",
                new SQLiteParameter("@GenreName", txtGenreName.Text.Trim()),
                new SQLiteParameter("@Description", txtGenreDescription.Text.Trim()));
            ReloadAll();
            ClearGenreFields();
        }

        private void UpdateGenre()
        {
            if (!selectedGenreId.HasValue) return;
            Db.Execute(@"UPDATE Genres SET GenreName=@GenreName, Description=@Description
                         WHERE Id_Genre=@Id_Genre",
                new SQLiteParameter("@GenreName", txtGenreName.Text.Trim()),
                new SQLiteParameter("@Description", txtGenreDescription.Text.Trim()),
                new SQLiteParameter("@Id_Genre", selectedGenreId.Value));
            ReloadAll();
            ClearGenreFields();
        }

        private void DeleteGenre()
        {
            if (!selectedGenreId.HasValue) return;
            if (MessageBox.Show("Удалить жанр?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Db.Execute("DELETE FROM Genres WHERE Id_Genre=@Id_Genre",
                new SQLiteParameter("@Id_Genre", selectedGenreId.Value));
            ReloadAll();
            ClearGenreFields();
        }

        private void ClearGenreFields()
        {
            selectedGenreId = null;
            txtGenreName.Clear();
            txtGenreDescription.Clear();
        }

        // Readers
        private void AddReader()
        {
            Db.Execute(@"INSERT INTO Readers (FullName, ContactInfo, RegistrationDate)
                         VALUES (@FullName, @ContactInfo, @RegistrationDate)",
                new SQLiteParameter("@FullName", txtReaderName.Text.Trim()),
                new SQLiteParameter("@ContactInfo", txtReaderContact.Text.Trim()),
                new SQLiteParameter("@RegistrationDate", dtReaderRegDate.Value.Date));
            ReloadAll();
            ClearReaderFields();
        }

        private void UpdateReader()
        {
            if (!selectedReaderId.HasValue) return;
            Db.Execute(@"UPDATE Readers SET FullName=@FullName, ContactInfo=@ContactInfo, RegistrationDate=@RegistrationDate
                         WHERE Id_Reader=@Id_Reader",
                new SQLiteParameter("@FullName", txtReaderName.Text.Trim()),
                new SQLiteParameter("@ContactInfo", txtReaderContact.Text.Trim()),
                new SQLiteParameter("@RegistrationDate", dtReaderRegDate.Value.Date),
                new SQLiteParameter("@Id_Reader", selectedReaderId.Value));
            ReloadAll();
            ClearReaderFields();
        }

        private void DeleteReader()
        {
            if (!selectedReaderId.HasValue) return;
            if (MessageBox.Show("Удалить читателя?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Db.Execute("DELETE FROM Readers WHERE Id_Reader=@Id_Reader",
                new SQLiteParameter("@Id_Reader", selectedReaderId.Value));
            ReloadAll();
            ClearReaderFields();
        }

        private void ClearReaderFields()
        {
            selectedReaderId = null;
            txtReaderName.Clear();
            txtReaderContact.Clear();
            dtReaderRegDate.Value = DateTime.Now;
        }

        // BookAuthors
        private void AddBookAuthor()
        {
            if (cmbLinkBook.SelectedValue == null || cmbLinkAuthor.SelectedValue == null) return;
            Db.Execute(@"INSERT INTO BookAuthors (Id_Book, Id_Author)
                         VALUES (@Id_Book, @Id_Author)",
                new SQLiteParameter("@Id_Book", cmbLinkBook.SelectedValue),
                new SQLiteParameter("@Id_Author", cmbLinkAuthor.SelectedValue));
            ReloadAll();
            ClearBookAuthorFields();
        }

        private void DeleteBookAuthor()
        {
            if (!selectedLinkBookId.HasValue || !selectedLinkAuthorId.HasValue) return;
            Db.Execute(@"DELETE FROM BookAuthors WHERE Id_Book=@Id_Book AND Id_Author=@Id_Author",
                new SQLiteParameter("@Id_Book", selectedLinkBookId.Value),
                new SQLiteParameter("@Id_Author", selectedLinkAuthorId.Value));
            ReloadAll();
            ClearBookAuthorFields();
        }

        private void ClearBookAuthorFields()
        {
            selectedLinkBookId = null;
            selectedLinkAuthorId = null;
        }

        // Issues
        private void AddIssue()
        {
            if (cmbIssueBook.SelectedValue == null || cmbIssueReader.SelectedValue == null) return;
            Db.Execute(@"INSERT INTO Issues (Id_Book, Id_Reader, IssueDate, DueDate)
                         VALUES (@Id_Book, @Id_Reader, @IssueDate, @DueDate)",
                new SQLiteParameter("@Id_Book", cmbIssueBook.SelectedValue),
                new SQLiteParameter("@Id_Reader", cmbIssueReader.SelectedValue),
                new SQLiteParameter("@IssueDate", dtIssueDate.Value.Date),
                new SQLiteParameter("@DueDate", dtDueDate.Value.Date));
            ReloadAll();
            ClearIssueFields();
        }

        private void UpdateIssue()
        {
            if (!selectedIssueId.HasValue) return;
            Db.Execute(@"UPDATE Issues SET Id_Book=@Id_Book, Id_Reader=@Id_Reader, IssueDate=@IssueDate, DueDate=@DueDate
                         WHERE Id_Issue=@Id_Issue",
                new SQLiteParameter("@Id_Book", cmbIssueBook.SelectedValue),
                new SQLiteParameter("@Id_Reader", cmbIssueReader.SelectedValue),
                new SQLiteParameter("@IssueDate", dtIssueDate.Value.Date),
                new SQLiteParameter("@DueDate", dtDueDate.Value.Date),
                new SQLiteParameter("@Id_Issue", selectedIssueId.Value));
            ReloadAll();
            ClearIssueFields();
        }

        private void DeleteIssue()
        {
            if (!selectedIssueId.HasValue) return;
            Db.Execute("DELETE FROM Issues WHERE Id_Issue=@Id_Issue",
                new SQLiteParameter("@Id_Issue", selectedIssueId.Value));
            ReloadAll();
            ClearIssueFields();
        }

        private void ClearIssueFields()
        {
            selectedIssueId = null;
            dtIssueDate.Value = DateTime.Now;
            dtDueDate.Value = DateTime.Now.AddDays(14);
        }

        // Returns
        private void AddReturn()
        {
            if (cmbReturnIssue.SelectedValue == null) return;
            Db.Execute(@"INSERT INTO Returns (Id_Issue, ReturnDate)
                         VALUES (@Id_Issue, @ReturnDate)",
                new SQLiteParameter("@Id_Issue", cmbReturnIssue.SelectedValue),
                new SQLiteParameter("@ReturnDate", dtReturnDate.Value.Date));
            ReloadAll();
            ClearReturnFields();
        }

        private void UpdateReturn()
        {
            if (!selectedReturnId.HasValue) return;
            Db.Execute(@"UPDATE Returns SET Id_Issue=@Id_Issue, ReturnDate=@ReturnDate
                         WHERE Id_Return=@Id_Return",
                new SQLiteParameter("@Id_Issue", cmbReturnIssue.SelectedValue),
                new SQLiteParameter("@ReturnDate", dtReturnDate.Value.Date),
                new SQLiteParameter("@Id_Return", selectedReturnId.Value));
            ReloadAll();
            ClearReturnFields();
        }

        private void DeleteReturn()
        {
            if (!selectedReturnId.HasValue) return;
            Db.Execute("DELETE FROM Returns WHERE Id_Return=@Id_Return",
                new SQLiteParameter("@Id_Return", selectedReturnId.Value));
            ReloadAll();
            ClearReturnFields();
        }

        private void ClearReturnFields()
        {
            selectedReturnId = null;
            dtReturnDate.Value = DateTime.Now;
        }

        private void SetStatus(string message)
        {
            statusLabel.Text = message;
        }
    }
}
