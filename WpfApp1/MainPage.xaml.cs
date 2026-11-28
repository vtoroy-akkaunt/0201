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
            TheListView.ItemsSource = Core.Db.Product.Select(x => new { x.Name, Image = "\\Resources\\" + x.Photo, Category = x.Category1.Name, x.Description, Producer = x.Producer1.Name, Seller = x.Seller1.Name, x.Price, x.MeasuringUnit, Remains = x.Remaining, x.Discount, FinalPrice = x.Price * (100 - x.Discount) / 100.0, DiscountNz = x.Discount != 0, DiscountGt15 = x.Discount > 15, NotAvailable = x.Remaining == 0 }).ToList();
        }
    }
}
