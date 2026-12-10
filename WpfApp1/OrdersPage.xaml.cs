using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1 {
    public partial class OrdersPage : Page {
        private class OrderRow {
            public Order Entity { get; set; }
            public string Articles { get; set; }
            public string StatusName { get; set; }
            public string PickupAddress { get; set; }
            public DateTime OrderedAt { get; set; }
            public DateTime DeliveryAt { get; set; }
        }

        public OrdersPage() {
            InitializeComponent();
            if (Core.currentUser != null && Core.currentUser.Role == 1) {
                BtnAddOrder.Visibility = Visibility.Visible;
            }
            LoadOrders();
        }

        private void LoadOrders() {
            try {
                List<Order> list = Core.Db.Order
                    .Include(o => o.OrderStatus)
                    .Include(o => o.PickupPoint1)
                    .Include(o => o.OrdersProducts.Select(op => op.Product1))
                    .OrderBy(o => o.Id)
                    .ToList();

                LvOrders.ItemsSource = list.Select(o => new OrderRow {
                    Entity = o,
                    Articles = string.Join(", ", o.OrdersProducts.Select(op => op.Product1.Art + ", " + op.Count)),
                    StatusName = o.OrderStatus != null ? o.OrderStatus.Name : "",
                    PickupAddress = o.PickupPoint1 != null ? o.PickupPoint1.Name : "",
                    OrderedAt = o.OrderedAt,
                    DeliveryAt = o.DeliveryAt
                }).ToList();
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e) {
            OrderWindow win = new OrderWindow(null);
            win.Owner = Core.MainWindow;
            if (win.ShowDialog() == true) {
                LoadOrders();
            }
        }

        private void LvOrders_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (Core.currentUser == null || Core.currentUser.Role != 1) {
                return;
            }
            OrderRow row = LvOrders.SelectedItem as OrderRow;
            if (row == null) {
                return;
            }
            LvOrders.SelectedItem = null;
            OrderWindow win = new OrderWindow(row.Entity);
            win.Owner = Core.MainWindow;
            if (win.ShowDialog() == true) {
                LoadOrders();
            }
        }
    }
}
