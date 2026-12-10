using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WpfApp1 {
    public partial class MainPage : Page {
        private bool _ready = false;

        private class ProductRow {
            public Product Entity { get; set; }
            public string Name { get; set; }
            public BitmapImage Image { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public string Producer { get; set; }
            public string Seller { get; set; }
            public decimal Price { get; set; }
            public string MeasuringUnit { get; set; }
            public int Remains { get; set; }
            public int Discount { get; set; }
            public decimal FinalPrice { get; set; }
            public bool DiscountNz { get; set; }
            public bool DiscountGt { get; set; }
            public bool NotAvailable { get; set; }
        }

        public MainPage() {
            InitializeComponent();
            SetupControls();
            _ready = true;
            UpdateProducts();
        }

        private void SetupControls() {
            int role = Core.currentUser != null ? Core.currentUser.Role : 0;
            if (role == 1 || role == 2) {
                PanelControls.Visibility = Visibility.Visible;
            }
            if (role == 1) {
                BtnAddProduct.Visibility = Visibility.Visible;
            }

            CbFilter.Items.Add("Все диапазоны");
            CbFilter.Items.Add("0-11,99%");
            CbFilter.Items.Add("12-18,99%");
            CbFilter.Items.Add("19% и более");
            CbFilter.SelectedIndex = 0;

            CbSort.Items.Add("Без сортировки");
            CbSort.Items.Add("Количество: по возрастанию");
            CbSort.Items.Add("Количество: по убыванию");
            CbSort.Items.Add("Цена: по возрастанию");
            CbSort.Items.Add("Цена: по убыванию");
            CbSort.Items.Add("Скидка: по возрастанию");
            CbSort.Items.Add("Скидка: по убыванию");
            CbSort.SelectedIndex = 0;
        }

        private void UpdateProducts() {
            if (!_ready) {
                return;
            }
            try {
                List<Product> list = Core.Db.Product
                    .Include(p => p.Category1)
                    .Include(p => p.Producer1)
                    .Include(p => p.Seller1)
                    .ToList();

                int role = Core.currentUser != null ? Core.currentUser.Role : 0;
                if (role == 1 || role == 2) {
                    string q = (TbSearch.Text ?? "").Trim().ToLower();
                    if (!string.IsNullOrEmpty(q)) {
                        list = list.Where(p =>
                            (p.Art ?? "").ToLower().Contains(q) ||
                            (p.Name ?? "").ToLower().Contains(q) ||
                            (p.Description ?? "").ToLower().Contains(q) ||
                            (p.Category1 != null && p.Category1.Name.ToLower().Contains(q)) ||
                            (p.Producer1 != null && p.Producer1.Name.ToLower().Contains(q)) ||
                            (p.Seller1 != null && p.Seller1.Name.ToLower().Contains(q))
                        ).ToList();
                    }

                    if (CbFilter.SelectedIndex == 1) {
                        list = list.Where(p => p.Discount >= 0 && p.Discount < 12).ToList();
                    }
                    else if (CbFilter.SelectedIndex == 2) {
                        list = list.Where(p => p.Discount >= 12 && p.Discount < 19).ToList();
                    }
                    else if (CbFilter.SelectedIndex == 3) {
                        list = list.Where(p => p.Discount >= 19).ToList();
                    }

                    switch (CbSort.SelectedIndex) {
                        case 1:
                            list = list.OrderBy(p => p.Remaining).ToList();
                            break;
                        case 2:
                            list = list.OrderByDescending(p => p.Remaining).ToList();
                            break;
                        case 3:
                            list = list.OrderBy(p => p.Price).ToList();
                            break;
                        case 4:
                            list = list.OrderByDescending(p => p.Price).ToList();
                            break;
                        case 5:
                            list = list.OrderBy(p => p.Discount).ToList();
                            break;
                        case 6:
                            list = list.OrderByDescending(p => p.Discount).ToList();
                            break;
                    }
                }

                TheListView.ItemsSource = list.Select(x => new ProductRow {
                    Entity = x,
                    Name = x.Name,
                    Image = Core.LoadImage(x.Photo),
                    Category = x.Category1 != null ? x.Category1.Name : "",
                    Description = x.Description,
                    Producer = x.Producer1 != null ? x.Producer1.Name : "",
                    Seller = x.Seller1 != null ? x.Seller1.Name : "",
                    Price = x.Price,
                    MeasuringUnit = x.MeasuringUnit,
                    Remains = x.Remaining,
                    Discount = x.Discount,
                    FinalPrice = x.Price * (100 - x.Discount) / 100m,
                    DiscountNz = x.Discount > 0,
                    DiscountGt = x.Discount > 15,
                    NotAvailable = x.Remaining == 0
                }).ToList();
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) {
            UpdateProducts();
        }

        private void CbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            UpdateProducts();
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            UpdateProducts();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e) {
            Core.MainWindow.TheFrame.Navigate(new OrdersPage());
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e) {
            ProductWindow win = new ProductWindow(null);
            win.Owner = Core.MainWindow;
            if (win.ShowDialog() == true) {
                UpdateProducts();
            }
        }

        private void TheListView_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (Core.currentUser == null || Core.currentUser.Role != 1) {
                return;
            }
            ProductRow row = TheListView.SelectedItem as ProductRow;
            if (row == null) {
                return;
            }
            TheListView.SelectedItem = null;
            ProductWindow win = new ProductWindow(row.Entity);
            win.Owner = Core.MainWindow;
            if (win.ShowDialog() == true) {
                UpdateProducts();
            }
        }
    }
}
