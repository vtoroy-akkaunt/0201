using System;
using System.Diagnostics;
using System.IO;

namespace ClassLibrary1
{
    public class Calculation
    {
        public static int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (categoryId > 3 || supplierId > 2 || price < 0 || count < 0 || discount < 0)
                return -1;
            var KCategory = categoryId == 1 ? 1.15 : categoryId == 2 ? 1.4 : 2.05;
            var Percent = supplierId == 1 ? 0.3 : 0.12;
            return (int)(count * (price * (1 - discount / 100)) * KCategory / (1 - Percent / 100));
        }
    }
    public class Class1
    {
        // Сохранение фото с ограничением размера 300x200
        static public string SaveResizedPhoto(string srcPath, string ImagesDir)
        {
            Directory.CreateDirectory(ImagesDir);
            string ext = Path.GetExtension(srcPath);
            if (string.IsNullOrWhiteSpace(ext))
            {
                ext = ".jpg";
            }
            string fileName = Guid.NewGuid().ToString("N") + ext;
            string destPath = Path.Combine(ImagesDir, fileName);

            using (System.Drawing.Image img = System.Drawing.Image.FromFile(srcPath))
            {
                double ratio = Math.Min(300.0 / img.Width, 200.0 / img.Height);
                int w = img.Width;
                int h = img.Height;
                if (ratio < 1.0)
                {
                    w = Math.Max(1, (int)(img.Width * ratio));
                    h = Math.Max(1, (int)(img.Height * ratio));
                }
                using (System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(w, h))
                {
                    using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
                    {
                        g.DrawImage(img, 0, 0, w, h);
                    }
                    bmp.Save(destPath);
                }
            }
            return fileName;
        }

        static public void TryDeleteOldPhoto(string oldPhoto, string ImagesDir)
        {
            if (string.IsNullOrWhiteSpace(oldPhoto) || oldPhoto.Equals("picture.png", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            string oldPath = Path.Combine(ImagesDir, oldPhoto);
            if (File.Exists(oldPath))
            {
                try
                {
                    File.Delete(oldPath);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
            }
        }
    }
}
