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
using WpfClient.DTO;
using WpfClient.Views.Shared;

namespace WpfClient.Views.Authors
{
    /// <summary>
    /// Interaction logic for UpdateAuthor.xaml
    /// </summary>
    public partial class UpdateAuthor : Window
    {
        private readonly AuthorService _authorService;
        private Author _author = new();
        private readonly BookService _bookService;
        private readonly AuthorBookService _authorBookService;

        public UpdateAuthor(int authorId)
        {
            InitializeComponent();
            _authorService = new AuthorService();
            _bookService = new BookService();
            _authorBookService = new AuthorBookService();
            ConfirmButton.IsEnabled = false;

            Author? author = _authorService.GetById(authorId);
            if (author == null)
            {
                MessageBox.Show(
                    Localization.LocalizationManager.Instance["Author_NotFound"],
                    Localization.LocalizationManager.Instance["Error_Title"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Close();
                return;
            }

            _author = author;

            LoadAuthor();
            HookValidation();
            ValidateFields(this, new RoutedEventArgs());
        }

        private void CheckTab(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not TabControl) return;
            if (e.AddedItems.Count == 0) return;

            var selectedTab = e.AddedItems[0] as TabItem;

            if (selectedTab == Books)
            {
                LoadBooks();
            }
        }

        private void LoadBooks()
        {
            try
            {
                var authorBooks = _authorBookService.GetByAuthorId(_author.Id);

                var dtos = authorBooks
                    .Select(ab => _bookService.GetById(ab.BookId))
                    .Where(b => b != null)
                    .Select(b => new BookDTO(b!))
                    .ToList();

                booksGrid.ItemsSource = dtos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(
                    Localization.LocalizationManager.Instance["Error_Generic"],
                    ex.Message));
            }
        }

        private void LoadAuthor()
        {
            IdCardNumberTextBox.Text = _author.IdCardNumber;
            FirstNameTextBox.Text = _author.FirstName;
            LastNameTextBox.Text = _author.LastName;
            DateOfBirthPicker.SelectedDate = _author.DateOfBirth;
            PhoneTextBox.Text = _author.Phone;
            EmailTextBox.Text = _author.Email;
            YearsOfExperienceTextBox.Text = _author.YearsOfExperience.ToString();
            AddressTextBox.Text = _author.Address?.FullAddress ?? "";
        }

        private void HookValidation()
        {
            FirstNameTextBox.TextChanged += ValidateFields;
            LastNameTextBox.TextChanged += ValidateFields;
            IdCardNumberTextBox.TextChanged += ValidateFields;
            PhoneTextBox.TextChanged += ValidateFields;
            EmailTextBox.TextChanged += ValidateFields;
            YearsOfExperienceTextBox.TextChanged += ValidateFields;
            DateOfBirthPicker.SelectedDateChanged += (_, _) => ValidateFields(this, new RoutedEventArgs());
            AddressTextBox.TextChanged += ValidateFields;
        }

        private void ValidateFields(object sender, RoutedEventArgs e)
        {
            bool yearsValid = int.TryParse(YearsOfExperienceTextBox.Text, out int years)
                              && years >= 0;

            ConfirmButton.IsEnabled =
                !string.IsNullOrWhiteSpace(FirstNameTextBox.Text) &&
                !string.IsNullOrWhiteSpace(LastNameTextBox.Text) &&
                !string.IsNullOrWhiteSpace(EmailTextBox.Text) &&
                !string.IsNullOrWhiteSpace(IdCardNumberTextBox.Text) &&
                !string.IsNullOrWhiteSpace(PhoneTextBox.Text) &&
                !string.IsNullOrWhiteSpace(AddressTextBox.Text) &&
                DateOfBirthPicker.SelectedDate != null &&
                yearsValid;
        }

        private Address ParseAddress(string input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return new Address { StreetName = "", Number = 0, City = "", Country = "" };

                var parts = input.Split(',');
                string streetPart = parts[0].Trim();
                string city = parts.Length > 1 ? parts[1].Trim() : "";

                var tokens = streetPart.Split(' ');
                int number = 0;
                string streetName = streetPart;

                if (tokens.Length > 1 && int.TryParse(tokens.Last(), out int parsed))
                {
                    number = parsed;
                    streetName = string.Join(" ", tokens, 0, tokens.Length - 1);
                }

                return new Address
                {
                    // Cuva postojeci Id ako adresa vec postoji
                    Id = _author.Address?.Id ?? 0,
                    StreetName = streetName,
                    Number = number,
                    City = city,
                    Country = _author.Address?.Country ?? ""
                };
            }
            catch
            {
                // Nikad ne vracamo null - vracamo postojecu adresu ili prazan objekat
                return _author.Address ?? new Address();
            }
        }

        private void ConfirmClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _author.IdCardNumber = IdCardNumberTextBox.Text.Trim();
                _author.FirstName = FirstNameTextBox.Text.Trim();
                _author.LastName = LastNameTextBox.Text.Trim();
                _author.DateOfBirth = DateOfBirthPicker.SelectedDate!.Value;
                _author.Phone = PhoneTextBox.Text.Trim();
                _author.Email = EmailTextBox.Text.Trim();
                _author.YearsOfExperience = int.TryParse(YearsOfExperienceTextBox.Text, out int years) ? years : 0;
                _author.Address = ParseAddress(AddressTextBox.Text);

                _authorService.Update(_author);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    Localization.LocalizationManager.Instance["Error_Title"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddBookToAuthor(
                _author.Id,
                _bookService,
                _authorBookService)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                LoadBooks();
            }
        }

        private void RemoveBook_Click(object sender, RoutedEventArgs e)
        {
            if (booksGrid.SelectedItem is not BookDTO selected)
            {
                MessageBox.Show(Localization.LocalizationManager.Instance["Select_Book_Remove"]);
                return;
            }

            var confirm = new ConfirmActionDialog(
    Localization.LocalizationManager.Instance["RemoveBookFromAuthor_Title"],
    Localization.LocalizationManager.Instance["RemoveBookFromAuthor_Message"])
            {
                Owner = this
            };

            if (confirm.ShowDialog() != true)
                return;

            _authorBookService.RemoveAuthorFromBook(selected.Id, _author.Id);

            LoadBooks();
        }
    }
}
