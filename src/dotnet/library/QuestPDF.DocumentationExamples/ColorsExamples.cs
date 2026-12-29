using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ColorsExamples
{
    [Test]
    public void Formats()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(450);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item()
                            .Background("#B3E5FC")
                            .Padding(10)
                            .Text("HEX code");

                        column.Item()
                            .Background(Colors.LightBlue.Lighten4)
                            .Padding(10)
                            .Text("Predefined palette");

                        column.Item()
                            .Background(Color.FromRGB(179, 229, 252))
                            .Padding(10)
                            .Text("RGB values");
                    });
                });
            })
            .GenerateImages(x => "colors-formats.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Transparency()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(450);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Layers(layers =>
                    {
                        layers.PrimaryLayer().Image("Resources/landscape.jpg");

                        layers.Layer()
                            .AlignBottom()
                            .Background(Colors.Black.WithOpacity(0.5f))
                            .Padding(15)
                            .Text("Caption on a half-transparent background")
                            .FontColor(Colors.White);
                    });
                });
            })
            .GenerateImages(x => "colors-transparency.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
