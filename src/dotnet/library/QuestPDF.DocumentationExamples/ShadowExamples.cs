using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ShadowExamples
{
    [Test]
    public void Simple()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(40);

                    page.Content()
                        .Shadow(new BoxShadowStyle
                        {
                            Color = Colors.Grey.Medium,
                            Blur = 5,
                            OffsetX = 5,
                            OffsetY = 5
                        })
                        .Background(Colors.White)
                        .Padding(15)
                        .Text("Important content");
                });
            })
            .GenerateImages(x => "shadow-simple.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Blur()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(600);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(40);

                    page.Content().Row(row =>
                    {
                        row.Spacing(50);

                        foreach (var blur in new[] { 4, 10, 25 })
                        {
                            row.FlexItem()
                                .Shadow(new BoxShadowStyle
                                {
                                    Color = Colors.Grey.Darken1,
                                    Blur = blur
                                })
                                .Background(Colors.White)
                                .Padding(15)
                                .Text($"Blur: {blur}");
                        }
                    });
                });
            })
            .GenerateImages(x => "shadow-blur.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Spread()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(600);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(40);

                    page.Content().Row(row =>
                    {
                        row.Spacing(50);

                        foreach (var spread in new[] { 0, 5, 10 })
                        {
                            row.FlexItem()
                                .Shadow(new BoxShadowStyle
                                {
                                    Color = Colors.Grey.Darken1,
                                    Blur = 5,
                                    Spread = spread
                                })
                                .Background(Colors.White)
                                .Padding(15)
                                .Text($"Spread: {spread}");
                        }
                    });
                });
            })
            .GenerateImages(x => "shadow-spread.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Offset()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(600);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(40);

                    page.Content().Row(row =>
                    {
                        row.Spacing(50);

                        foreach (var offset in new[] { -8, 0, 8 })
                        {
                            row.FlexItem()
                                .Shadow(new BoxShadowStyle
                                {
                                    Color = Colors.Grey.Darken1,
                                    Blur = 8,
                                    OffsetX = offset,
                                    OffsetY = offset
                                })
                                .Background(Colors.White)
                                .Padding(15)
                                .Text($"Offset: {offset}");
                        }
                    });
                });
            })
            .GenerateImages(x => "shadow-offset.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void NoBlur()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(40);

                    page.Content()
                        .Shadow(new BoxShadowStyle
                        {
                            Color = Colors.LightBlue.Lighten3,
                            Blur = 0,
                            OffsetX = 8,
                            OffsetY = 8
                        })
                        .Background(Colors.White)
                        .Border(1, Colors.LightBlue.Darken3)
                        .Padding(15)
                        .Text("Sharp shadow");
                });
            })
            .GenerateImages(x => "shadow-no-blur.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
