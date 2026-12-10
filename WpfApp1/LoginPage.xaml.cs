using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1 {
    public partial class LoginPage : Page {
        public LoginPage() {
            InitializeComponent();
        }

        private void BtnLogInClick(object sender, RoutedEventArgs e) {
            string login = TbLogin.Text.Trim();
            string password = PbPassword.Password;
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) {
                MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try {
                User user = Core.Db.User.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (user == null) {
                    MessageBox.Show("Неверный логин или пароль. Проверьте введенные данные и повторите попытку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                Core.IsLoggedIn = true;
                Core.currentUser = user;
                Core.MainWindow.TheFrame.Navigate(new MainPage());
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Не удалось подключиться к базе данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAsGuest_Click(object sender, RoutedEventArgs e) {
            Core.IsLoggedIn = true;
            Core.currentUser = null;
            Core.MainWindow.TheFrame.Navigate(new MainPage());
        }
    }
}
