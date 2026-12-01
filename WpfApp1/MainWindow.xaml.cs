using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1 {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        IList<Page> Log = new List<Page>();
        public MainWindow() {
            InitializeComponent();
            NavigateTo(new LoginPage());
            Core.MainWindow = this;
        }

        private void LogOut_Click(object sender, RoutedEventArgs e) {
            Core.currentUser = null;
            NavigateTo(new LoginPage());
        }

        public void NavigateTo(Page Page)
        {
            Log.Add(Page);
            TheFrame.Navigate(Page);
            Title = Page.Title;
            BtnBack.Visibility = Log.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (Log.Count <= 1)
                return;
            Log.RemoveAt(Log.Count - 1);
            NavigateTo(Log.Last());
            Log.RemoveAt(Log.Count - 1);
            BtnBack.Visibility = Log.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
