using QuestPDF.Elements;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternCapturePositionExample
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(450, 200);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Background().Dynamic(new ChangeBarsComponent());

                    page.Content().Text(text =>
                    {
                        text.Span("Each bar in the margin marks a line with a ");
                        AddChange("corrected");
                        text.Span(" word. The code does not know in advance where the text ");
                        text.Span("will be divided into lines, so the position of every ");
                        AddChange("highlighted");
                        text.Span(" word has to be captured.");

                        void AddChange(string word)
                        {
                            text.Span(word).BackgroundColor(Colors.LightBlue.Lighten4);

                            // an invisible marker right after the word
                            text.Element().Height(15).CaptureContentPosition("change");
                        }
                    });
                });
            })
            .GenerateImages(x => "code-pattern-element-position-locator.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public class ChangeBarsComponent : IDynamicComponent
{
    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        var changes = context
            .GetContentCapturedPositions("change")
            .Where(x => x.PageNumber == context.PageNumber);

        var content = context.CreateElement(container => container.Layers(layers =>
        {
            layers.PrimaryLayer();

            foreach (var change in changes)
            {
                layers.Layer()
                    .Unconstrained()
                    .OffsetX(15)
                    .OffsetY(change.Y)
                    .Width(5)
                    .Height(change.Height)
                    .Background(Colors.LightBlue.Darken2);
            }
        }));

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = false
        };
    }
}
