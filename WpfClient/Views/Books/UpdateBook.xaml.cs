using Core.Models;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfClient.Views.Shared;
using WpfClient.Localization;

namespace WpfClient.Views.Books
{
    /// <summary>
    /// Interaction logic for UpdateBook.xaml
    /// </summary>
    public partial class UpdateBook : Window
    {
        private readonly BookService _bookService;
        private readonly AuthorService _authorService;
        private readonly AuthorBookService _authorBookService;
        private readonly PublisherService _publisherService;
        private Book? _book;
        private int _originalPublisherId;
        private Author? _selectedAuthor;
        private int? _selectedAuthorId;

        //private sealed class AuthorOption
        //{
        //    public int Id { get; init; }
        //    public string FullName { get; init; } = string.Empty;
        //}

        private sealed class PublisherOption
        {
            public int Id { get; init; }
            public string Name { get; init; } = string.Empty;
        }

        public UpdateBook(int bookId)
        {
            InitializeComponent();
            _bookService = new BookService();
            _authorService = new AuthorService();
            _authorBookService = new AuthorBookService();
            _publisherService = new PublisherService();
            ConfirmButton.IsEnabled = false;

            _book = _bookService.GetById(bookId);
            if (_book == null)
            {
                MessageBox.Show(
    LocalizationManager.Instance["Book_NotFound"],
    LocalizationManager.Instance["Error_Title"],
    MessageBoxButton.OK,
    MessageBoxImage.Error);
                Close();
                return;
            }

            _originalPublisherId = _book.PublisherId;
            LoadRelations();
            LoadBook();
            RefreshAuthorButtons();
            HookValidation();
            ValidateFields(this, new RoutedEventArgs());

            LocalizationManager.Instance.PropertyChanged += (_, __) =>
            {
                ValidateFields(this, new RoutedEventArgs());
            };
        }

        private void LoadRelations()
        {
            PublisherBox.ItemsSource = _publisherService.GetAll()
                .Select(p => new PublisherOption
                {
                    Id = p.Id,
                    Name = $"{p.Code} - {p.Name}"
                })
                .ToList();

            //AuthorsListBox.ItemsSource = _authorService.GetAll()
            //    .Select(a => new AuthorOption
            //    {
            //        Id = a.Id,
            //        FullName = $"{a.FirstName} {a.LastName}"
            //    })
            //    .ToList();
        }

        private void LoadBook()
        {
            if (_book == null) return;

            ISBNTextBox.Text = _book.ISBN;
            TitleTextBox.Text = _book.Title;
            GenreTextBox.Text = _book.Genre;
            YearPublishedTextBox.Text = _book.YearPublished.ToString();
            PriceTextBox.Text = _book.Price.ToString("F2", CultureInfo.InvariantCulture);
            PageNumberTextBox.Text = _book.PageNumber.ToString();
            PublisherBox.SelectedItem = PublisherBox.Items
                .Cast<PublisherOption>()
                .FirstOrDefault(p => p.Id == _book.PublisherId);

            // Izvor istine za trenutne autore knjige je AuthorBook tabela,
            // ne Book.AuthorIds — zato čitamo preko GetAuthorIdsForBook.
            var authorIds = _bookService.GetAuthorIdsForBook(_book.Id);

            if (authorIds.Any())
            {
                _selectedAuthorId = authorIds.First();
                _selectedAuthor = _authorService.GetById(_selectedAuthorId.Value);

                if (_selectedAuthor == null)
                {
                    _selectedAuthorId = null;
                    AuthorTextBox.Text = "";
                }
                else
                {
                    AuthorTextBox.Text = $"{_selectedAuthor.FirstName} {_selectedAuthor.LastName}";
                }
            }
            else
            {
                _selectedAuthor = null;
                _selectedAuthorId = null;
                AuthorTextBox.Text = "";
            }

            RefreshAuthorButtons();
        }

        private void RefreshAuthorButtons()
        {
            bool hasAuthor = _selectedAuthorId.HasValue;

            AddAuthorButton.IsEnabled = !hasAuthor;
            RemoveAuthorButton.IsEnabled = hasAuthor;
        }

        private void HookValidation()
        {
            ISBNTextBox.TextChanged += ValidateFields;
            TitleTextBox.TextChanged += ValidateFields;
            GenreTextBox.TextChanged += ValidateFields;
            YearPublishedTextBox.TextChanged += ValidateFields;
            PriceTextBox.TextChanged += ValidateFields;
            PageNumberTextBox.TextChanged += ValidateFields;
            PublisherBox.SelectionChanged += ValidateFields;
            //AuthorsListBox.SelectionChanged += ValidateFields;
            AuthorTextBox.TextChanged += ValidateFields;
        }

