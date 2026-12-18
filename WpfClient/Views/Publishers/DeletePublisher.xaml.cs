using Core.Services;
using System.Windows;

namespace WpfClient.Views.Publishers
{
    public partial class DeletePublisher : Window
    {
        private readonly PublisherService _publisherService;
        private readonly int _publisherId;

        public DeletePublisher(int publisherId)
        {
            InitializeComponent();
            _publisherService = new PublisherService();
            _publisherId = publisherId;
        }

        private void YesClick(object sender, RoutedEventArgs e)
        {
            _publisherService.RemovePublisher(_publisherId);
            DialogResult = true;
            Close();
        }

        private void NoClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
