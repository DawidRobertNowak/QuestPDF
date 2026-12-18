using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class InlinedExamples
{
    [Test]
    public void SimpleExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(450);

                    page.Content()
                        .Background(Colors.Grey.Lighten2)
                        .Padding(25)
                        .Border(1)
                        .Background(Colors.White)
                        .Inlined(inlined =>
                        {
                            inlined.Spacing(25);
                            inlined.BaselineMiddle();
                            inlined.AlignCenter();
                            
                            (int Width, int Height)[] blocks =
                            [
                                (50, 25), (25, 75), (75, 50), (25, 25), (50, 75),
                                (75, 25), (25, 50), (75, 75), (50, 50), (25, 75)
                            ];

                            foreach (var block in blocks)
                            {
                                inlined.Item()
                                    .Width(block.Width)
                                    .Height(block.Height)
                                    .Border(1)
                                    .BorderColor(Colors.LightBlue.Darken3)
                                    .Background(Colors.LightBlue.Lighten4);
                            }
                        });
                });
            })
            .GenerateImages(x => "inlined.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void SpacingExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(450);

                    page.Content()
                        .Background(Colors.Grey.Lighten2)
                        .Padding(25)
                        .Border(1)
                        .Background(Colors.White)
                        .Inlined(inlined =>
                        {
                            inlined.VerticalSpacing(15);
                            inlined.HorizontalSpacing(30);
                            
                            (int Width, int Height)[] blocks =
                            [
                                (50, 25), (25, 75), (75, 50), (25, 25), (50, 75),
                                (75, 25), (25, 50), (75, 75), (50, 50), (25, 75)
                            ];

                            foreach (var block in blocks)
                            {
                                inlined.Item()
                                    .Width(block.Width)
                                    .Height(block.Height)
                                    .Border(1)
                                    .BorderColor(Colors.LightBlue.Darken3)
                                    .Background(Colors.LightBlue.Lighten4);
                            }
                        });
                });
            })
            .GenerateImages(x => "inlined-spacing.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}