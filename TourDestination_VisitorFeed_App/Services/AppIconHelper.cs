namespace TourDestination_VisitorFeed_App.Services
{
    public static class AppIconHelper
    {
        public const string ImagesFolder =
            @"C:\Users\Cjayy\source\repos\TourDestination_VisitorFeed_App\TourDestination_VisitorFeed_App\images";

        public static void ApplyFormIcon(Form form)
        {
            try
            {
                if (!Directory.Exists(ImagesFolder))
                    return;

                string? icoPath = Directory.GetFiles(ImagesFolder, "*.ico").FirstOrDefault();
                if (!string.IsNullOrEmpty(icoPath))
                {
                    form.Icon = new Icon(icoPath);
                    return;
                }

                string? imgPath = Directory.GetFiles(ImagesFolder)
                    .FirstOrDefault(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(imgPath))
                {
                    using var bmp = new Bitmap(imgPath);
                    form.Icon = Icon.FromHandle(bmp.GetHicon());
                }
            }
            catch
            {
                // Ignore invalid/missing icon files gracefully
            }
        }

        public static Image? LoadLogoImage()
        {
            try
            {
                if (!Directory.Exists(ImagesFolder))
                    return null;

                string? imgPath = Directory.GetFiles(ImagesFolder)
                    .FirstOrDefault(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase));

                if (string.IsNullOrEmpty(imgPath))
                    return null;

                using var stream = new FileStream(imgPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(stream);
                return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }
    }
}
