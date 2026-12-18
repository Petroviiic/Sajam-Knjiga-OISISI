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

namespace WpfClient.Views.Books
{
    /// <summary>
    /// Interaction logic for BookComparisonWindow.xaml
    /// </summary>
    public partial class BookComparisonWindow : Window
    {
        private readonly VisitorService _visitorService;

        private readonly List<VisitorDTO> _wishlistRows;
        private readonly List<VisitorDTO> _purchaseRows;

        public BookComparisonWindow(int firstBookId, int secondBookId)
        {
            InitializeComponent();

            _visitorService = new VisitorService();

            _wishlistRows = _visitorService
                .GetVisitorsWithBothOnWishlist(firstBookId, secondBookId)
                .Select(v => new VisitorDTO(v))
                .ToList();

            _purchaseRows = _visitorService
                .GetVisitorsBoughtFirstNotSecond(firstBookId, secondBookId)
                .Select(v => new VisitorDTO(v))
                .ToList();

            WishlistGrid.ItemsSource = _wishlistRows;
            PurchaseGrid.ItemsSource = _purchaseRows;
        }

        private void WishlistSearch_Click(object sender, RoutedEventArgs e)
        {
            string q = WishlistSearchBox.Text.ToLower();

            WishlistGrid.ItemsSource = _wishlistRows.Where(v =>
                v.MembershipCardNumber.ToLower().Contains(q) ||
                v.FirstName.ToLower().Contains(q) ||
                v.LastName.ToLower().Contains(q) ||
                v.Status.ToString().ToLower().Contains(q));
        }

        private void PurchaseSearch_Click(object sender, RoutedEventArgs e)
        {
            string q = PurchaseSearchBox.Text.ToLower();

            PurchaseGrid.ItemsSource = _purchaseRows.Where(v =>
                v.MembershipCardNumber.ToLower().Contains(q) ||
                v.FirstName.ToLower().Contains(q) ||
                v.LastName.ToLower().Contains(q) ||
                v.Status.ToString().ToLower().Contains(q));
        }
    }
}
