using Core.Models;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WpfClient.Localization;

namespace WpfClient.Views.Publishers
{
    public partial class UpdatePublisher : Window
    {
        private readonly PublisherService _publisherService;
        private readonly Publisher _publisher;

        public UpdatePublisher(int publisherId)
        {
            InitializeComponent();
            _publisherService = new PublisherService();

            Publisher? publisher = _publisherService.GetById(publisherId);
            if (publisher == null)
            {
                MessageBox.Show(
    LocalizationManager.Instance["Publisher_NotFound"],
    LocalizationManager.Instance["Error_Title"],
    MessageBoxButton.OK,
    MessageBoxImage.Error);
                Close();
                _publisher = new Publisher();
                return;
            }

            _publisher = publisher;
            LoadPublisher();

            CodeBox.TextChanged += (_, _) => ValidateFields();
            NameBox.TextChanged += (_, _) => ValidateFields();
            ValidateFields();
        }

        private void LoadPublisher()
        {
            CodeBox.Text = _publisher.Code;
            NameBox.Text = _publisher.Name;
            ChiefEditorBox.Text = _publisher.ChiefEditorId.ToString();
            AuthorIdsBox.Text = string.Join(",", _publisher.AuthorIds);
            BookIdsBox.Text = string.Join(",", _publisher.PublishedBookIds);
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
                _publisher.Code = CodeBox.Text.Trim();
                _publisher.Name = NameBox.Text.Trim();
                _publisher.ChiefEditorId = ParseOptionalInt(ChiefEditorBox.Text);
                _publisher.AuthorIds = ParseIntList(AuthorIdsBox.Text);
                _publisher.PublishedBookIds = ParseIntList(BookIdsBox.Text);

                _publisherService.UpdatePublisher(_publisher);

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
