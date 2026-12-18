using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class StopPagingExamples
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
                            column.Item()
                                .Background(Colors.LightBlue.Lighten5)
                                .Column(list =>
                                {
                                    foreach (var number in Enumerable.Range(1, 15))
                                    {
                                        list.Item()
                                            .Border(1).Padding(10)
                                            .Text($"Product {number}");
                                    }
                                });

                            column.Item().Text("Chapter 2").FontSize(60).Bold();
                            column.Item().Text(Placeholders.LoremIpsum());
                        });
                });
            })
            .GenerateImages(x => $"stop-paging-without-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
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
                            column.Item()
                                .StopPaging()
                                .Background(Colors.LightBlue.Lighten5)
                                .Column(list =>
                                {
                                    foreach (var number in Enumerable.Range(1, 15))
                                    {
                                        list.Item()
                                            .Border(1).Padding(10)
                                            .Text($"Product {number}");
                                    }
                                });

                            column.Item().Text("Chapter 2").FontSize(60).Bold();
                            column.Item().Text(Placeholders.LoremIpsum());
                        });
                });
            })
            .GenerateImages(x => $"stop-paging-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }
}
