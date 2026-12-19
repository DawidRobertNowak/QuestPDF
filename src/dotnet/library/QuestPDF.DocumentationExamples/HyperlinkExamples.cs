using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class HyperlinkExamples
{
    [Test]
    public void ElementExample()
    {
        var result = Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(520);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(25);

                        column.Item()
                            .Text("Click the logo to open the NuGet website.");

                        column.Item()
                            .Width(150)
                            .Hyperlink("https://www.nuget.org")
                            .Svg("Resources/nuget-logo.svg");
                    });
                });
            });

        result.GeneratePdf("hyperlink-element.pdf");
        result.GenerateImages(x => "hyperlink-element.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void InsideTextExample()
    {
        var result = Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(520);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.Span("To learn more, visit the ");

                        text.Hyperlink("QuestPDF website", "https://www.questpdf.com")
                            .FontColor(Colors.LightBlue.Darken2)
                            .Underline();

                        text.Span(".");
                    });
                });
            });

        result.GeneratePdf("hyperlink-text.pdf");
        result.GenerateImages(x => "hyperlink-text.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
