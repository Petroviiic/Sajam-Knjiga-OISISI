using Core.Models;
using Core.Models.Enums;
using Core.Services;
using System.Windows;
using System.Windows.Controls;
using WpfClient.DTO;
using WpfClient.Localization;
using WpfClient.Views.Shared;
using WpfClient.Localization;

namespace WpfClient.Views.Visitors
{
    /// <summary>
    /// Interaction logic for UpdateVisitor.xaml
    /// </summary>
    public partial class UpdateVisitor : Window
    {
        private readonly VisitorService _visitorService;
        private readonly BookService _bookService;
        private readonly VisitorBookService _visitorBookService;
        private Visitor _visitor;

        public UpdateVisitor(Visitor visitor)
        {
            InitializeComponent();

            _visitorService = new VisitorService();
            _bookService = new BookService();
            _visitorBookService = new VisitorBookService();
            _visitor = visitor;

            StatusComboBox.ItemsSource =
                Enum.GetValues(typeof(VisitorStatus));

            LoadVisitor();
        }

        private void LoadVisitor()
        {
            MembershipCardNumberTextBox.Text = _visitor.MembershipCardNumber;
            FirstNameTextBox.Text = _visitor.FirstName;
            LastNameTextBox.Text = _visitor.LastName;
            DateOfBirthPicker.SelectedDate = _visitor.DateOfBirth;
            PhoneNumberTextBox.Text = _visitor.Phone;
            EmailTextBox.Text = _visitor.Email;
            AddressTextBox.Text = _visitor.Address?.ToString() ?? "";
            MembershipYearTextBox.Text = _visitor.MembershipYear.ToString();
            StatusComboBox.SelectedItem = _visitor.Status;

            HookValidation();
            ValidateFields(this, new RoutedEventArgs());
        }

        private void HookValidation()
        {
            ConfirmButton.IsEnabled = false;

            MembershipCardNumberTextBox.TextChanged += ValidateFields;
            FirstNameTextBox.TextChanged += ValidateFields;
            LastNameTextBox.TextChanged += ValidateFields;
            DateOfBirthPicker.SelectedDateChanged += (_, _) => ValidateFields(this, new RoutedEventArgs());
            AddressTextBox.TextChanged += ValidateFields;
            EmailTextBox.TextChanged += ValidateFields;
            PhoneNumberTextBox.TextChanged += ValidateFields;
            MembershipYearTextBox.TextChanged += ValidateFields;
            StatusComboBox.SelectionChanged += ValidateFields;
        }

