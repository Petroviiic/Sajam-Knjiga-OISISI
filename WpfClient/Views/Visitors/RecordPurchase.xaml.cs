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
using WpfClient.Localization;

namespace WpfClient.Views.Visitors
{
    /// <summary>
    /// Interaction logic for RecordPurchase.xaml
    /// </summary>
    public partial class RecordPurchase : Window
    {
        private readonly int _visitorId;
        private readonly Book _book;
        private readonly VisitorService _visitorService;
        private readonly VisitorBookService _visitorBookService;

        public RecordPurchase(int visitorId, Book book,
            VisitorService visitorService, VisitorBookService visitorBookService)
        {
            InitializeComponent();
            _visitorId = visitorId;
            _book = book;
            _visitorService = visitorService;
            _visitorBookService = visitorBookService;

            // ISBN i naziv su readonly - programski upisani, ne mogu se menjati §8.18
            ISBNTextBox.Text = book.ISBN;
            TitleTextBox.Text = book.Title;

            PurchaseDatePicker.SelectedDate = DateTime.Today;
            ConfirmButton.IsEnabled = false;

            RatingBox.TextChanged += ValidateFields;
            PurchaseDatePicker.SelectedDateChanged += (_, _) => ValidateFields(this, new RoutedEventArgs());
            CommentBox.TextChanged += ValidateFields;
        }

        private void ValidateFields(object sender, RoutedEventArgs e)
        {
            bool ratingValid = int.TryParse(RatingBox.Text, out int r) && r >= 1 && r <= 5;
            ConfirmButton.IsEnabled = ratingValid && PurchaseDatePicker.SelectedDate != null;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int rating = int.Parse(RatingBox.Text);
                string comment = CommentBox.Text?.Trim() ?? "";
                DateTime purchaseDate = PurchaseDatePicker.SelectedDate!.Value;

                // Dodaj kupovinu
                bool ok = _visitorService.AddPurchase(_visitorId, _book.Id, rating, comment, purchaseDate);
                if (!ok)
                {
                    MessageBox.Show(LocalizationManager.Instance["Purchase_SaveError"]);
                    return;
                }

                // Ukloni sa liste zelja 8.18
                _visitorBookService.RemoveBookFromWishlist(_visitorId, _book.Id);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
     string.Format(LocalizationManager.Instance["Error_Generic"], ex.Message),
     LocalizationManager.Instance["Error_Title"],
     MessageBoxButton.OK,
     MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
