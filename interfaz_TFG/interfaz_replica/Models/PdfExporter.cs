using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using SkiaSharp;

namespace interfaz_replica.Models
{
    public static class PdfExporter
    {
        public static void ExportToPdf(UserControl control, string filePath)
        {
            // 1. Renderizar el UserControl como BitmapSource (WPF)
            var bitmapSource = RenderUserControlToBitmap(control);

            // 2. Convertir BitmapSource (WPF) a SKBitmap (SkiaSharp)
            using (var skBitmap = BitmapSourceToSKBitmap(bitmapSource))
            using (var stream = new MemoryStream())
            {
                // 3. Guardar SKBitmap como PNG en un MemoryStream
                skBitmap.Encode(SKEncodedImageFormat.Png, 100).SaveTo(stream);
                stream.Position = 0;

                // 4. Crear el PDF con PdfSharp
                PdfDocument document = new PdfDocument();
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);

                using (XImage xImage = XImage.FromStream(stream))
                {
                    page.Width = XUnit.FromPoint(xImage.PixelWidth * 72 / xImage.HorizontalResolution);
                    page.Height = XUnit.FromPoint(xImage.PixelHeight * 72 / xImage.VerticalResolution);
                    gfx.DrawImage(xImage, 0, 0);
                }

                document.Save(filePath);
            }
        }

        private static BitmapSource RenderUserControlToBitmap(UserControl control)
        {
            // Forzar actualización del layout
            control.UpdateLayout();

            // Calcular el tamaño necesario (incluyendo márgenes y bordes)
            double width = control.ActualWidth+165;
            double height = control.ActualHeight+200;

            if (width <= 0) width = 800; // Valor por defecto si no hay tamaño
            if (height <= 0) height = 600;

            // Crear el bitmap con el tamaño correcto
            var renderTarget = new RenderTargetBitmap(
                (int)Math.Ceiling(width),
                (int)Math.Ceiling(height),
                96, 96, PixelFormats.Pbgra32
            );

            // Renderizar
            renderTarget.Render(control);
            return renderTarget;
        }

        // Convierte BitmapSource (WPF) a SKBitmap (SkiaSharp) SIN USAR unsafe
        private static SKBitmap BitmapSourceToSKBitmap(BitmapSource bitmapSource)
        {
            var width = bitmapSource.PixelWidth;
            var height = bitmapSource.PixelHeight;
            var stride = width * 4; // 4 bytes por píxel (BGRA)
            var pixels = new byte[height * stride];

            bitmapSource.CopyPixels(pixels, stride, 0);

            var skBitmap = new SKBitmap(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);

            // Copia los píxeles de manera segura (sin unsafe)
            IntPtr pixelsPtr = skBitmap.GetPixels();
            System.Runtime.InteropServices.Marshal.Copy(pixels, 0, pixelsPtr, pixels.Length);

            return skBitmap;
        }
    }
}