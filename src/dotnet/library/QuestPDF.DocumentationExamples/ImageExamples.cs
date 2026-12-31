using QuestPDF.Elements;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;

namespace QuestPDF.DocumentationExamples;

public class ImageExamples
{
    [Test]
    public void ImageSize()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(450);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Row(row =>
                    {
                        row.Spacing(20);

                        row.FlexItem().Column(column =>
                        {
                            column.Item().Text("Without a size");
                            column.Item().Image("Resources/checkbox.png");
                        });

                        row.FlexItem().Column(column =>
                        {
                            column.Item().Text("With a set width");
                            column.Item().Width(40).Image("Resources/checkbox.png");
                        });
                    });
                });
            })
            .GenerateImages(x => "image-size.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void ImageScaling()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(600);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Inlined(inlined =>
                    {
                        inlined.Spacing(20);

                        inlined.Item().Width(265).Column(column =>
                        {
                            column.Item().Text("FitWidth");
                            column.Item()
                                .Height(200)
                                .Border(2, Colors.LightBlue.Darken3)
                                .Image("Resources/Photos/photo.jpg")
                                .FitWidth();
                        });

                        inlined.Item().Width(265).Column(column =>
                        {
                            column.Item().Text("FitHeight");
                            column.Item()
                                .Height(140)
                                .Border(2, Colors.LightBlue.Darken3)
                                .Image("Resources/Photos/photo.jpg")
                                .FitHeight();
                        });

                        inlined.Item().Width(265).Column(column =>
                        {
                            column.Item().Text("Contain");
                            column.Item()
                                .Height(200)
                                .Border(2, Colors.LightBlue.Darken3)
                                .Image("Resources/Photos/photo.jpg")
                                .Contain();
                        });

                        inlined.Item().Width(265).Column(column =>
                        {
                            column.Item().Text("Contain");
                            column.Item()
                                .Height(140)
                                .Border(2, Colors.LightBlue.Darken3)
                                .Image("Resources/Photos/photo.jpg")
                                .Contain();
                        });

                        inlined.Item().Width(265).Column(column =>
                        {
                            column.Item().Text("Cover");
                            column.Item()
                                .Height(90)
                                .Border(2, Colors.LightBlue.Darken3)
                                .Image("Resources/Photos/photo.jpg")
                                .Cover();
                        });

                        inlined.Item().Width(265).Column(column =>
                        {
                            column.Item().Text("Stretch");
                            column.Item()
                                .Height(90)
                                .Border(2, Colors.LightBlue.Darken3)
                                .Image("Resources/Photos/photo.jpg")
                                .Stretch();
                        });
                    });
                });
            })
            .GenerateImages(x => "image-scaling.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void DpiSetting()
    {
        // GenerateImages always draws images in their original quality,
        // so the picture for the documentation is made from the PDF file (pdf_to_webp.py)
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(600, 1000));
                    page.Margin(25);

                    page.Content().Row(row =>
                    {
                        row.Spacing(10);

                        row.FlexItem()
                            .Image("Resources/Photos/photo.jpg")
                            .WithRasterDpi(36);

                        row.FlexItem()
                            .Image("Resources/Photos/photo.jpg")
                            .WithRasterDpi(288);
                    });
                });
            })
            .GeneratePdf("image-dpi.pdf");
    }
    
    [Test]
    public void CompressionSetting()
    {
        // GenerateImages always draws images in their original quality,
        // so the picture for the documentation is made from the PDF file (image_compression_closeup.py)
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(320, 1000));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item()
                            .Image("Resources/Photos/photo.jpg")
                            .WithCompressionQuality(ImageCompressionQuality.VeryLow);

                        column.Item()
                            .Image("Resources/Photos/photo.jpg")
                            .WithCompressionQuality(ImageCompressionQuality.VeryHigh);
                    });
                });
            })
            .GeneratePdf("image-compression.pdf");
    }
    
    [Test]
    public void GlobalSettings()
    {
        Document
            .Create(document =>
            {
                // default: ImageCompressionQuality.High
                document.ImageCompressionQuality(ImageCompressionQuality.Medium);
                
                // default: 288
                document.ImageRasterDpi(14);
                
                document.Page(page =>
                {
                    page.Content().Image("Resources/Photos/photo.jpg");
                });
            })
            .WithSettings(new DocumentSettings
            {
                ImageCompressionQuality = ImageCompressionQuality.Medium,
                ImageRasterDpi = 144
            })
            .GeneratePdf("image-global-settings.pdf");
    }
    
    [Test]
    public void SharedImages()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(350, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(15);

                        string[] tasks = ["Book a hotel", "Buy tickets", "Pack a suitcase"];
                        var checkbox = Image.FromFile("Resources/checkbox.png");

                        foreach (var task in tasks)
                        {
                            column.Item().Row(row =>
                            {
                                row.Spacing(8);
                                row.AutoItem().Width(28).Image(checkbox);
                                row.FlexItem().AlignMiddle().Text(task);
                            });
                        }
                    });
                });
            })
            .GenerateImages(x => "image-shared.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void DynamicImage()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(350, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.PageColor(Colors.Grey.Lighten3);
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text(text =>
                        {
                            text.Span("The national flag of Poland").Bold();
                            text.Span(" has two horizontal stripes of equal height: white and red.");
                        });

                        column.Item()
                            .AspectRatio(8 / 5f)
                            .Image(DrawFlag);

                        // uses the SkiaSharp library to draw the image
                        byte[] DrawFlag(ImageSize size)
                        {
                            using var bitmap = new SKBitmap(size.Width, size.Height);
                            using var canvas = new SKCanvas(bitmap);
                            using var red = new SKPaint { Color = SKColor.Parse("#BB0A30") };

                            canvas.Clear(SKColors.White);
                            canvas.DrawRect(0, size.Height / 2f, size.Width, size.Height / 2f, red);

                            return bitmap.Encode(SKEncodedImageFormat.Png, 100).ToArray();
                        }
                    });
                });
            })
            .GenerateImages(x => "image-dynamic.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void SvgSupport()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(300);
                    page.Margin(25);

                    page.Content().Row(row =>
                    {
                        row.Spacing(20);

                        row.AutoItem().Width(25).Svg("Resources/questpdf-icon.svg");
                        row.AutoItem().Width(50).Svg("Resources/questpdf-icon.svg");
                        row.AutoItem().Width(100).Svg("Resources/questpdf-icon.svg");
                    });
                });
            })
            .GenerateImages(x => "image-svg.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}