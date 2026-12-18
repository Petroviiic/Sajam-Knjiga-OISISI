using Core.Models;
using Core.Services;
using System.Windows;

namespace WpfClient.Views.Books
{
    public partial class SelectAuthor : Window
    {
        private readonly AuthorService _authorService;

        public Author? SelectedAuthor { get; private set; }

        public SelectAuthor()
        {
            InitializeComponent();

            _authorService = new AuthorService();

            AuthorsListBox.ItemsSource = _authorService
                .GetAll()
                .Select(a => new
                {
                    Author = a,
                    FullName = $"{a.FirstName} {a.LastName}"
                });

            ConfirmButton.IsEnabled = false;

            AuthorsListBox.SelectionChanged += (_, __) =>
            {
                ConfirmButton.IsEnabled =
                    AuthorsListBox.SelectedItem != null;
            };
        }

        private void ConfirmClick(object sender, RoutedEventArgs e)
        {
            if (AuthorsListBox.SelectedItem == null)
                return;

            dynamic item = AuthorsListBox.SelectedItem;

            SelectedAuthor = item.Author;

            DialogResult = true;
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}