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

namespace WpfClient.Views.Publishers
{
    /// <summary>
    /// Interaction logic for PublisherBooksWindow.xaml
    /// </summary>
    public partial class PublisherBooksWindow : Window
    {
        private readonly PublisherService publisherService;

        private readonly List<BookDTO> rows;

        public PublisherBooksWindow(int publisherId)
        {
            InitializeComponent();

            publisherService = new PublisherService();

            rows = publisherService
                .GetBooksForPublisher(publisherId)
                .Select(book => new BookDTO(book))
                .ToList();

            BooksGrid.ItemsSource = rows;
        }
    }
}
