using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternContentStylingExample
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
                        (string Name, int Stock)[] products =
                        [
                            ("Keyboard", 25),
                            ("Monitor", 0),
                            ("Mouse", 40)
                        ];

                        table.Columns(columns =>
                        {
                            columns.Flex();
                            columns.Fixed(120);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Style(HeaderStyle).Text("Product");
                            header.Cell().Style(HeaderStyle).Text("In stock");
                        });

                        foreach (var product in products)
                        {
                            table.Cell().Style(CellStyle).Text(product.Name);
                            table.Cell().Style(CellStyle).Text($"{product.Stock}");
                        }

                        IContainer HeaderStyle(IContainer container)
                        {
                            return container
                                .Background(Colors.LightBlue.Lighten4)
                                .Padding(10)
                                .DefaultTextStyle(x => x.Bold());
                        }

                        IContainer CellStyle(IContainer container)
                        {
                            return container
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten1)
                                .Padding(10);
                        }
                    });
                });
            })
            .GenerateImages(x => "code-pattern-content-styling.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void Conditional()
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
                        (string Name, int Stock)[] products =
                        [
                            ("Keyboard", 25),
                            ("Monitor", 0),
                            ("Mouse", 40)
                        ];

                        table.Columns(columns =>
                        {
                            columns.Flex();
                            columns.Fixed(120);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Style(HeaderStyle).Text("Product");
                            header.Cell().Style(HeaderStyle).Text("In stock");
                        });

                        foreach (var product in products)
                        {
                            table.Cell()
                                .StyleIf(product.Stock == 0, x => x.Background(Colors.Red.Lighten4))
                                .Style(CellStyle)
                                .Text(product.Name);

                            table.Cell()
                                .StyleIf(product.Stock == 0, x => x.Background(Colors.Red.Lighten4))
                                .Style(CellStyle)
                                .Text($"{product.Stock}");
                        }

                        IContainer HeaderStyle(IContainer container)
                        {
                            return container
                                .Background(Colors.LightBlue.Lighten4)
                                .Padding(10)
                                .DefaultTextStyle(x => x.Bold());
                        }

                        IContainer CellStyle(IContainer container)
                        {
                            return container
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten1)
                                .Padding(10);
                        }
                    });
                });
            })
            .GenerateImages(x => "code-pattern-content-styling-conditional.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
