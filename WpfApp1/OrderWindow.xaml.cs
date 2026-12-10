using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace WpfApp1 {
    public partial class OrderWindow : Window {
        private Order _order;
        private List<OrderItemRow> _items = new List<OrderItemRow>();

        private class OrderItemRow {
            public int ProductId { get; set; }
            public string Art { get; set; }
            public string Name { get; set; }
            public int Count { get; set; }
            public string Display => Art + ", " + Count + " (" + Name + ")";
        }

        private class ProductChoice {
            public int Id { get; set; }
            public string Art { get; set; }
            public string Name { get; set; }
            public string Display => Art + " - " + Name;
        }

        public OrderWindow(Order order) {
            InitializeComponent();
            _order = order;

            CbStatus.ItemsSource = Core.Db.OrderStatus.ToList();
            CbPickupPoint.ItemsSource = Core.Db.PickupPoint.ToList();
            CbProduct.ItemsSource = Core.Db.Product.ToList().Select(p => new ProductChoice {
                Id = p.Id,
                Art = p.Art,
                Name = p.Name
            }).ToList();
            if (CbProduct.Items.Count > 0) {
                CbProduct.SelectedIndex = 0;
            }

            if (_order == null) {
                Title = "Добавление заказа";
                DpOrderDate.SelectedDate = DateTime.Today;
                DpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);
                if (CbStatus.Items.Count > 0) {
                    CbStatus.SelectedIndex = 0;
                }
                if (CbPickupPoint.Items.Count > 0) {
                    CbPickupPoint.SelectedIndex = 0;
                }
            }
            else {
                Title = "Редактирование заказа";
                BtnDelete.Visibility = Visibility.Visible;
                CbStatus.SelectedValue = _order.Status;
                CbPickupPoint.SelectedValue = _order.PickupPoint;
                DpOrderDate.SelectedDate = _order.OrderedAt;
                DpDeliveryDate.SelectedDate = _order.DeliveryAt;

                List<OrdersProducts> existing = Core.Db.OrdersProducts.Where(op => op.Order == _order.Id).ToList();
                foreach (OrdersProducts op in existing) {
                    Product p = Core.Db.Product.FirstOrDefault(x => x.Id == op.Product);
                    if (p != null) {
                        _items.Add(new OrderItemRow {
                            ProductId = p.Id,
                            Art = p.Art,
                            Name = p.Name,
                            Count = op.Count
                        });
                    }
                }
                RefreshItems();
            }
        }

        private void RefreshItems() {
            LbItems.ItemsSource = null;
            LbItems.ItemsSource = _items;
        }

        private void BtnAddItem_Click(object sender, RoutedEventArgs e) {
            ProductChoice prod = CbProduct.SelectedItem as ProductChoice;
            if (prod == null) {
                return;
            }
            if (!int.TryParse(TbCount.Text.Trim(), out int count) || count <= 0) {
                MessageBox.Show("Количество должно быть больше нуля.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            OrderItemRow existing = _items.FirstOrDefault(i => i.ProductId == prod.Id);
            if (existing != null) {
                existing.Count += count;
            }
            else {
                _items.Add(new OrderItemRow {
                    ProductId = prod.Id,
                    Art = prod.Art,
                    Name = prod.Name,
                    Count = count
                });
            }
            RefreshItems();
        }

        private void BtnRemoveItem_Click(object sender, RoutedEventArgs e) {
            OrderItemRow sel = LbItems.SelectedItem as OrderItemRow;
            if (sel != null) {
                _items.Remove(sel);
                RefreshItems();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e) {
            if (_items.Count == 0) {
                MessageBox.Show("Добавьте хотя бы один товар в заказ.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CbStatus.SelectedValue == null || CbPickupPoint.SelectedValue == null) {
                MessageBox.Show("Выберите статус заказа и пункт выдачи.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DpOrderDate.SelectedDate == null || DpDeliveryDate.SelectedDate == null) {
                MessageBox.Show("Укажите дату заказа и дату доставки.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DpDeliveryDate.SelectedDate.Value < DpOrderDate.SelectedDate.Value) {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try {
                if (_order == null) {
                    _order = new Order();
                    _order.Id = Core.Db.Order.Any() ? Core.Db.Order.Max(o => o.Id) + 1 : 1;
                    _order.Code = Core.Db.Order.Any() ? Core.Db.Order.Max(o => o.Code) + 1 : 901;
                    _order.User = Core.currentUser != null ? Core.currentUser.Id : 1;
                    Core.Db.Order.Add(_order);
                }

                _order.Status = (int)CbStatus.SelectedValue;
                _order.PickupPoint = (int)CbPickupPoint.SelectedValue;
                _order.OrderedAt = DpOrderDate.SelectedDate.Value;
                _order.DeliveryAt = DpDeliveryDate.SelectedDate.Value;
                Core.Db.SaveChanges();

                // Перезапись состава заказа
                List<OrdersProducts> oldRows = Core.Db.OrdersProducts.Where(op => op.Order == _order.Id).ToList();
                Core.Db.OrdersProducts.RemoveRange(oldRows);
                Core.Db.SaveChanges();

                foreach (OrderItemRow item in _items) {
                    Core.Db.OrdersProducts.Add(new OrdersProducts {
                        Order = _order.Id,
                        Product = item.ProductId,
                        Count = item.Count
                    });
                }
                Core.Db.SaveChanges();

                DialogResult = true;
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e) {
            if (_order == null) {
                return;
            }
            MessageBoxResult res = MessageBox.Show("Удалить выбранный заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) {
                return;
            }
            try {
                List<OrdersProducts> oldRows = Core.Db.OrdersProducts.Where(op => op.Order == _order.Id).ToList();
                Core.Db.OrdersProducts.RemoveRange(oldRows);
                Core.Db.Order.Remove(_order);
                Core.Db.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Ошибка при удалении заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
        }
    }
}
