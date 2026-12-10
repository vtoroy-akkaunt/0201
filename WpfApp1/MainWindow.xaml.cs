using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfApp1 {
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
            Core.MainWindow = this;
            TheFrame.Navigate(new LoginPage());
        }

        private void LogOut_Click(object sender, RoutedEventArgs e) {
            Core.IsLoggedIn = false;
            Core.currentUser = null;
            TheFrame.Navigate(new LoginPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) {
            if (TheFrame.Content is OrdersPage) {
                TheFrame.Navigate(new MainPage());
            }
        }

        private void TheFrame_Navigated(object sender, NavigationEventArgs e) {
            Page page = e.Content as Page;
            if (page != null && !string.IsNullOrWhiteSpace(page.Title)) {
                Title = page.Title + " - ООО СтройМатериалы";
            }
            BtnBack.Visibility = e.Content is OrdersPage ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
