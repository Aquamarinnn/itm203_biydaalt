using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace WinFormsApp1
{
    internal static class VocabularyPictures
    {
        public static Bitmap? CreateImage(VocabularyWord? word)
        {
            if (word is null)
            {
                return null;
            }

            if (word.Photo is { Length: > 0 } photo)
            {
                try
                {
                    using var stream = new MemoryStream(photo, writable: false);
                    using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
                    return new Bitmap(image);
                }
                catch (ArgumentException)
                {
                    // If the saved photo cannot be decoded, try the bundled one.
                }
            }

            var position = (word.Korean, word.Mongolian.ToLowerInvariant()) switch
            {
                ("학교", "сургууль") => new Point(0, 0),
                ("책", "ном") => new Point(1, 0),
                ("물", "ус") => new Point(2, 0),
                ("사과", "алим") => new Point(0, 1),
                ("친구", "найз") => new Point(1, 1),
                _ => new Point(-1, -1)
            };
            if (position.X < 0)
            {
                return null;
            }

            using Stream streamFromAssembly = typeof(VocabularyPictures).Assembly.GetManifestResourceStream("VocabularyPhotos")!;
            using var sheet = new Bitmap(streamFromAssembly);
            var tileSize = new Size(sheet.Width / 3, sheet.Height / 2);
            var tile = new Rectangle(position.X * tileSize.Width, position.Y * tileSize.Height, tileSize.Width, tileSize.Height);
            return sheet.Clone(tile, sheet.PixelFormat);
        }

        public static byte[] Import(string path)
        {
            using var input = File.OpenRead(path);
            if (input.Length > 20 * 1024 * 1024)
            {
                throw new InvalidDataException("20 МБ-аас бага хэмжээтэй зураг сонгоно уу.");
            }

            using var image = Image.FromStream(input, useEmbeddedColorManagement: false, validateImageData: true);
            if ((long)image.Width * image.Height > 40_000_000)
            {
                throw new InvalidDataException("Нягтрал багатай зураг сонгоно уу.");
            }

            double scale = Math.Min(1, 384d / Math.Max(image.Width, image.Height));
            int width = Math.Max(1, (int)Math.Round(image.Width * scale));
            int height = Math.Max(1, (int)Math.Round(image.Height * scale));
            using var resized = new Bitmap(width, height);
            using (Graphics graphics = Graphics.FromImage(resized))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(image, 0, 0, width, height);
            }

            using var output = new MemoryStream();
            resized.Save(output, ImageFormat.Png);
            return output.ToArray();
        }
    }
}
