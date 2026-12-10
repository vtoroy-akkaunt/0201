using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApp1 {
    internal class Core {
        public static PVeloEntities Db = new PVeloEntities();
        public static MainWindow MainWindow = null;
        public static bool IsLoggedIn = false;

        public static User currentUser {
            get; set {
                field = value;
                UpdateHeader();
            }
        }

        public static string ImagesDir => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public static void UpdateHeader() {
            if (MainWindow == null) {
                return;
            }
            if (IsLoggedIn) {
                MainWindow.LogOut.Visibility = Visibility.Visible;
                MainWindow.Username.Text = currentUser != null ? currentUser.FullName : "Гость";
            }
            else {
                MainWindow.LogOut.Visibility = Visibility.Collapsed;
                MainWindow.Username.Text = "";
            }
        }

        // Загрузка изображения без блокировки файла на диске
        public static BitmapImage LoadImage(string photoName) {
            if (!string.IsNullOrWhiteSpace(photoName)) {
                string diskPath = Path.Combine(ImagesDir, photoName);
                if (File.Exists(diskPath)) {
                    try {
                        BitmapImage bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.UriSource = new Uri(diskPath, UriKind.Absolute);
                        bmp.EndInit();
                        return bmp;
                    }
                    catch (Exception ex) {
                        Debug.WriteLine(ex.Message);
                    }
                }

                string[] names = new string[] {
                    photoName,
                    Path.ChangeExtension(photoName, ".JPG"),
                    Path.ChangeExtension(photoName, ".jpg")
                };
                foreach (string name in names) {
                    try {
                        BitmapImage resBmp = new BitmapImage();
                        resBmp.BeginInit();
                        resBmp.CacheOption = BitmapCacheOption.OnLoad;
                        resBmp.UriSource = new Uri("pack://application:,,,/Resources/" + name, UriKind.Absolute);
                        resBmp.EndInit();
                        return resBmp;
                    }
                    catch {
                    }
                }
            }

            BitmapImage fallback = new BitmapImage();
            fallback.BeginInit();
            fallback.CacheOption = BitmapCacheOption.OnLoad;
            fallback.UriSource = new Uri("pack://application:,,,/Resources/picture.png", UriKind.Absolute);
            fallback.EndInit();
            return fallback;
        }
    }
}
