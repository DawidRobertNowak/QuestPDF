using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class BorderExamples
{
    [Test]
    public void SimpleExample()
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

                    page.Content()
                        .Border(2, Colors.LightBlue.Darken3)
                        .Background(Colors.LightBlue.Lighten5)
                        .Padding(15)
                        .Text(text =>
                        {
                            text.Span("TIP: ").Bold();
                            text.Span("You can use borders to visually separate elements. ");
                            text.Span("They work with text, images and containers.");
                        });
                });
            })
            .GenerateImages(x => "border-simple.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Thickness()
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
                        .BorderVertical(2)
                        .BorderTop(6)
                        .BorderBottom(12)
                        .Padding(25)
                        .Text("Sample text");
                });
            })
            .GenerateImages(x => "border-thickness-various.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void SolidColor()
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

                    page.Content()
                        .BorderBottom(3)
                        .BorderColor(Colors.LightBlue.Darken2)
                        .PaddingBottom(5)
                        .Text("Heading with a bottom border");
                });
            })
            .GenerateImages(x => "border-color-solid.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Gradient()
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

                    page.Content().Row(row =>
                    {
                        row.Spacing(20);

                        Color[] colors = [Colors.LightBlue.Lighten4, Colors.Indigo.Darken4];

                        foreach (var angle in new[] { 0, 45, 90 })
                            row.FlexItem()
                                .Border(10)
                                .BorderLinearGradient(angle, colors)
                                .AspectRatio(1)
                                .Padding(20)
                                .Text($"{angle}°");
                    });
                });
            })
            .GenerateImages(x => "border-color-gradient.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Alignment()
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

                    page.Content().Row(row =>
                    {
                        row.Spacing(40);

                        var color = Colors.LightBlue.Medium.WithOpacity(0.4f);

                        row.FlexItem()
                            .Border(16, color)
                            .BorderAlignmentInside()
                            .Background(Colors.Grey.Medium)
                            .Padding(25)
                            .Text("Inside");

                        row.FlexItem()
                            .Border(16, color)
                            .BorderAlignmentMiddle()
                            .Background(Colors.Grey.Medium)
                            .Padding(25)
                            .Text("Middle");

                        row.FlexItem()
                            .Border(16, color)
                            .BorderAlignmentOutside()
                            .Background(Colors.Grey.Medium)
                            .Padding(25)
                            .Text("Outside");
                    });
                });
            })
            .GenerateImages(x => "border-alignment.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Multiple()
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
                        .BorderLeft(8)
                        .BorderColor(Colors.LightBlue.Darken3)
                        .Container()
                        .Border(1, Colors.Grey.Medium)
                        .BorderAlignmentInside()
                        .Padding(15)
                        .Text("Thin frame with a thick left border");
                });
            })
            .GenerateImages(x => "border-multiple.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
