using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class PlaceholderExamples
{
    [Test]
    public void TextExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(450, 0));
                    page.MaxSize(new PageSize(450, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Name: {Placeholders.Name()}");
                        column.Item().Text($"Email: {Placeholders.Email()}");
                        column.Item().Text($"Phone: {Placeholders.PhoneNumber()}");
                        column.Item().Text($"Website: {Placeholders.WebpageUrl()}");
                    });
                });
            })
            .GenerateImages(x => "placeholders-text.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void BackgroundColorExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(320, 0));
                    page.MaxSize(new PageSize(320, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Inlined(inlined =>
                    {
                        inlined.Spacing(5);

                        foreach (var i in Enumerable.Range(0, 20))
                        {
                            inlined.Item()
                                .Width(50)
                                .Height(50)
                                .Background(Placeholders.BackgroundColor());
                        }
                    });
                });
            })
            .GenerateImages(x => "placeholders-color-background.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void ColorExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(500, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        foreach (var i in Enumerable.Range(0, 5))
                        {
                            column.Item()
                                .Text(Placeholders.Label())
                                .FontColor(Placeholders.Color());
                        }
                    });
                });
            })
            .GenerateImages(x => "placeholders-color.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void ImageExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(250, 0));
                    page.MaxSize(new PageSize(250, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        // twice as wide as high
                        column.Item().Image(Placeholders.Image(200, 100));

                        // fills the available space
                        column.Item().Height(150).Image(Placeholders.Image);
                    });
                });
            })
            .GenerateImages(x => "placeholders-image.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void ElementExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Header()
                        .Height(100)
                        .Placeholder("Header");
                    
                    page.Content()
                        .PaddingVertical(25)
                        .Placeholder();
                    
                    page.Footer()
                        .Height(100)
                        .Placeholder("Footer");
                });
            })
            .GenerateImages(x => "placeholder-element.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.High, RasterDpi = 144 });
    }
}