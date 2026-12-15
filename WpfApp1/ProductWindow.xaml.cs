using ClassLibrary1;
using Microsoft.Win32;
using System;
using System.Globalization;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfApp1 {
    public partial class ProductWindow : Window {
        private Product _product;
        private string _newPhotoSource = null;

        public ProductWindow(Product product) {
            InitializeComponent();
            _product = product;

            CbCategory.ItemsSource = Core.Db.Category.ToList();
            CbProducer.ItemsSource = Core.Db.Producer.ToList();
            CbSeller.ItemsSource = Core.Db.Seller.ToList();

            if (_product == null) {
                Title = "Добавление товара";
                TbUnit.Text = "шт.";
                TbDiscount.Text = "0";
                TbRemaining.Text = "0";
                ImgPreview.Source = Core.LoadImage(null);
            }
            else {
                Title = "Редактирование товара";
                LblId.Visibility = Visibility.Visible;
                TbId.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;

                TbId.Text = _product.Id.ToString();
                TbArt.Text = _product.Art;
                TbName.Text = _product.Name;
                CbCategory.SelectedValue = _product.Category;
                CbProducer.SelectedValue = _product.Producer;
                CbSeller.SelectedValue = _product.Seller;
                TbUnit.Text = _product.MeasuringUnit;
                TbPrice.Text = _product.Price.ToString("0.##", CultureInfo.InvariantCulture);
                TbDiscount.Text = _product.Discount.ToString();
                TbRemaining.Text = _product.Remaining.ToString();
                TbDescription.Text = _product.Description;
                ImgPreview.Source = Core.LoadImage(_product.Photo);
            }
        }

        private void BtnPickPhoto_Click(object sender, RoutedEventArgs e) {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (dlg.ShowDialog() == true) {
                _newPhotoSource = dlg.FileName;
                try {
                    System.Windows.Media.Imaging.BitmapImage bmp = new System.Windows.Media.Imaging.BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(_newPhotoSource, UriKind.Absolute);
                    bmp.EndInit();
                    ImgPreview.Source = bmp;
                }
                catch (Exception ex) {
                    Debug.WriteLine(ex.Message);
                    MessageBox.Show("Не удалось открыть изображение: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    _newPhotoSource = null;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e) {
            string art = TbArt.Text.Trim();
            string name = TbName.Text.Trim();
            string unit = TbUnit.Text.Trim();
            string desc = TbDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(art) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(unit)) {
                MessageBox.Show("Заполните артикул, наименование и единицу измерения.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CbCategory.SelectedValue == null || CbProducer.SelectedValue == null || CbSeller.SelectedValue == null) {
                MessageBox.Show("Выберите категорию, производителя и поставщика.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string priceText = TbPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0) {
                MessageBox.Show("Цена должна быть неотрицательным числом.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            price = Math.Round(price, 2);
            if (!int.TryParse(TbDiscount.Text.Trim(), out int discount) || discount < 0 || discount > 100) {
                MessageBox.Show("Скидка должна быть числом от 0 до 100.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(TbRemaining.Text.Trim(), out int remaining) || remaining < 0) {
                MessageBox.Show("Количество на складе не может быть отрицательным.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = _product == null;
            try {
                if (isNew) {
                    if (Core.Db.Product.Any(p => p.Art == art)) {
                        MessageBox.Show("Товар с таким артикулом уже существует.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    _product = new Product();
                    _product.Id = Core.Db.Product.Any() ? Core.Db.Product.Max(p => p.Id) + 1 : 1;
                    Core.Db.Product.Add(_product);
                }
                else {
                    if (Core.Db.Product.Any(p => p.Art == art && p.Id != _product.Id)) {
                        MessageBox.Show("Товар с таким артикулом уже существует.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                string oldPhoto = _product.Photo;
                if (!string.IsNullOrEmpty(_newPhotoSource)) {
                    _product.Photo = Class1.SaveResizedPhoto(_newPhotoSource, Core.ImagesDir);
                }

                _product.Art = art;
                _product.Name = name;
                _product.Category = (int)CbCategory.SelectedValue;
                _product.Producer = (int)CbProducer.SelectedValue;
                _product.Seller = (int)CbSeller.SelectedValue;
                _product.MeasuringUnit = unit;
                _product.Price = price;
                _product.Discount = discount;
                _product.Remaining = remaining;
                _product.Description = desc;

                Core.Db.SaveChanges();

                if (!string.IsNullOrEmpty(_newPhotoSource) && oldPhoto != _product.Photo) {
                    Class1.TryDeleteOldPhoto(oldPhoto, Core.ImagesDir);
                }

                DialogResult = true;
            }
            catch (Exception ex) {
                if (isNew && _product != null) {
                    Core.Db.Product.Remove(_product);
                    _product = null;
                }
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Ошибка при сохранении товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e) {
            if (_product == null) {
                return;
            }
            // Товар, присутствующий в заказе, удалять нельзя
            if (Core.Db.OrdersProducts.Any(op => op.Product == _product.Id)) {
                MessageBox.Show("Нельзя удалить товар, который присутствует в заказе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBoxResult res = MessageBox.Show("Удалить выбранный товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) {
                return;
            }
            try {
                string oldPhoto = _product.Photo;
                Core.Db.Product.Remove(_product);
                Core.Db.SaveChanges();
                Class1.TryDeleteOldPhoto(oldPhoto, Core.ImagesDir);
                DialogResult = true;
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Ошибка при удалении товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
        }

        private void BtnCalc_Click(object sender, RoutedEventArgs e)
        {
            if (_product == null) {
                MessageBox.Show("Новый товар, нет данных для подсчёта", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var x = Calculation.GetQuantityForOrder(_product.Category, _product.Seller, _product.Remaining, (float)_product.Price, _product.Discount);
            MessageBox.Show("Количество: " + x.ToString(), "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
