using Core.DAO;
using Core.Models;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Interaction logic for AddAuthor.xaml
    /// </summary>
    public partial class AddAuthor : Window
    {
        private readonly AuthorService _authorService;
        public AddAuthor()
        {
            InitializeComponent();
            _authorService = new AuthorService();
            ConfirmButton.IsEnabled = false;

            FirstNameBox.TextChanged += ValidateFields;
            LastNameBox.TextChanged += ValidateFields;
            IdCardBox.TextChanged += ValidateFields;
            EmailBox.TextChanged += ValidateFields;
            PhoneBox.TextChanged += ValidateFields;
            YearsOfExperienceBox.TextChanged += ValidateFields;
            StreetAndNumberBox.TextChanged += ValidateFields;
            CityBox.TextChanged += ValidateFields;
            CountryBox.TextChanged += ValidateFields;
            BirthDatePicker.SelectedDateChanged += (_, _) => ValidateFields(this, EventArgs.Empty);
        }

        private void ValidateFields(object sender, EventArgs e)
        {
            bool yearsValid = int.TryParse(YearsOfExperienceBox.Text, out int years) && years >= 0;

            ConfirmButton.IsEnabled =
                !string.IsNullOrWhiteSpace(FirstNameBox.Text) &&
                !string.IsNullOrWhiteSpace(LastNameBox.Text) &&
                !string.IsNullOrWhiteSpace(IdCardBox.Text) &&
                !string.IsNullOrWhiteSpace(EmailBox.Text) &&
                !string.IsNullOrWhiteSpace(PhoneBox.Text) &&
                !string.IsNullOrWhiteSpace(StreetAndNumberBox.Text) &&
                !string.IsNullOrWhiteSpace(CityBox.Text) &&
                !string.IsNullOrWhiteSpace(CountryBox.Text) &&
                BirthDatePicker.SelectedDate != null &&
                yearsValid;
        }

        private static Address ParseAddress(string streetAndNumberInput, string city, string country)
        {
            string streetAndNumber = streetAndNumberInput.Trim();
            var tokens = streetAndNumber.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int number = 0;
            string street = streetAndNumber;

            if (tokens.Length > 1 && int.TryParse(tokens.Last(), out int parsedNumber))
            {
                number = parsedNumber;
                street = string.Join(" ", tokens.Take(tokens.Length - 1));
            }

            return new Address
            {
                StreetName = street,
                Number = number,
                City = city.Trim(),
                Country = country.Trim()
            };
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Address address = ParseAddress(
                    StreetAndNumberBox.Text,
                    CityBox.Text,
                    CountryBox.Text);

                Author author = new Author
                {
                    FirstName = FirstNameBox.Text.Trim(),
                    LastName = LastNameBox.Text.Trim(),
                    IdCardNumber = IdCardBox.Text.Trim(),
                    Email = EmailBox.Text.Trim(),
                    DateOfBirth = BirthDatePicker.SelectedDate!.Value,
                    Phone = PhoneBox.Text.Trim(),
                    YearsOfExperience = int.Parse(YearsOfExperienceBox.Text),
                    Address = address
                };

                _authorService.Add(author);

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

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
