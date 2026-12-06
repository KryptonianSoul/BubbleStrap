using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace Bloxstrap.Extensions
{
    public static class IconEx
    {
        public static Icon GetSized(this Icon icon, int width, int height) => new(icon, new Size(width, height));

        // Icon.Save() only writes the one frame the Icon was created with (normally 32x32). Stretched to 64-88px in a
        // dialog that looks blurry, so for large displays ask for the biggest frame in the .ico instead.
        private static Icon GetLargestFrame(Icon icon)
        {
            foreach (int size in new[] { 256, 128, 64 })
            {
                try { return new Icon(icon, new Size(size, size)); }
                catch { /* try the next size */ }
            }

            return (Icon)icon.Clone();
        }

        public static ImageSource GetImageSource(this Icon icon, bool handleException = true, bool largest = false)
        {
            using MemoryStream stream = new();

            if (largest)
            {
                using Icon big = GetLargestFrame(icon);
                big.Save(stream);
            }
            else
            {
                icon.Save(stream);
            }

            stream.Seek(0, SeekOrigin.Begin);

            if (handleException)
            {
                try
                {
                    return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException("IconEx::GetImageSource", ex);
                    Frontend.ShowMessageBox(string.Format(Strings.Dialog_IconLoadFailed, ex.Message));
                    return BootstrapperIcon.IconBloxstrap.GetIcon().GetImageSource(false, largest);
                }
            }
            else
            {
                return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
        }
    }
}
