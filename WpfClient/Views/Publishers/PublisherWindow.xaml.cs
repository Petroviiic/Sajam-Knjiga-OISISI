using Core.Models;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfClient.DTO;
using WpfClient.Localization;

namespace WpfClient.Views.Publishers
{
    public partial class PublisherWindow : Window
    {
        private PublisherService _publisherService = new PublisherService();

        public PublisherWindow()
        {
            InitializeComponent();
            LoadPublishers();
        }

        private void LoadPublishers()
        {
            _publisherService = new PublisherService();
            PublishersGrid.ItemsSource = _publisherService.GetAll()
                .Select(p => new PublisherRow(
                    p,
                    GetChiefEditorDisplay(p.ChiefEditorId),
                    GetAuthorNames(p.AuthorIds),
                    GetBookTitles(p.PublishedBookIds)))
                .ToList();
        }

        private string GetChiefEditorDisplay(int chiefEditorId)
        {
            if (chiefEditorId == 0)
                return LocalizationManager.Instance["Common_None"];

            Author? author = _publisherService.GetAuthorById(chiefEditorId);
            return author == null
                ? chiefEditorId.ToString()
                : $"{author.FirstName} {author.LastName} ({chiefEditorId})";
        }

        private List<string> GetAuthorNames(IEnumerable<int> authorIds)
        {
            return authorIds
                .Select(id => _publisherService.GetAuthorById(id))
                .Where(author => author != null)
                .Cast<Author>()
                .Select(author => $"{author.FirstName} {author.LastName}")
                .ToList();
        }

        private List<string> GetBookTitles(IEnumerable<int> bookIds)
        {
            return bookIds
                .Select(id => _publisherService.GetBookById(id))
                .Where(book => book != null)
                .Cast<Book>()
                .Select(book => book.Title)
                .ToList();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddPublisher
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                LoadPublishers();
                SelectLastPublisher();
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (PublishersGrid.SelectedItem is not PublisherRow selected)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Publisher"]);
                return;
            }

            var dialog = new UpdatePublisher(selected.Id)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true)
            {
                LoadPublishers();
                SelectPublisher(selected.Id);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (PublishersGrid.SelectedItem is not PublisherRow selected)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Publisher"]);
                return;
            }

            var dialog = new DeletePublisher(selected.Id)
            {
                Owner = this
            };

            if (dialog.ShowDialog() != true)
                return;

            PublisherAuthorsGrid.ItemsSource = null;
            LoadPublishers();
        }

        private void PublishersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PublishersGrid.SelectedItem is not PublisherRow selected)
                return;

            LoadPublisherAuthors(selected.Id);
        }

        private void LoadPublisherAuthors(int publisherId)
        {
            PublisherAuthorsGrid.ItemsSource = _publisherService
                .GetAuthorsForPublisher(publisherId)
                .Select(a => new PublisherAuthorRow(a))
                .OrderByDescending(a => a.CanBeChiefEditor)
                .ThenByDescending(a => a.YearsOfExperience)
                .ThenBy(a => a.LastName)
                .ToList();
        }

        private void SetChiefEditor_Click(object sender, RoutedEventArgs e)
        {
            if (PublishersGrid.SelectedItem is not PublisherRow publisher)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Publisher"]);
                return;
            }

            if (PublisherAuthorsGrid.SelectedItem is not PublisherAuthorRow author)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Author"]);
                return;
            }

            try
            {
                _publisherService.SetChiefEditor(publisher.Id, author.Id);
                LoadPublishers();
                SelectPublisher(publisher.Id);
                MessageBox.Show(
     LocalizationManager.Instance["Publisher_ChiefEditorSet"],
     LocalizationManager.Instance["Success_Title"],
     MessageBoxButton.OK,
     MessageBoxImage.Information);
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

        private void SelectPublisher(int publisherId)
        {
            foreach (object item in PublishersGrid.Items)
            {
                if (item is PublisherRow row && row.Id == publisherId)
                {
                    PublishersGrid.SelectedItem = row;
                    PublishersGrid.ScrollIntoView(row);
                    return;
                }
            }
        }

        private void SelectLastPublisher()
        {
            PublisherRow? lastPublisher = PublishersGrid.Items
                .OfType<PublisherRow>()
                .LastOrDefault();

            if (lastPublisher == null)
                return;

            PublishersGrid.SelectedItem = lastPublisher;
            PublishersGrid.ScrollIntoView(lastPublisher);
        }

        private sealed class PublisherRow
        {
            public int Id { get; }
            public string Code { get; }
            public string Name { get; }
            public int ChiefEditorId { get; }
            public string ChiefEditorDisplay { get; }
            public List<string> Authors { get; }
            public List<string> Books { get; }
            public string AuthorsSummary => CreateSummary(Authors);
            public string BooksSummary => CreateSummary(Books);

            public PublisherRow(Publisher publisher, string chiefEditorDisplay, List<string> authors, List<string> books)
            {
                Id = publisher.Id;
                Code = publisher.Code;
                Name = publisher.Name;
                ChiefEditorId = publisher.ChiefEditorId;
                ChiefEditorDisplay = chiefEditorDisplay;
                Authors = authors;
                Books = books;
            }

            private static string CreateSummary(IReadOnlyList<string> items)
            {
                if (items.Count == 0)
                    return LocalizationManager.Instance["Common_None"];

                if (items.Count <= 2)
                    return string.Join(", ", items);

                return $"{items[0]}, {items[1]} +{items.Count - 2}";
            }
        }

        private sealed class PublisherAuthorRow
        {
            public int Id { get; }
            public string FirstName { get; }
            public string LastName { get; }
            public DateTime DateOfBirth { get; }
            public string Email { get; }
            public int YearsOfExperience { get; }
            public bool CanBeChiefEditor => YearsOfExperience >= 5;
            public string EligibilityDisplay =>
    CanBeChiefEditor
        ? LocalizationManager.Instance["Common_Yes"]
        : LocalizationManager.Instance["Common_No"];

            public PublisherAuthorRow(Author author)
            {
                Id = author.Id;
                FirstName = author.FirstName;
                LastName = author.LastName;
                DateOfBirth = author.DateOfBirth;
                Email = author.Email;
                YearsOfExperience = author.YearsOfExperience;
            }
        }

        private void ShowAuthors_Click(object sender, RoutedEventArgs e)
        {
            if (PublishersGrid.SelectedItem is not PublisherRow publisher)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Publisher"]);
                return;
            }

            var window = new PublisherAuthorsWindow(publisher.Id)
            {
                Owner = this
            };

            window.ShowDialog();
        }

        private void ShowBooks_Click(object sender, RoutedEventArgs e)
        {
            if (PublishersGrid.SelectedItem is not PublisherRow publisher)
            {
                MessageBox.Show(LocalizationManager.Instance["Select_Publisher"]);
                return;
            }

            var window = new PublisherBooksWindow(publisher.Id)
            {
                Owner = this
            };

            window.ShowDialog();
        }
    }
}
