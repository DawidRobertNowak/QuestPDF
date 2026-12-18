using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ShowOnlyFirstOccurrenceExamples
{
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
                        .RepeatingHeader(header => header
                            .PaddingBottom(20)
                            .Column(column =>
                            {
                                column.Item().Text("Invoice #1234")
                                    .FontSize(45).Bold();

                                column.Item()
                                    .ShowOnlyFirstOccurrence()
                                    .PaddingTop(10)
                                    .Text("Issued on 5 March 2026\nDue in 14 days")
                                    .FontColor(Colors.LightBlue.Darken2);
                            }))
                        .ExtendHorizontal()
                        .Column(list =>
                        {
                            foreach (var number in Enumerable.Range(1, 20))
                            {
                                list.Item()
                                    .Background(Colors.LightBlue.Lighten5)
                                    .Border(1).Padding(10)
                                    .Text($"Product {number}");
                            }
                        });
                });
            })
            .GenerateImages(x => $"show-only-first-occurrence-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }
}
