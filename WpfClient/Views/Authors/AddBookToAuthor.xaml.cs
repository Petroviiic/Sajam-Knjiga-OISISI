using Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfClient.DTO;

namespace WpfClient.Views.Authors
{
    /// <summary>
    /// Interaction logic for AddBookToAuthor.xaml
    /// </summary>
    public partial class AddBookToAuthor : Window
    {
        private readonly int _authorId;
        private readonly AuthorBookService _authorBookService;

        public AddBookToAuthor(int authorId,
                               BookService bookService,
                               AuthorBookService authorBookService)
        {
            InitializeComponent();

            _authorId = authorId;
            _authorBookService = authorBookService;

            var available = authorBookService
                .GetAvailableBooksForAuthor(authorId)
                .Select(b => new BookDTO(b))
                .ToList();

            BooksListBox.ItemsSource = available;

            ConfirmButton.IsEnabled = false;

            BooksListBox.SelectionChanged += (s, e) =>
            {
                ConfirmButton.IsEnabled =
                    BooksListBox.SelectedItem != null;
            };
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListBox.SelectedItem is not BookDTO selected)
                return;

            _authorBookService.AddAuthorToBook(selected.Id, _authorId);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

    }
}