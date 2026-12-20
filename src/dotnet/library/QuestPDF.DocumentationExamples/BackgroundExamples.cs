using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class BackgroundExamples
{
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

                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item()
                            .Background(Colors.LightBlue.Lighten4)
                            .Padding(15)
                            .Text("Background, then padding");

                        column.Item()
                            .Padding(15)
                            .Background(Colors.LightBlue.Lighten4)
                            .Text("Padding, then background");
                    });
                });
            })
            .GenerateImages(x => "background-solid.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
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
                                .BackgroundLinearGradient(angle, colors)
                                .AspectRatio(1)
                                .Padding(10)
                                .Text($"{angle}°");
                    });
                });
            })
            .GenerateImages(x => "background-gradient.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
