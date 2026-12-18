using Core.Models;
using Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using WpfClient.DTO;
using WpfClient.Localization;
using WpfClient.Views.Authors;
using WpfClient.Views.Books;
using WpfClient.Views.Publishers;
using WpfClient.Views.Visitors;
using WpfClient.Localization;

namespace WpfClient
{
    public partial class MainWindow : Window
    {
        private VisitorService _visitorService;
        private AuthorService _authorService;
        private BookService _bookService;
        private DispatcherTimer _timer;
        private const int PageSize = 16;
        private List<VisitorDTO> _visitorRows = new();
        private List<AuthorDTO> _authorRows = new();
        private List<BookDTO> _bookRows = new();
        private int _visitorPage = 1;
        private int _authorPage = 1;
        private int _bookPage = 1;
        private string _visitorSort = "";
        private string _authorSort = "";
        private string _bookSort = "";
        private ListSortDirection _visitorSortDirection = ListSortDirection.Ascending;
        private ListSortDirection _authorSortDirection = ListSortDirection.Ascending;
        private ListSortDirection _bookSortDirection = ListSortDirection.Ascending;

        public MainWindow()
        {
            InitializeComponent();
            ConfigureWindowSize();
            ConfigureKeyboardShortcuts();

            _visitorService = new VisitorService();
            _authorService = new AuthorService();
            _bookService = new BookService();
            // Status bar sat 8.8
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;
            _timer.Start();
            Timer_Tick(null, EventArgs.Empty);

            // Inicijalni prikaz - ucitaj posetioce pri pokretanju 8.9
            LoadVisitors();
            LoadBooks();
            LoadAuthors();

            LocalizationManager.Instance.PropertyChanged += (s, e) =>
            {
                MainTabControl_SelectionChanged(this, null); // osveži status bar tab tekst
                RenderVisitors(); // osveži page text
                RenderAuthors();
                RenderBooks();
            };
        }



        private sealed class DelegateCommand : ICommand
        {
            private readonly Action _execute;

            public DelegateCommand(Action execute)
            {
                _execute = execute;
            }

            public event EventHandler? CanExecuteChanged
            {
                add { }
                remove { }
            }
            public bool CanExecute(object? parameter) => true;
            public void Execute(object? parameter) => _execute();
        }

        private void ConfigureWindowSize()
        {
            Width = SystemParameters.WorkArea.Width * 0.75;
            Height = SystemParameters.WorkArea.Height * 0.75;
            Left = SystemParameters.WorkArea.Left + (SystemParameters.WorkArea.Width - Width) / 2;
            Top = SystemParameters.WorkArea.Top + (SystemParameters.WorkArea.Height - Height) / 2;
        }

