using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class OffsetExamples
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
                    page.MarginRight(50);
                    page.MarginBottom(40);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Border(1, Colors.LightBlue.Darken3)
                        .ZIndex(1) // puts the border behind the grey box
                        .OffsetX(25)
                        .OffsetY(15)
                        .Background(Colors.Grey.Lighten2)
                        .Padding(30)
                        .Text("Moved content");
                });
            })
            .GenerateImages(x => "offset.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
