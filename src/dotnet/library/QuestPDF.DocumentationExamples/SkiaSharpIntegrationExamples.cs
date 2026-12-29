using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;

namespace QuestPDF.DocumentationExamples;

public class SkiaSharpIntegrationExamples
{
    [Test]
    public void Svg()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Width(300)
                        .Height(300)
                        .SkiaSharpSvgCanvas((canvas, size) =>
                        {
                            var time = new TimeOnly(10, 10);
                            var radius = size.Width / 2;

                            // place the (0, 0) point in the center of the clock
                            canvas.Translate(radius, radius);

                            // clock face
                            using var facePaint = new SKPaint();
                            facePaint.Color = new SKColor(Colors.LightBlue.Lighten4);
                            canvas.DrawCircle(0, 0, radius, facePaint);

                            // hour marks
                            for (var hour = 0; hour < 12; hour++)
                                DrawLine(angle: hour * 30, start: 0.85f, end: 0.95f, thickness: 4);

                            // hour and minute hands
                            var hourAngle = time.Hour * 30 + time.Minute / 2f;
                            DrawLine(hourAngle, start: 0, end: 0.5f, thickness: 8);
                            DrawLine(angle: time.Minute * 6, start: 0, end: 0.7f, thickness: 4);

                            void DrawLine(float angle, float start, float end, float thickness)
                            {
                                using var paint = new SKPaint();
                                paint.Color = new SKColor(Colors.LightBlue.Darken4);
                                paint.StrokeWidth = thickness;
                                paint.StrokeCap = SKStrokeCap.Round;

                                canvas.Save();
                                canvas.RotateDegrees(angle);
                                canvas.DrawLine(0, -radius * start, 0, -radius * end, paint);
                                canvas.Restore();
                            }
                        });
                });
            })
            .GenerateImages(x => "skiasharp-integration-svg.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void Rasterized()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Width(400)
                        .Height(300)
                        .BackgroundLayer(layer => layer.SkiaSharpRasterizedCanvas((canvas, size) =>
                        {
                            using var photo = SKBitmap.Decode("Resources/landscape.jpg");

                            // Clamp prevents semi-transparent edges
                            using var blur = SKImageFilter.CreateBlur(5, 5, SKShaderTileMode.Clamp);
                            using var paint = new SKPaint { ImageFilter = blur };

                            var area = new SKRect(0, 0, size.Width, size.Height);
                            canvas.DrawBitmap(photo, area, paint);
                        }))
                        .AlignCenter()
                        .AlignMiddle()
                        .Text("Travel report")
                        .FontColor(Colors.White)
                        .FontSize(36)
                        .Bold();
                });
            })
            .GenerateImages(x => "skiasharp-integration-rasterized.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