        private void ValidateFields(object sender, RoutedEventArgs e)
        {
            bool priceValid = double.TryParse(
                PriceTextBox.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double price) && price > 0;

            bool yearValid = int.TryParse(YearPublishedTextBox.Text, out int year)
                             && year >= 1000
                             && year <= DateTime.Now.Year;

            ConfirmButton.IsEnabled =
                !string.IsNullOrWhiteSpace(ISBNTextBox.Text) &&
                !string.IsNullOrWhiteSpace(TitleTextBox.Text) &&
                !string.IsNullOrWhiteSpace(GenreTextBox.Text) &&
                yearValid &&
                priceValid &&
                int.TryParse(PageNumberTextBox.Text, out int pageNumber) &&
                pageNumber > 0 &&
                PublisherBox.SelectedItem != null &&
                _selectedAuthorId != null;
        }

        private void ConfirmClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_book == null) return;

                double price = double.Parse(
                    PriceTextBox.Text.Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                var publisher = (PublisherOption)PublisherBox.SelectedItem;
                /*var authorIds = AuthorsListBox.SelectedItems
                    .Cast<AuthorOption>()
                    .Select(a => a.Id)
                    .ToList();
                */
                var authorIds = new List<int>();

                if (_selectedAuthorId.HasValue)
                    authorIds.Add(_selectedAuthorId.Value);

                _book.ISBN = ISBNTextBox.Text.Trim();
                _book.Title = TitleTextBox.Text.Trim();
                _book.Genre = GenreTextBox.Text.Trim();
                _book.YearPublished = int.Parse(YearPublishedTextBox.Text);
                _book.Price = price;
                _book.PageNumber = int.Parse(PageNumberTextBox.Text);
                _book.PublisherId = publisher.Id;
                // NAPOMENA: _book.AuthorIds se NAMERNO ne postavlja ovde.
                // AuthorIds je izveden podatak koji isključivo održava
                // AuthorBookService (preko RemoveAuthorFromBook/AddAuthorToBook
                // koje pozivamo ispod). Ako bismo ga i ovde ručno postavljali
                // i odmah zvali _bookService.Update(_book), dve strane koda bi
                // paralelno i u pogrešnom redosledu pisale isto polje, pa bi
                // stanje ostajalo nekonzistentno.

                _bookService.Update(_book);

                // 1) Ukloni SVE postojeće veze autor-knjiga za ovu knjigu
                //    (ovo interno ažurira i Book.AuthorIds preko AuthorBookService).
                _authorBookService.RemoveByBook(_book.Id);

                // 2) Dodaj veze koje treba da postoje nakon izmene.
                foreach (int authorId in authorIds)
                    _authorBookService.AddAuthorToBook(_book.Id, authorId);

                if (_originalPublisherId != publisher.Id)
                    _publisherService.RemoveBook(_originalPublisherId, _book.Id);

                _publisherService.AddBook(publisher.Id, _book.Id);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
    string.Format(LocalizationManager.Instance["Error_Generic"], ex.Message),
    LocalizationManager.Instance["Error_Title"],
    MessageBoxButton.OK,
    MessageBoxImage.Warning);
            }
        }
        private void AddAuthorClick(object sender, RoutedEventArgs e)
        {
            SelectAuthor dialog = new SelectAuthor();

            dialog.Owner = this;

            if (dialog.ShowDialog() != true)
                return;

            _selectedAuthor = dialog.SelectedAuthor;
            if (_selectedAuthor == null)
                return;

            _selectedAuthorId = _selectedAuthor.Id;

            AuthorTextBox.Text =
                $"{_selectedAuthor.FirstName} {_selectedAuthor.LastName}";

            RefreshAuthorButtons();

            ValidateFields(this, new RoutedEventArgs());
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void RemoveAuthorClick(object sender, RoutedEventArgs e)
        {
            var confirm = new ConfirmActionDialog(
                LocalizationManager.Instance["RemoveAuthor_Title"],
                LocalizationManager.Instance["RemoveAuthor_Message"])
            {
                Owner = this
            };

            if (confirm.ShowDialog() != true)
                return;

            _selectedAuthor = null;
            _selectedAuthorId = null;

            AuthorTextBox.Clear();

            RefreshAuthorButtons();

            ValidateFields(this, new RoutedEventArgs());
        }

    }
}