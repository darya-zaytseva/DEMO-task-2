using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace BikeDrive
{
    public static class ImageHelper
    {
        private const int MaxPhotoWidth = 300;
        private const int MaxPhotoHeight = 200;
        public static string ImagesFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"); }
        }
        public static Image LoadProductImage(string fileName)
        {
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                try
                {
                    string path = Path.Combine(ImagesFolder, fileName);
                    if (File.Exists(path))
                    {
                        return LoadImageCopy(path);
                    }
                }
                catch (Exception)
                {
                }
            }
            return new Bitmap(Properties.Resources.Picture);
        }
        public static Image LoadImageCopy(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var image = Image.FromStream(stream))
            {
                return new Bitmap(image);
            }
        }
        public static string SaveResizedProductImage(string sourcePath)
        {
            Directory.CreateDirectory(ImagesFolder);
            string fileName = Guid.NewGuid().ToString("N") + ".jpg";
            string targetPath = Path.Combine(ImagesFolder, fileName);
            using (Image source = LoadImageCopy(sourcePath))
            {
                double scale = Math.Min((double)MaxPhotoWidth / source.Width, (double)MaxPhotoHeight / source.Height);
                if (scale > 1)
                {
                    scale = 1;
                }
                int width = Math.Max(1, (int)Math.Round(source.Width * scale));
                int height = Math.Max(1, (int)Math.Round(source.Height * scale));
                using (var bitmap = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.DrawImage(source, 0, 0, width, height);
                    bitmap.Save(targetPath, ImageFormat.Jpeg);
                }
            }
            return fileName;
        }
        public static void DeleteProductImage(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }
            try
            {
                string path = Path.Combine(ImagesFolder, fileName);

                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
