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
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class MainPage : Page {
        public MainPage() {
            InitializeComponent();
            Title = "Каталог";
            ManagerBox.Visibility = Core.currentUser == null || Core.currentUser.Role1.Name == "Авторизированный клиент" ? Visibility.Collapsed : Visibility.Visible;
            AddProduct.Visibility = Core.currentUser == null || Core.currentUser.Role1.Name != "Администратор" ? Visibility.Collapsed : Visibility.Visible;
            FilterBox.ItemsSource = new List<Producer> { new Producer { Id = 0, Name = "Все производители" } }.Union(Core.Db.Producer.ToList()).ToList();
            FilterBox.SelectedIndex = 0;
        }

        private void Update(object _, object __)
        {
            TheListView.ItemsSource = Core.Db.Product.ToList().Where(x => (x.Category0 + x.Description + x.Producer1.Name + x.Seller1.Name).Contains(SearchBox.Text)).Where(x => FilterBox.SelectedIndex == 0 || x.Producer1.Id == (FilterBox.SelectedItem as Producer).Id).OrderBy(x => SortBox.IsChecked == true ? x.Remains : -x.Remains).ToList();
        }
    }
}
