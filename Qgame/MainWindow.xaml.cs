using System.Windows;
using Qgame.Views;

namespace Qgame
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Startvy
            ContentHost.Content = new PlayView();
        }

        private void BtnPlay_Click(object sender, RoutedEventArgs e)
            => ContentHost.Content = new PlayView();

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
            => ContentHost.Content = new CreateView();

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
            => ContentHost.Content = new EditView();
    }
}
