using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class PageBreakExamples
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
                    page.DefaultTextStyle(x => x.FontSize(28));

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item().Text("Chapter 1").FontSize(60).Bold();
                            column.Item().Text(Placeholders.LoremIpsum());

                            column.Item().Text("Chapter 2").FontSize(60).Bold();
                            column.Item().Text(Placeholders.LoremIpsum());
                        });
                });
            })
            .GenerateImages(x => $"page-break-without-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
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
                    page.DefaultTextStyle(x => x.FontSize(28));

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item().Text("Chapter 1").FontSize(60).Bold();
                            column.Item().Text(Placeholders.LoremIpsum());

                            column.Item()
                                .Text("Page break used here")
                                .FontSize(45).FontColor(Colors.LightBlue.Darken2);
                            column.Item().PageBreak();

                            column.Item().Text("Chapter 2").FontSize(60).Bold();
                            column.Item().Text(Placeholders.LoremIpsum());
                        });
                });
            })
            .GenerateImages(x => $"page-break-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }
}
