using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ExtendExamples
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(new PageSize(400, 300));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(15);

                            column.Item()
                                .Text("Inspection report")
                                .FontSize(28)
                                .Bold();

                            column.Item()
                                .ExtendVertical()
                                .Border(1, Colors.LightBlue.Darken3)
                                .Padding(10)
                                .Text("Notes:");
                        });
                });
            })
            .GenerateImages(x => "extend.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void WithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(new PageSize(400, 300));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(15);

                            column.Item()
                                .Text("Inspection report")
                                .FontSize(28)
                                .Bold();

                            column.Item()
                                .Border(1, Colors.LightBlue.Darken3)
                                .Padding(10)
                                .Text("Notes:");
                        });
                });
            })
            .GenerateImages(x => "extend-without.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
