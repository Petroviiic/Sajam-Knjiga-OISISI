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
    /// Interaction logic for AuthorVisitorsWindow.xaml
    /// </summary>
    public partial class AuthorVisitorsWindow : Window
    {
        private readonly VisitorService _visitorService;

        private List<VisitorDTO> _rows;

        public AuthorVisitorsWindow(int authorId)
        {
            InitializeComponent();

            _visitorService = new VisitorService();

            _rows = _visitorService
                .GetVisitorsWithAuthorOnWishlist(authorId)
                .Select(v => new VisitorDTO(v))
                .ToList();

            VisitorsGrid.ItemsSource = _rows;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string q = SearchBox.Text.ToLower();

            VisitorsGrid.ItemsSource = _rows.Where(v =>
                v.FirstName.ToLower().Contains(q) ||
                v.LastName.ToLower().Contains(q) ||
                v.MembershipCardNumber.ToLower().Contains(q) ||
                v.Status.ToString().ToLower().Contains(q) ||
                v.Address.ToLower().Contains(q));
        }
    }
}
