using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ScaleExamples
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item()
                                .AlignLeft()
                                .Background(Colors.Grey.Lighten2)
                                .Padding(10)
                                .Text("Sample text");

                            column.Item()
                                .AlignLeft()
                                .Background(Colors.Grey.Lighten2)
                                .Scale(1.5f)
                                .Padding(10)
                                .Text("Sample text");

                            column.Item()
                                .AlignLeft()
                                .Background(Colors.Grey.Lighten2)
                                .ScaleHorizontal(1.5f)
                                .Padding(10)
                                .Text("Sample text");

                            column.Item()
                                .AlignLeft()
                                .Background(Colors.Grey.Lighten2)
                                .ScaleVertical(1.5f)
                                .Padding(10)
                                .Text("Sample text");
                        });
                });
            })
            .GenerateImages(x => "scale.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
