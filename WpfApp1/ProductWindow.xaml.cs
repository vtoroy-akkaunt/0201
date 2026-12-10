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

        // Сохранение фото с ограничением размера 300x200
        private string SaveResizedPhoto(string srcPath) {
            Directory.CreateDirectory(Core.ImagesDir);
            string ext = Path.GetExtension(srcPath);
            if (string.IsNullOrWhiteSpace(ext)) {
                ext = ".jpg";
            }
            string fileName = Guid.NewGuid().ToString("N") + ext;
            string destPath = Path.Combine(Core.ImagesDir, fileName);

            using (System.Drawing.Image img = System.Drawing.Image.FromFile(srcPath)) {
                double ratio = Math.Min(300.0 / img.Width, 200.0 / img.Height);
                int w = img.Width;
                int h = img.Height;
                if (ratio < 1.0) {
                    w = Math.Max(1, (int)(img.Width * ratio));
                    h = Math.Max(1, (int)(img.Height * ratio));
                }
                using (System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(w, h)) {
                    using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp)) {
                        g.DrawImage(img, 0, 0, w, h);
                    }
                    bmp.Save(destPath);
                }
            }
            return fileName;
        }

        private void TryDeleteOldPhoto(string oldPhoto) {
            if (string.IsNullOrWhiteSpace(oldPhoto) || oldPhoto.Equals("picture.png", StringComparison.OrdinalIgnoreCase)) {
                return;
            }
            string oldPath = Path.Combine(Core.ImagesDir, oldPhoto);
            if (File.Exists(oldPath)) {
                try {
                    File.Delete(oldPath);
                }
                catch (Exception ex) {
                    Debug.WriteLine(ex.Message);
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
                    _product.Photo = SaveResizedPhoto(_newPhotoSource);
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
                    TryDeleteOldPhoto(oldPhoto);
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
                TryDeleteOldPhoto(oldPhoto);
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
    }
}
