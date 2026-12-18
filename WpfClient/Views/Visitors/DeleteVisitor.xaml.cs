using Core.DAO;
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
    /// Interaction logic for DeleteVisitor.xaml
    /// </summary>
    public partial class DeleteVisitor : Window
    {
        private readonly VisitorService _visitorService;
        private readonly int _visitorId;

        public DeleteVisitor(int visitorId)
        {
            InitializeComponent();

            _visitorService = new VisitorService();
            _visitorId = visitorId;
        }

        private void YesClick(object sender, RoutedEventArgs e)
        {
            _visitorService.RemoveVisitor(_visitorId);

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
