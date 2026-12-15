using System.Diagnostics;

namespace ClassLibrary1
{
    public class Class1
    {
        // Сохранение фото с ограничением размера 300x200
        static private string SaveResizedPhoto(string srcPath, string ImagesDir)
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

        private void TryDeleteOldPhoto(string oldPhoto, string ImagesDir)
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
