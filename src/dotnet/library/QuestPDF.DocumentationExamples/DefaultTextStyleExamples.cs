using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class DefaultTextStyleExamples
{
    [Test]
    public void Inheritance()
    {
        Document
            .Create(document =>
            {
                // docs-export
                document.Page(page =>
                {
                    page.ContinuousSize(400);
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(24));

                    page.Header().Text("Large");

                    page.Content()
                        .DefaultTextStyle(x => x.FontColor(Colors.Blue.Darken2))
                        .Column(column =>
                        {
                            column.Item().Text("Large, blue");

                            column.Item().Text(text =>
                            {
                                text.DefaultTextStyle(x => x.Bold());

                                text.Span("Large, blue, bold, ");
                                text.Span("underlined").Underline();
                            });
                        });
                });
            })
            .GenerateImages(x => "default-text-style.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Override()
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
                        .DefaultTextStyle(x => x.Bold().Underline())
                        .Column(column =>
                        {
                            column.Spacing(10);

                            column.Item()
                                .Text("Inherited bold and underline");

                            column.Item()
                                .Text("Inherited bold, no underline")
                                .Underline(false);

                            column.Item()
                                .Text("Inherited underline, normal weight")
                                .NormalWeight();
                        });
                });
            })
            .GenerateImages(x => "default-text-style-override.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
