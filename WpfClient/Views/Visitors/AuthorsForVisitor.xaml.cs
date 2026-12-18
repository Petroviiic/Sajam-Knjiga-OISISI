using Core.Models;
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

namespace WpfClient.Views.Visitors
{
    /// <summary>
    /// Interaction logic for AuthorsForVisitor.xaml
    /// </summary>
    public partial class AuthorsForVisitor : Window
    {
        private readonly AuthorService _authorService;
        private List<Author> _authors;
        private readonly int _visitorId;
        public AuthorsForVisitor(int visitorId)
        {
            InitializeComponent();
            _authorService = new AuthorService();
            _visitorId = visitorId;

            _authors = _authorService.GetAuthorsOnVisitorWishlist(visitorId);

            AuthorsGrid.ItemsSource = _authors;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var query = SearchBox.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                AuthorsGrid.ItemsSource = _authors;
            }
            else
            {
                var parts = query.Split(',', StringSplitOptions.TrimEntries);

                if (parts.Length == 1)
                {
                    AuthorsGrid.ItemsSource = _authors
                        .Where(a => a.LastName.ToLower().Contains(parts[0]))
                        .ToList();
                }
                else
                {
                    AuthorsGrid.ItemsSource = _authors
                        .Where(a =>
                            a.LastName.ToLower().Contains(parts[0]) &&
                            a.FirstName.ToLower().Contains(parts[1]))
                        .ToList();
                }
            }
        }
    }
}