        private void ConfigureKeyboardShortcuts()
        {
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => New(this, new RoutedEventArgs())), Key.N, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Save(this, new RoutedEventArgs())), Key.S, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Edit(this, new RoutedEventArgs())), Key.E, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Details(this, new RoutedEventArgs())), Key.D, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Delete(this, new RoutedEventArgs())), Key.Delete, ModifierKeys.None));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => SearchBox.Focus()), Key.F, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Visitors(this, new RoutedEventArgs())), Key.D1, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Books(this, new RoutedEventArgs())), Key.D2, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => Authors(this, new RoutedEventArgs())), Key.D3, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => OpenPublishersWindow(this, new RoutedEventArgs())), Key.D4, ModifierKeys.Control));
            InputBindings.Add(new KeyBinding(new DelegateCommand(() => OpenAbout(this, new RoutedEventArgs())), Key.F1, ModifierKeys.None));
        }

        // ===================== CREATE 8.10 =====================

        private void New(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == VisitorsTab)
            {
                var dlg = new AddVisitor { Owner = this };
                if (dlg.ShowDialog() == true)
                    LoadVisitors();
            }
            else if (MainTabControl.SelectedItem == AuthorsTab)
            {
                var dlg = new AddAuthor { Owner = this };
                if (dlg.ShowDialog() == true)
                    LoadAuthors();
            }
            else if (MainTabControl.SelectedItem == BooksTab)
            {
                var dlg = new AddBook { Owner = this };
                if (dlg.ShowDialog() == true)
                    LoadBooks();
            }
        }

        // ===================== READ 8.9 =====================

        private void Visitors(object sender, RoutedEventArgs e)
        {
            LoadVisitors();
            MainTabControl.SelectedItem = VisitorsTab;
        }

        private void Authors(object sender, RoutedEventArgs e)
        {
            LoadAuthors();
            MainTabControl.SelectedItem = AuthorsTab;
        }

        private void Books(object sender, RoutedEventArgs e)
        {
            LoadBooks();
            MainTabControl.SelectedItem = BooksTab;
        }

        private void OpenPublishersWindow(object sender, RoutedEventArgs e)
        {
            var window = new PublisherWindow { Owner = this };
            window.ShowDialog();
        }

        private void LoadVisitors()
        {
            try
            {
                _visitorService = new VisitorService();
                _visitorRows = _visitorService.GetAll()
                    .Select(v => new VisitorDTO(v))
                    .ToList();
                _visitorPage = 1;
                RenderVisitors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(LocalizationManager.Instance["Error_Generic"], ex.Message));
            }
        }

        private void LoadAuthors()
        {
            try
            {
                _authorService = new AuthorService();
                _authorRows = _authorService.GetAll()
                    .Select(a => new AuthorDTO(a))
                    .ToList();
                _authorPage = 1;
                RenderAuthors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(LocalizationManager.Instance["Error_Generic"], ex.Message));
            }
        }

        private void LoadBooks()
        {
            try
            {
                _bookService = new BookService();
                _bookRows = _bookService.GetAll()
                    .Select(b => new BookDTO(b))
                    .ToList();
                _bookPage = 1;
                RenderBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(LocalizationManager.Instance["Error_Generic"], ex.Message));
            }
        }

        // ===================== PRETRAGA 8.19 =====================

        private void Search(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text.Trim().ToLower();

            if (MainTabControl.SelectedItem == VisitorsTab)
            {
                try
                {
                    _visitorService = new VisitorService();
                    var results = string.IsNullOrWhiteSpace(query)
                        ? _visitorService.GetAll()
                        : _visitorService.Search(query);
                    _visitorRows = results.Select(v => new VisitorDTO(v)).ToList();
                    _visitorPage = 1;
                    RenderVisitors();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else if (MainTabControl.SelectedItem == AuthorsTab)
            {
                try
                {
                    _authorService = new AuthorService();
                    var results = string.IsNullOrWhiteSpace(query)
                        ? _authorService.GetAll()
                        : _authorService.Search(query);
                    _authorRows = results.Select(a => new AuthorDTO(a)).ToList();
                    _authorPage = 1;
                    RenderAuthors();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else if (MainTabControl.SelectedItem == BooksTab)
            {
                try
                {
                    _bookService = new BookService();
                    var results = string.IsNullOrWhiteSpace(query)
                        ? _bookService.GetAll()
                        : _bookService.Search(query);
                    _bookRows = results.Select(b => new BookDTO(b)).ToList();
                    _bookPage = 1;
                    RenderBooks();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Search(sender, new RoutedEventArgs());
                e.Handled = true;
            }
        }

        // ===================== SORTIRANJE I PAGINACIJA 8.20 =====================

        private void Grid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            string sortMember = e.Column.SortMemberPath;
            if (string.IsNullOrWhiteSpace(sortMember))
                return;

            e.Handled = true;

            if (sender == VisitorsGrid)
            {
                UpdateSort(ref _visitorSort, ref _visitorSortDirection, sortMember);
                _visitorPage = 1;
                RenderVisitors();
            }
            else if (sender == AuthorsGrid)
            {
                UpdateSort(ref _authorSort, ref _authorSortDirection, sortMember);
                _authorPage = 1;
                RenderAuthors();
            }
            else if (sender == BooksGrid)
            {
                UpdateSort(ref _bookSort, ref _bookSortDirection, sortMember);
                _bookPage = 1;
                RenderBooks();
            }
        }

        private static void UpdateSort(ref string currentSort, ref ListSortDirection currentDirection, string newSort)
        {
            if (currentSort == newSort)
            {
                currentDirection = currentDirection == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                currentSort = newSort;
                currentDirection = ListSortDirection.Ascending;
            }
        }

        private void PreviousPage_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == VisitorsTab && _visitorPage > 1)
            {
                _visitorPage--;
                RenderVisitors();
            }
            else if (MainTabControl.SelectedItem == AuthorsTab && _authorPage > 1)
            {
                _authorPage--;
                RenderAuthors();
            }
            else if (MainTabControl.SelectedItem == BooksTab && _bookPage > 1)
            {
                _bookPage--;
                RenderBooks();
            }
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == VisitorsTab && _visitorPage < GetTotalPages(_visitorRows.Count))
            {
                _visitorPage++;
                RenderVisitors();
            }
            else if (MainTabControl.SelectedItem == AuthorsTab && _authorPage < GetTotalPages(_authorRows.Count))
            {
                _authorPage++;
                RenderAuthors();
            }
            else if (MainTabControl.SelectedItem == BooksTab && _bookPage < GetTotalPages(_bookRows.Count))
            {
                _bookPage++;
                RenderBooks();
            }
        }

        private void RenderVisitors()
        {
            var rows = SortVisitors(_visitorRows).ToList();
            int totalPages = GetTotalPages(rows.Count);
            _visitorPage = Math.Min(_visitorPage, totalPages);

            VisitorsGrid.ItemsSource = rows
                .Skip((_visitorPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            VisitorsPageText.Text = string.Format(LocalizationManager.Instance["Paging_PageOf"], _visitorPage, totalPages);
            VisitorsPrevButton.IsEnabled = _visitorPage > 1;
            VisitorsNextButton.IsEnabled = _visitorPage < totalPages;
            ApplySortGlyph(VisitorsGrid, _visitorSort, _visitorSortDirection);
        }

        private void RenderAuthors()
        {
            var rows = SortAuthors(_authorRows).ToList();
            int totalPages = GetTotalPages(rows.Count);
            _authorPage = Math.Min(_authorPage, totalPages);

            AuthorsGrid.ItemsSource = rows
                .Skip((_authorPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            AuthorsPageText.Text = string.Format(LocalizationManager.Instance["Paging_PageOf"], _authorPage, totalPages);
            AuthorsPrevButton.IsEnabled = _authorPage > 1;
            AuthorsNextButton.IsEnabled = _authorPage < totalPages;
            ApplySortGlyph(AuthorsGrid, _authorSort, _authorSortDirection);
        }

        private void RenderBooks()
        {
            var rows = SortBooks(_bookRows).ToList();
            int totalPages = GetTotalPages(rows.Count);
            _bookPage = Math.Min(_bookPage, totalPages);

            BooksGrid.ItemsSource = rows
                .Skip((_bookPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            BooksPageText.Text = string.Format(LocalizationManager.Instance["Paging_PageOf"], _bookPage, totalPages);
            BooksPrevButton.IsEnabled = _bookPage > 1;
            BooksNextButton.IsEnabled = _bookPage < totalPages;
            ApplySortGlyph(BooksGrid, _bookSort, _bookSortDirection);
        }

        private IEnumerable<VisitorDTO> SortVisitors(IEnumerable<VisitorDTO> visitors)
        {
            bool ascending = _visitorSortDirection == ListSortDirection.Ascending;

            return _visitorSort switch
            {
                "MembershipCardNumber" => ascending ? visitors.OrderBy(v => v.MembershipCardNumber) : visitors.OrderByDescending(v => v.MembershipCardNumber),
                "FirstName" => ascending ? visitors.OrderBy(v => v.FirstName) : visitors.OrderByDescending(v => v.FirstName),
                "LastName" => ascending ? visitors.OrderBy(v => v.LastName) : visitors.OrderByDescending(v => v.LastName),
                "MembershipYear" => ascending ? visitors.OrderBy(v => v.MembershipYear) : visitors.OrderByDescending(v => v.MembershipYear),
                "Status" => ascending ? visitors.OrderBy(v => v.Status) : visitors.OrderByDescending(v => v.Status),
                "AverageRating" => ascending ? visitors.OrderBy(v => v.AverageRating) : visitors.OrderByDescending(v => v.AverageRating),
                _ => visitors.OrderBy(v => v.Id),
            };
        }

        private IEnumerable<AuthorDTO> SortAuthors(IEnumerable<AuthorDTO> authors)
        {
            bool ascending = _authorSortDirection == ListSortDirection.Ascending;

            return _authorSort switch
            {
                "FirstName" => ascending ? authors.OrderBy(a => a.FirstName) : authors.OrderByDescending(a => a.FirstName),
                "LastName" => ascending ? authors.OrderBy(a => a.LastName) : authors.OrderByDescending(a => a.LastName),
                "Email" => ascending ? authors.OrderBy(a => a.Email) : authors.OrderByDescending(a => a.Email),
                "DateOfBirth" => ascending ? authors.OrderBy(a => a.DateOfBirth) : authors.OrderByDescending(a => a.DateOfBirth),
                "IdCardNumber" => ascending ? authors.OrderBy(a => a.IdCardNumber) : authors.OrderByDescending(a => a.IdCardNumber),
                _ => authors.OrderBy(a => a.Id),
            };
        }

        private IEnumerable<BookDTO> SortBooks(IEnumerable<BookDTO> books)
        {
            bool ascending = _bookSortDirection == ListSortDirection.Ascending;

            return _bookSort switch
            {
                "ISBN" => ascending ? books.OrderBy(b => b.ISBN) : books.OrderByDescending(b => b.ISBN),
                "Title" => ascending ? books.OrderBy(b => b.Title) : books.OrderByDescending(b => b.Title),
                "Price" => ascending ? books.OrderBy(b => b.Price) : books.OrderByDescending(b => b.Price),
                "YearPublished" => ascending ? books.OrderBy(b => b.YearPublished) : books.OrderByDescending(b => b.YearPublished),
                "Genre" => ascending ? books.OrderBy(b => b.Genre) : books.OrderByDescending(b => b.Genre),
                _ => books.OrderBy(b => b.Id),
            };
        }

        private static int GetTotalPages(int itemCount)
        {
            return Math.Max(1, (int)Math.Ceiling(itemCount / (double)PageSize));
        }

        private static void ApplySortGlyph(DataGrid grid, string sortMember, ListSortDirection direction)
        {
            foreach (DataGridColumn column in grid.Columns)
            {
                column.SortDirection = column.SortMemberPath == sortMember
                    ? direction
                    : null;
            }
        }

        // ===================== UPDATE 8.11 =====================

        private void Edit(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == VisitorsTab)
            {
                if (VisitorsGrid.SelectedItem is VisitorDTO dto)
                {
                    Visitor? visitor = _visitorService.GetByCardNumber(dto.MembershipCardNumber);
                    if (visitor == null)
                    {
                        MessageBox.Show(LocalizationManager.Instance["Visitor_NotFound"]);
                        return;
                    }

                    var dlg = new UpdateVisitor(visitor) { Owner = this };
                    if (dlg.ShowDialog() == true)
                        LoadVisitors();
                }
                else
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Visitor"]);
                }
            }
            else if (MainTabControl.SelectedItem == AuthorsTab)
            {
                if (AuthorsGrid.SelectedItem is AuthorDTO dto)
                {
                    var dlg = new UpdateAuthor(dto.Id) { Owner = this };
                    if (dlg.ShowDialog() == true)
                        LoadAuthors();
                }
                else
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Author"]);
                }
            }
            else if (MainTabControl.SelectedItem == BooksTab)
            {
                if (BooksGrid.SelectedItem is BookDTO dto)
                {
                    var dlg = new UpdateBook(dto.Id) { Owner = this };
                    if (dlg.ShowDialog() == true)
                        LoadBooks();
                }
                else
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Book"]);
                }
            }
        }


        // ===================== DELETE 8.12 =====================

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == VisitorsTab)
            {
                if (VisitorsGrid.SelectedItem is VisitorDTO dto)
                {
                    var dlg = new DeleteVisitor(dto.Id) { Owner = this };
                    if (dlg.ShowDialog() == true)
                        LoadVisitors();
                }
                else
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Visitor"]);
                }
            }
            else if (MainTabControl.SelectedItem == AuthorsTab)
            {
                if (AuthorsGrid.SelectedItem is AuthorDTO dto)
                {
                    var dlg = new DeleteAuthor(dto.Id) { Owner = this };
                    if (dlg.ShowDialog() == true)
                        LoadAuthors();
                }
                else
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Author"]);
                }
            }
            else if (MainTabControl.SelectedItem == BooksTab)
            {
                if (BooksGrid.SelectedItem is BookDTO dto)
                {
                    var dlg = new DeleteBook(dto.Id) { Owner = this };
                    if (dlg.ShowDialog() == true)
                        LoadBooks();
                }
                else
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Book"]);
                }
            }
        }

        // ===================== UI 8.6, 8.8 =====================

        // 8.6: File > Save
        private void Save(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(LocalizationManager.Instance["Save_ConfirmText"],
                LocalizationManager.Instance["Save_ConfirmTitle"],
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 8.8: Status bar - naziv aktivnog taba
        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (currentTabTextBlock == null) return;

            if (MainTabControl.SelectedItem == VisitorsTab)
                currentTabTextBlock.Text = $"👥 {LocalizationManager.Instance["Tab_Visitors"]}";
            else if (MainTabControl.SelectedItem == AuthorsTab)
                currentTabTextBlock.Text = $"✒ {LocalizationManager.Instance["Tab_Authors"]}";
            else if (MainTabControl.SelectedItem == BooksTab)
                currentTabTextBlock.Text = $"📚 {LocalizationManager.Instance["Tab_Books"]}";
        }

        // 8.8: Status bar - sat
        private void Timer_Tick(object? sender, EventArgs e)
        {
            dateTextBlock.Text = $"📅 {DateTime.Now:dd.MM.yyyy}";
            clockTextBlock.Text = $"🕒 {DateTime.Now:HH:mm:ss}";
        }

        // 8.6: Help > About
        private void OpenAbout(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                LocalizationManager.Instance["About_Text"],
                LocalizationManager.Instance["About_Title"],
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // funkcionalnosti 8.27 - 8.29
        private void Details(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == VisitorsTab)
            {
                if (VisitorsGrid.SelectedItem is not VisitorDTO visitor)
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Visitor_Period"]);
                    return;
                }

                var window = new AuthorsForVisitor(visitor.Id) { Owner = this };
                window.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == AuthorsTab)
            {
                if (AuthorsGrid.SelectedItem is not AuthorDTO author)
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_Author_Period"]);
                    return;
                }

                var window = new AuthorVisitorsWindow(author.Id) { Owner = this };
                window.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == BooksTab)
            {
                if (BooksGrid.SelectedItem is not BookDTO firstBook)
                {
                    MessageBox.Show(LocalizationManager.Instance["Select_FirstBook_Period"]);
                    return;
                }

                var dlg = new SelectSecondBookWindow(firstBook.Id) { Owner = this };
                dlg.ShowDialog();
            }
        }
        private void SwitchToSerbian(object sender, RoutedEventArgs e) =>
    LocalizationManager.Instance.SetLanguage("sr-Latn-RS");

        private void SwitchToEnglish(object sender, RoutedEventArgs e) =>
            LocalizationManager.Instance.SetLanguage("en-US");
    }
}