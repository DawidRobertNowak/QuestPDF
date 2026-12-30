using QuestPDF.Elements;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternComponentProgressbarComponentExample
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A6.Landscape());
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Header().Dynamic(new ProgressBarComponent());

                    page.Content().Column(column =>
                    {
                        foreach (var step in Enumerable.Range(1, 4))
                        {
                            if (step > 1)
                                column.Item().PageBreak();

                            column.Item().Extend().AlignCenter().AlignMiddle().Text($"Step {step}");
                        }
                    });

                    page.Footer().Dynamic(new PageNumberComponent());
                });
            })
            .GenerateImages(x => $"code-pattern-dynamic-component-simple-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public class PageNumberComponent : IDynamicComponent
{
    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        var isOddPage = context.PageNumber % 2 == 1;

        var content = context.CreateElement(container =>
        {
            container
                .StyleIf(isOddPage, x => x.AlignRight())
                .Text($"Page {context.PageNumber}");
        });

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = false
        };
    }
}

public class ProgressBarComponent : IDynamicComponent
{
    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        var progress = (float)context.PageNumber / context.TotalPages;

        var content = context.CreateElement(container =>
        {
            container
                .Background(Colors.LightBlue.Lighten4)
                .Height(8)
                .Width(context.AvailableSize.Width * progress)
                .Background(Colors.LightBlue.Darken2);
        });

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = false
        };
    }
}
