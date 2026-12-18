using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class KeepTogetherExamples
{
    [Test]
    public void WithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(20);

                            foreach (var chapter in Enumerable.Range(1, 3))
                            {
                                column.Item()
                                    .Background(Colors.LightBlue.Lighten5)
                                    .Padding(15)
                                    .Column(inner =>
                                    {
                                        inner.Item()
                                            .Text($"Chapter {chapter}")
                                            .FontSize(50).Bold();
                                        inner.Item().Text(Placeholders.LoremIpsum());
                                    });
                            }
                        });
                });
            })
            .GenerateImages(x => $"keep-together-without-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }

    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(20);

                            foreach (var chapter in Enumerable.Range(1, 3))
                            {
                                column.Item()
                                    .KeepTogether()
                                    .Background(Colors.LightBlue.Lighten5)
                                    .Padding(15)
                                    .Column(inner =>
                                    {
                                        inner.Item()
                                            .Text($"Chapter {chapter}")
                                            .FontSize(50).Bold();
                                        inner.Item().Text(Placeholders.LoremIpsum());
                                    });
                            }
                        });
                });
            })
            .GenerateImages(x => $"keep-together-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }
}
