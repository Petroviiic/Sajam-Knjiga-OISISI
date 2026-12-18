using Core.Models;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WpfClient.Localization;

namespace WpfClient.Views.Publishers
{
    public partial class AddPublisher : Window
    {
        private readonly PublisherService _publisherService;

        public AddPublisher()
        {
            InitializeComponent();
            _publisherService = new PublisherService();
            ConfirmButton.IsEnabled = false;

            CodeBox.TextChanged += (_, _) => ValidateFields();
            NameBox.TextChanged += (_, _) => ValidateFields();
        }

        private void ValidateFields()
        {
            ConfirmButton.IsEnabled =
                !string.IsNullOrWhiteSpace(CodeBox.Text) &&
                !string.IsNullOrWhiteSpace(NameBox.Text);
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _publisherService.AddPublisher(ReadPublisher());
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

        private Publisher ReadPublisher()
        {
            return new Publisher
            {
                Code = CodeBox.Text.Trim(),
                Name = NameBox.Text.Trim(),
                ChiefEditorId = ParseOptionalInt(ChiefEditorBox.Text),
                AuthorIds = ParseIntList(AuthorIdsBox.Text),
                PublishedBookIds = ParseIntList(BookIdsBox.Text)
            };
        }

        private static int ParseOptionalInt(string input)
        {
            return int.TryParse(input, out int value) ? value : 0;
        }

        private static List<int> ParseIntList(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return new List<int>();

            return input
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(int.Parse)
                .ToList();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
