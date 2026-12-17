using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ShrinkExamples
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
                    page.MaxSize(new PageSize(400, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Row(row =>
                        {
                            row.Spacing(15);

                            row.FlexItem()
                                .Text("Order #1234: three items, sent by courier on the next business day.");

                            row.AutoItem()
                                .ShrinkVertical()
                                .Background(Colors.Green.Lighten3)
                                .Padding(5)
                                .Text("Shipped");
                        });
                });
            })
            .GenerateImages(x => "shrink.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void WithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Row(row =>
                        {
                            row.Spacing(15);

                            row.FlexItem()
                                .Text("Order #1234: three items, sent by courier on the next business day.");

                            row.AutoItem()
                                .Background(Colors.Green.Lighten3)
                                .Padding(5)
                                .Text("Shipped");
                        });
                });
            })
            .GenerateImages(x => "shrink-without.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
