
using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace TravelCompany
{
    public class Tour
    {
        public int TourId { get; set; }

        public string TourName { get; set; }

        public string Country { get; set; }

        public string TransportType { get; set; }

        public string MealType { get; set; }

        public decimal TourPrice { get; set; }

        public string AccommodationType { get; set; }

        public int DurationDays { get; set; }

        public string TourDescription { get; set; }

        public string Photo { get; set; }

        // »зображение дл€ карточки тура.
        // ≈сли фото отсутствует или не найдено,
        // используетс€ стандартна€ заглушка icon.png.

        public BitmapImage PhotoImage
        {
            get
            {
                string fileName = string.IsNullOrWhiteSpace(Photo)
                    ? "icon.png"
                    : System.IO.Path.GetFileName(Photo.Trim());

                BitmapImage image = LoadImage(fileName);

                if (image == null)
                    image = LoadImage("icon.png");

                return image;
            }
        }

        private static BitmapImage LoadImage(string fileName)
        {
            try
            {
                var uri = new Uri(
                    "pack://application:,,,/res/" + fileName,
                    UriKind.Absolute);

                var image = new BitmapImage();

                image.BeginInit();
                image.UriSource = uri;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();

                image.Freeze();

                return image;
            }
            catch
            {
                return null;
            }
        }
    }
}
