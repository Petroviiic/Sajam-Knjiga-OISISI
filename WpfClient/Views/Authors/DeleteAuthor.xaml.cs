using Core.Services;
using Core.Models;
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

namespace WpfClient.Views.Authors
{
    /// <summary>
    /// Interaction logic for DeleteAuthor.xaml
    /// </summary>
    public partial class DeleteAuthor : Window
    {
        private readonly AuthorService _authorService;
        private readonly int _authorID;
        public DeleteAuthor(int authorId)
        {
            InitializeComponent(); 
            _authorService = new AuthorService();
            _authorID = authorId;
        }

        private void YesClick(object sender, RoutedEventArgs e)
        {
            _authorService.Remove(_authorID);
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
