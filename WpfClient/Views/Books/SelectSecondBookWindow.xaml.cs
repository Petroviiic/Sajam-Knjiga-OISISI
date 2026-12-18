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
using WpfClient.Localization;

namespace WpfClient.Views.Books
{
    /// <summary>
    /// Interaction logic for SelectSecondBookWindow.xaml
    /// </summary>
    public partial class SelectSecondBookWindow : Window
    {
        private readonly int _firstBookId;
        private readonly BookService _bookService;

        public SelectSecondBookWindow(int firstBookId)
        {
            InitializeComponent();

            _firstBookId = firstBookId;
            _bookService = new BookService();

            BooksGrid.ItemsSource = _bookService
                .GetAll()
                .Where(b => b.Id != _firstBookId)
                .Select(b => new BookDTO(b))
                .ToList();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not BookDTO secondBook)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_SecondBook"]);
                return;
            }

            var window = new BookComparisonWindow(_firstBookId, secondBook.Id)
            {
                Owner = Owner
            };

            Close();
            window.ShowDialog();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
