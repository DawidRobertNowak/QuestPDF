using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class AspectRatioExamples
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
                    page.MaxSize(new PageSize(450, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Row(row =>
                        {
                            row.Spacing(25);

                            row.FlexItem()
                                .AspectRatio(1f)
                                .Background(Colors.Grey.Lighten3)
                                .Text("1:1");

                            row.FlexItem()
                                .AspectRatio(4f / 3f)
                                .Background(Colors.Grey.Lighten3)
                                .Text("4:3");

                            row.FlexItem()
                                .AspectRatio(16f / 9f)
                                .Background(Colors.Grey.Lighten3)
                                .Text("16:9");
                        });
                });
            })
            .GenerateImages(x => "aspect-ratio.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void ContainExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(450, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Row(row =>
                        {
                            row.Spacing(25);

                            row.AutoItem()
                                .Width(150)
                                .Height(150)
                                .Border(1, Colors.LightBlue.Darken3)
                                .AspectRatio(2f, AspectRatioOption.Contain)
                                .Background(Colors.Grey.Lighten3)
                                .Text("2:1");

                            row.AutoItem()
                                .Width(150)
                                .Height(150)
                                .Border(1, Colors.LightBlue.Darken3)
                                .AspectRatio(1f / 2f, AspectRatioOption.Contain)
                                .Background(Colors.Grey.Lighten3)
                                .Text("1:2");
                        });
                });
            })
            .GenerateImages(x => "aspect-ratio-contain.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
