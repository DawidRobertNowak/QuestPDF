using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class AlignmentExamples
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(300, 150);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .AlignCenter()
                        .AlignMiddle()
                        .Background(Colors.LightBlue.Lighten4)
                        .Padding(10)
                        .Text("Sample text");
                });
            })
            .GenerateImages(x => "alignment.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void WithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(300, 150);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Background(Colors.LightBlue.Lighten4)
                        .Padding(10)
                        .Text("Sample text");
                });
            })
            .GenerateImages(x => "alignment-without.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
