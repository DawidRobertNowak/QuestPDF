using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class FlipExamples
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(300, 0));
                    page.MaxSize(new PageSize(300, 1000));
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item()
                                .Background(Colors.Grey.Lighten2)
                                .Padding(10)
                                .Text("Sample text");

                            column.Item()
                                .Background(Colors.Grey.Lighten2)
                                .FlipHorizontal()
                                .Padding(10)
                                .Text("Sample text");

                            column.Item()
                                .Background(Colors.Grey.Lighten2)
                                .FlipVertical()
                                .Padding(10)
                                .Text("Sample text");

                            column.Item()
                                .Background(Colors.Grey.Lighten2)
                                .FlipOver()
                                .Padding(10)
                                .Text("Sample text");
                        });
                });
            })
            .GenerateImages(x => "flip.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
