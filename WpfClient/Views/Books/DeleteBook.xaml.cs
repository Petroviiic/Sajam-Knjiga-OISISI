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

namespace WpfClient.Views.Books
{
    /// <summary>
    /// Interaction logic for DeleteBook.xaml
    /// </summary>
    public partial class DeleteBook : Window
    {
        private readonly BookService _bookService;
        private readonly int _bookId;

        public DeleteBook(int bookId)
        {
            InitializeComponent();
            _bookService = new BookService();
            _bookId = bookId;
        }

        private void YesClick(object sender, RoutedEventArgs e)
        {
            _bookService.Remove(_bookId);
            this.DialogResult = true;
            this.Close();
        }

        private void NoClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
