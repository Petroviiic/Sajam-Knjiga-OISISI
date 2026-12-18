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
    /// Interaction logic for PublisherAuthorsWindow.xaml
    /// </summary>
    public partial class PublisherAuthorsWindow : Window
    {
        private readonly AuthorService authorService;

        private readonly List<AuthorDTO> rows;

        public PublisherAuthorsWindow(int publisherId)
        {
            InitializeComponent();

            authorService = new AuthorService();

            rows = authorService
                .GetAuthorsForPublisher(publisherId)
                .Select(a => new AuthorDTO(a))
                .ToList();

            AuthorsGrid.ItemsSource = rows;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string q = SearchBox.Text.ToLower();

            AuthorsGrid.ItemsSource = rows.Where(a =>
                a.FirstName.ToLower().Contains(q) ||
                a.LastName.ToLower().Contains(q) ||
                a.Email.ToLower().Contains(q) ||
                a.Address.ToLower().Contains(q) );
        }
    }
}