        private void ValidateFields(object sender, RoutedEventArgs e)
        {
            bool membershipYearValid = int.TryParse(MembershipYearTextBox.Text, out int membershipYear)
                                       && membershipYear > 0;

            ConfirmButton.IsEnabled =
                 !string.IsNullOrWhiteSpace(MembershipCardNumberTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(FirstNameTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(LastNameTextBox.Text) &&
                 DateOfBirthPicker.SelectedDate != null &&
                 !string.IsNullOrWhiteSpace(AddressTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(EmailTextBox.Text) &&
                 !string.IsNullOrWhiteSpace(PhoneNumberTextBox.Text) &&
                 StatusComboBox.SelectedItem != null &&
                 membershipYearValid;
        }

        // ======================= INFO TAB =======================
        // koristiš već postojeći Address objekat
        private void UpdateAddress(string input)
        {
            if (_visitor.Address == null)
                _visitor.Address = new Address();

            // Koristimo FullAddress setter koji parsira "Ulica Broj, Grad"
            _visitor.Address.FullAddress = input;
        }

        private void ConfirmClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _visitor.FirstName = FirstNameTextBox.Text.Trim();
                _visitor.LastName = LastNameTextBox.Text.Trim();
                _visitor.MembershipCardNumber = MembershipCardNumberTextBox.Text.Trim();
                _visitor.DateOfBirth = DateOfBirthPicker.SelectedDate!.Value;
                _visitor.Phone = PhoneNumberTextBox.Text.Trim();
                _visitor.Email = EmailTextBox.Text.Trim();
                _visitor.Status = (VisitorStatus)StatusComboBox.SelectedItem;
                _visitor.MembershipYear = int.Parse(MembershipYearTextBox.Text);

                UpdateAddress(AddressTextBox.Text);

                _visitorService.UpdateVisitor(_visitor);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        //===================== TAB SWITCH =====================
        private void CheckTab(object sender, SelectionChangedEventArgs e)
        {
            // Ignorisemo SelectionChanged evente od child kontrola (npr. ComboBox)
            if (sender is not TabControl) return;
            if (e.AddedItems == null || e.AddedItems.Count == 0) return;

            var selectedTab = e.AddedItems[0] as TabItem;
            if (selectedTab == null) return;

            // Ucitaj kupovine kada se otvori tab 8.13
            if (selectedTab == Purchased)
            {
                LoadPurchases();
            }
            else if(selectedTab == Wishlist)
            {
                LoadWishlist();
            }
        }

        // ====================== 8.13: Prikaz kupljenih knjiga =====================
        private void LoadPurchases()
        {
            try
            {
                var fresh = _visitorService.GetById(_visitor.Id);
                if (fresh != null) _visitor = fresh;

                var purchases = _visitor.Purchases ?? new List<Purchase>();

                var purchaseDTOs = purchases
                    .Select(p => new PurchaseDTO(p, _bookService))
                    .ToList();

                purchasesGrid.ItemsSource = purchaseDTOs;

                // prosecna ocena  ukupna potrosnja
                if (purchaseDTOs.Count > 0)
                {
                    double averageRating = purchaseDTOs.Average(p => p.Rating);
                    double totalSpent = purchaseDTOs.Sum(p => p.Price);
                    AverageRatingText.Text =
     $"{LocalizationManager.Instance["Purchase_AvgRating"]}: {averageRating:F1}";

                    TotalSpentText.Text =
                        $"{LocalizationManager.Instance["Purchase_TotalSpent"]}: {totalSpent:F0} RSD";
                }
                else
                {
                    AverageRatingText.Text =
    $"{LocalizationManager.Instance["Purchase_AvgRating"]}: {LocalizationManager.Instance["Common_None"]}";

                    TotalSpentText.Text =
                        $"{LocalizationManager.Instance["Purchase_TotalSpent"]}: 0 RSD";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju kupovina: {ex.Message}");
            }
        }

        // ====================== 8.14 Ponistavanje kupovine =====================
        private void CancelPurchase_Click(object sender, RoutedEventArgs e)
        {
            if (purchasesGrid.SelectedItem is not PurchaseDTO selected)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Purchase"]);
                return;
            }

            var confirm = new ConfirmActionDialog(
                LocalizationManager.Instance["Purchase_Cancel_Title"],
                LocalizationManager.Instance["Purchase_Cancel_Text"])
            {
                Owner = this
            };

            if (confirm.ShowDialog() != true) return;

            try
            {
                bool ok = _visitorService.CancelPurchase(selected.PurchaseId, _visitor.Id);
                if (!ok)
                {
                    MessageBox.Show(LocalizationManager.Instance["Purchase_Cancel_Error"]);
                    return;
                }

                LoadPurchases();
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

        // ======================== 8.15 Prikaz liste zelja ===============================
        private void LoadWishlist()
        {
            try
            {
                var wishlistEntries = _visitorBookService.GetByVisitorId(_visitor.Id);

                var dtos = wishlistEntries
                    .Select(vb => _bookService.GetById(vb.BookId))
                    .Where(b => b != null)
                    .Select(b => new BookDTO(b!))
                    .ToList();

                wishlistGrid.ItemsSource = dtos;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}");
            }
        }

        // ==================== 8.16 Dodavanje knjiga na listu zelja ==========================
        private void AddToWishlist_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddBookToWishlist(_visitor.Id, _bookService, _visitorBookService)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                LoadWishlist();
            }
        }

        // ===================== 8.17 Uklanjanje knjige sa liste zelja ===========================
        private void RemoveFromWishlist_Click(object sender, RoutedEventArgs e)
        {
            if (wishlistGrid.SelectedItem is not BookDTO selected)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Book_To_Remove"]);
                return;
            }

            var confirm = new ConfirmActionDialog(
    LocalizationManager.Instance["Wishlist_Remove_Title"],
    LocalizationManager.Instance["Wishlist_Remove_Text"])
            {
                Owner = this
            };

            if (confirm.ShowDialog() != true) return;

            _visitorBookService.RemoveBookFromWishlist(_visitor.Id, selected.Id);
            LoadWishlist();
        }

        // ======================= 8.18 Upis kupovine =============================
        private void RecordPurchase_Click(object sender, RoutedEventArgs e)
        {
            if (wishlistGrid.SelectedItem is not BookDTO selected)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Book_For_Purchase"]);
                return;
            }

            var book = _bookService.GetById(selected.Id);
            if (book == null) return;

            var dialog = new RecordPurchase(_visitor.Id, book, _visitorService, _visitorBookService)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                LoadWishlist();
                // Ako je korisnik na Kupljene tabu, osvezi i njega
                LoadPurchases();
            }
        }
    }
}
