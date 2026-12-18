using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class UnconstrainedExamples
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
                    page.Margin(40);

                    page.Content()
                        .Background(Colors.Grey.Lighten2)
                        .Padding(20)
                        .Column(column =>
                        {
                            column.Item()
                                .Unconstrained()
                                .OffsetX(-40)
                                .OffsetY(-40)
                                .Background(Colors.LightBlue.Darken3)
                                .Padding(5)
                                .Text("NEW")
                                .FontColor(Colors.White);

                            column.Item().Text("QuestPDF 2026.12");
                            column.Item().Text("Release notes");
                        });
                });
            })
            .GenerateImages(x => "unconstrained.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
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
                    page.Margin(40);

                    page.Content()
                        .Background(Colors.Grey.Lighten2)
                        .Padding(20)
                        .Column(column =>
                        {
                            column.Item()
                                .OffsetX(-40)
                                .OffsetY(-40)
                                .Background(Colors.LightBlue.Darken3)
                                .Padding(5)
                                .Text("NEW")
                                .FontColor(Colors.White);

                            column.Item().Text("QuestPDF 2026.12");
                            column.Item().Text("Release notes");
                        });
                });
            })
            .GenerateImages(x => "unconstrained-without.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
