using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1 {
    internal class Core {
        public static FootwearDbEntities1 Db = new FootwearDbEntities1();
        public static User currentUser {
            get; set {
                field = value;
                MainWindow.LogOut.Visibility = value != null ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
                MainWindow.Username.Text = value?.FullName ?? "";
            }
        }
        public static MainWindow MainWindow = null;
    }
}
