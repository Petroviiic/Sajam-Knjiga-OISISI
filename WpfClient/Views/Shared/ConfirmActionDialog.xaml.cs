using System.Windows;

namespace WpfClient.Views.Shared
{
    public partial class ConfirmActionDialog : Window
    {
        public ConfirmActionDialog(string title, string message)
        {
            InitializeComponent();
            Title = title;
            MessageTextBlock.Text = message;
        }

        private void YesClick(object sender, RoutedEventArgs e)
        {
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
