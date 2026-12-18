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
using WpfClient.Localization;

namespace WpfClient.Views.Books
{
    /// <summary>
    /// Interaction logic for AddBook.xaml
    /// </summary>
    public partial class AddBook : Window
    {
        private readonly BookService _bookService;
        private readonly AuthorService _authorService;
        private readonly AuthorBookService _authorBookService;
        private readonly PublisherService _publisherService;

        private sealed class AuthorOption
        {
            public int Id { get; init; }
            public string FullName { get; init; } = string.Empty;
        }

        private sealed class PublisherOption
        {
            public int Id { get; init; }
            public string Name { get; init; } = string.Empty;
        }

        public AddBook()
        {
            InitializeComponent();
            _bookService = new BookService();
            _authorService = new AuthorService();
            _authorBookService = new AuthorBookService();
            _publisherService = new PublisherService();
            ConfirmButton.IsEnabled = false;

            LoadRelations();

            ISBNBox.TextChanged += ValidateInput;
            TitleBox.TextChanged += ValidateInput;
            PriceBox.TextChanged += ValidateInput;
            YearBox.TextChanged += ValidateInput;
            GenreBox.TextChanged += ValidateInput;
            PageNumberBox.TextChanged += ValidateInput;
            PublisherBox.SelectionChanged += ValidateInput;
            AuthorsListBox.SelectionChanged += ValidateInput;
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

            AuthorsListBox.ItemsSource = _authorService.GetAll()
                .Select(a => new AuthorOption
                {
                    Id = a.Id,
                    FullName = $"{a.FirstName} {a.LastName}"
                })
                .ToList();
        }

        private void ValidateInput(object sender, EventArgs e)
        {
            bool priceValid = double.TryParse(
                PriceBox.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double price) && price > 0;

            bool yearValid = int.TryParse(YearBox.Text, out int year)
                             && year >= 1000
                             && year <= DateTime.Now.Year;

            bool pageNumberValid = int.TryParse(PageNumberBox.Text, out int pageNumber)
                                   && pageNumber > 0;

            ConfirmButton.IsEnabled = !string.IsNullOrWhiteSpace(ISBNBox.Text) &&
                                      !string.IsNullOrWhiteSpace(TitleBox.Text) &&
                                      !string.IsNullOrWhiteSpace(GenreBox.Text) &&
                                      priceValid &&
                                      yearValid &&
                                      pageNumberValid &&
                                      PublisherBox.SelectedItem != null &&
                                      AuthorsListBox.SelectedItems.Count > 0;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double price = double.Parse(
                    PriceBox.Text.Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                var publisher = (PublisherOption)PublisherBox.SelectedItem;
                var authorIds = AuthorsListBox.SelectedItems
                    .Cast<AuthorOption>()
                    .Select(a => a.Id)
                    .ToList();

                Book book = new Book
                {
                    ISBN = ISBNBox.Text.Trim(),
                    Title = TitleBox.Text.Trim(),
                    Price = price,
                    YearPublished = int.Parse(YearBox.Text),
                    Genre = GenreBox.Text.Trim(),
                    PageNumber = int.Parse(PageNumberBox.Text),
                    PublisherId = publisher.Id,
                    AuthorIds = authorIds
                };

                Book savedBook = _bookService.Add(book);

                foreach (int authorId in authorIds)
                    _authorBookService.AddAuthorToBook(savedBook.Id, authorId);

                _publisherService.AddBook(publisher.Id, savedBook.Id);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
    string.Format(LocalizationManager.Instance["Error_Generic"], ex.Message),
    "",
    MessageBoxButton.OK,
    MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
