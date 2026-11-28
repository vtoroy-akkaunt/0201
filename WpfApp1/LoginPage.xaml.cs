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
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page {
        public LoginPage() {
            InitializeComponent();
        }
        private void BtnLogInClick(object sender, RoutedEventArgs e) {
            if (String.IsNullOrWhiteSpace(TbLogin.Text) || String.IsNullOrWhiteSpace(TbPassword.Text)) {
                MessageBox.Show("Логин и/или пароль не могут быть пустыми!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            var User = Core.Db.User.Where(u => u.Login == TbLogin.Text && u.Password == TbPassword.Text).FirstOrDefault();
            if (User == null) {
                MessageBox.Show("Неверный логин и/или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }
            Core.currentUser = User;
            Core.MainWindow.Username.Text = Core.currentUser.FullName;
            Core.MainWindow.TheFrame.Navigate(new MainPage());
        }

        private void BtnAsGuest_Click(object sender, RoutedEventArgs e) {
            Core.MainWindow.TheFrame.Navigate(new MainPage());
        }
    }
}
