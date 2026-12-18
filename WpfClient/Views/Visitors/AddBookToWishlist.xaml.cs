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

namespace WpfClient.Views.Visitors
{
    /// <summary>
    /// Interaction logic for AddBookToWishlist.xaml
    /// </summary>
    public partial class AddBookToWishlist : Window
    {
        private readonly int visitorId;
        private readonly WishlistService wishlistService;
        public AddBookToWishlist(int visitorId, BookService bookService, WishlistService wishlistService)
        {
            InitializeComponent();
            this.visitorId = visitorId;
            this.wishlistService = wishlistService;

            // Prikazujemo samo knjige koje nisu ni kupljene ni na listi zelja
            var available = wishlistService.GetAvailableBooksForWishlist(visitorId)
                .Select(b => new BookDTO(b))
                .ToList();

            BooksListBox.ItemsSource = available;
            ConfirmButton.IsEnabled = false;
            BooksListBox.SelectionChanged += (s, e) =>
                ConfirmButton.IsEnabled = BooksListBox.SelectedItem != null;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListBox.SelectedItem is not BookDTO selected) return;

            wishlistService.AddBookToWishlist(visitorId, selected.Id);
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
