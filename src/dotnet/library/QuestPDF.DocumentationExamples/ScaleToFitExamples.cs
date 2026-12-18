using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ScaleToFitExamples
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
                        .Row(row =>
                        {
                            row.Spacing(25);

                            row.AutoItem()
                                .Width(200)
                                .Height(80)
                                .Border(1, Colors.LightBlue.Darken3)
                                .Padding(10)
                                .ScaleToFit()
                                .Text("Wireless headphones");

                            row.AutoItem()
                                .Width(200)
                                .Height(80)
                                .Border(1, Colors.LightBlue.Darken3)
                                .Padding(10)
                                .ScaleToFit()
                                .Text("Wireless noise-cancelling headphones with a charging case and a spare cable");
                        });
                });
            })
            .GenerateImages(x => "scale-to-fit.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
