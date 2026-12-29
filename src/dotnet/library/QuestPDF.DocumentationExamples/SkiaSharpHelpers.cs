using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SkiaSharp;

public static class SkiaSharpHelpers
{
    public static void SkiaSharpSvgCanvas(
        this IContainer container, Action<SKCanvas, Size> drawOnCanvas)
    {
        container.Svg(size =>
        {
            using var stream = new MemoryStream();
            var area = new SKRect(0, 0, size.Width, size.Height);

            // the SVG content is complete only after the canvas is disposed
            using (var canvas = SKSvgCanvas.Create(area, stream))
                drawOnCanvas(canvas, size);

            return Encoding.UTF8.GetString(stream.ToArray());
        });
    }

    public static void SkiaSharpRasterizedCanvas(
        this IContainer container, Action<SKCanvas, Size> drawOnCanvas)
    {
        container.Image(payload =>
        {
            var pixels = payload.ImageSize;
            var size = payload.AvailableSpace;

            using var bitmap = new SKBitmap(pixels.Width, pixels.Height);
            using var canvas = new SKCanvas(bitmap);

            // use points instead of pixels, like in the rest of the document
            canvas.Scale(pixels.Width / size.Width, pixels.Height / size.Height);
            drawOnCanvas(canvas, size);

            return bitmap.Encode(SKEncodedImageFormat.Png, 100).ToArray();
        });
    }
}
