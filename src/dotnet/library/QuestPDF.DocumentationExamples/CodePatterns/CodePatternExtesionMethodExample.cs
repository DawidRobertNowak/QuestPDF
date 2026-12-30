using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternExtensionMethodExample
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(400, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Table(table =>
                    {
                        table.Columns(columns =>
                        {
                            columns.Fixed(120);
                            columns.Flex();
                        });

                        table.Cell().LabelCell("Product");
                        table.Cell().ValueCell().Text("Desk lamp");

                        table.Cell().LabelCell("Price");
                        table.Cell().ValueCell().Text("$39.90");

                        table.Cell().LabelCell("Color");
                        table.Cell().ValueCell().Background(Colors.LightBlue.Darken2);
                    });
                });
            })
            .GenerateImages(x => "code-pattern-extension-methods.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public static class TableExtensions
{
    public static void LabelCell(this IContainer container, string text)
    {
        container
            .CellStyle(Colors.Grey.Lighten3)
            .Text(text)
            .Bold();
    }

    public static IContainer ValueCell(this IContainer container)
    {
        return container.CellStyle(Colors.White);
    }

    private static IContainer CellStyle(this IContainer container, Color color)
    {
        return container
            .Border(1)
            .Background(color)
            .Padding(10);
    }
}
