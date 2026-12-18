using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class PaddingExamples
{
    [Test]
    public void SimpleExample()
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
                        .Width(250)
                        .Border(1, Colors.LightBlue.Darken3)
                        .PaddingVertical(10)
                        .PaddingLeft(20)
                        .PaddingRight(40)
                        .Background(Colors.Grey.Lighten2)
                        .Text("Sample text");
                });
            })
            .GenerateImages(x => "padding-simple.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void NegativeExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(300);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Padding(25)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item().Text("Payment terms").Bold();

                            column.Item()
                                .PaddingHorizontal(-25)
                                .LineHorizontal(2)
                                .LineColor(Colors.LightBlue.Darken3);

                            column.Item().Text("Due within 14 days.");
                        });
                });
            })
            .GenerateImages(x => "padding-negative.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void NegativeWithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(300);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Padding(25)
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item().Text("Payment terms").Bold();

                            column.Item()
                                .LineHorizontal(2)
                                .LineColor(Colors.LightBlue.Darken3);

                            column.Item().Text("Due within 14 days.");
                        });
                });
            })
            .GenerateImages(x => "padding-negative-without.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
