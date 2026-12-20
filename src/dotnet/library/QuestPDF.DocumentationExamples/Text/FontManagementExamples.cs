using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.Text;

public class FontManagementExamples
{
    [Test]
    public void SimulatedStyles()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .DefaultTextStyle(x => x.FontFamily("JetBrains Mono"))
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item().Text("Regular from the font file");
                            column.Item().Text("Simulated bold").Bold();
                            column.Item().Text("Simulated italic").Italic();
                        });
                });
            })
            .GenerateImages(x => "font-simulated-styles.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
