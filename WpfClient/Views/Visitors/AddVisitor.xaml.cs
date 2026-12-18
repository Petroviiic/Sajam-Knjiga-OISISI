using Core.DAO;
using Core.Models;
using Core.Models.Enums;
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
    /// Interaction logic for AddVisitor.xaml
    /// </summary>
    public partial class AddVisitor : Window
    {
        private readonly VisitorService _visitorService;

        public AddVisitor()
        {
            InitializeComponent();
            _visitorService = new VisitorService();

            ConfirmButton.IsEnabled = false;
            MembershipYearBox.Text = DateTime.Now.Year.ToString();

            FirstNameBox.TextChanged += ValidateFields;
            LastNameBox.TextChanged += ValidateFields;
            CardNumberBox.TextChanged += ValidateFields;
            AddressBox.TextChanged += ValidateFields;
            PhoneBox.TextChanged += ValidateFields;
            EmailBox.TextChanged += ValidateFields;
            MembershipYearBox.TextChanged += ValidateFields;
            BirthDatePicker.SelectedDateChanged += (_, _) => ValidateFields(this, new RoutedEventArgs());
            StatusBox.SelectionChanged += ValidateFields;
        }

        private void ValidateFields(object sender, RoutedEventArgs e)
        {
            bool membershipYearValid = int.TryParse(MembershipYearBox.Text, out int membershipYear)
                                       && membershipYear > 0;

            ConfirmButton.IsEnabled =
                !string.IsNullOrWhiteSpace(FirstNameBox.Text) &&
                !string.IsNullOrWhiteSpace(LastNameBox.Text) &&
                !string.IsNullOrWhiteSpace(CardNumberBox.Text) &&
                !string.IsNullOrWhiteSpace(AddressBox.Text) &&
                !string.IsNullOrWhiteSpace(PhoneBox.Text) &&
                !string.IsNullOrWhiteSpace(EmailBox.Text) &&
                BirthDatePicker.SelectedDate != null &&
                StatusBox.SelectedItem != null &&
                membershipYearValid;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // ===== ADDRESS PARSE =====
                string[] addressParts = AddressBox.Text.Split(',');
                string streetAndNumber = addressParts[0].Trim();
                string city = addressParts.Length > 1 ? addressParts[1].Trim() : "";

                var tokens = streetAndNumber.Split(' ');
                int number = 0;
                string street = streetAndNumber;

                if (tokens.Length > 1 &&
                    int.TryParse(tokens.Last(), out int result))
                {
                    number = result;
                    street = string.Join(" ", tokens.Take(tokens.Length - 1));
                }

                Address address = new Address
                {
                    StreetName = street,
                    Number = number,
                    City = city,
                    Country = "Srbija"
                };

                Visitor visitor = new Visitor
                {
                    FirstName = FirstNameBox.Text,
                    LastName = LastNameBox.Text,
                    DateOfBirth = BirthDatePicker.SelectedDate!.Value,
                    Phone = PhoneBox.Text,
                    Email = EmailBox.Text,
                    MembershipCardNumber = CardNumberBox.Text,
                    MembershipYear = int.Parse(MembershipYearBox.Text),
                    Address = address,
                    AverageRating = 0,
                    Status = Enum.Parse<VisitorStatus>(
                        ((ComboBoxItem)StatusBox.SelectedItem).Content.ToString() ?? nameof(VisitorStatus.Regular))
                };

                _visitorService.AddVisitor(visitor);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
