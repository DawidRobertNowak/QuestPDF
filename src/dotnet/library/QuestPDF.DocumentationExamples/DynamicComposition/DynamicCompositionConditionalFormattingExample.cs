using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.DynamicComposition;

public class DynamicCompositionConditionalFormattingExample
{
    [Test]
    public void Example()
    {
        var products = new List<ProductSales>
        {
            new("Laptop", 8, 12),
            new("Monitor", 2, -15),
            new("Keyboard", -7, 3),
            new("Mouse", 0, -4)
        };

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(500, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Table(table =>
                    {
                        table.Columns(columns =>
                        {
                            columns.Flex();
                            columns.Fixed(120);
                            columns.Fixed(120);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Style(HeaderCell).Text("Product");
                            header.Cell().Style(HeaderCell).AlignRight().Text("Month");
                            header.Cell().Style(HeaderCell).AlignRight().Text("Year");
                        });

                        foreach (var product in products)
                        {
                            table.Cell().Style(Cell).Text(product.Name);
                            ChangeCell(product.MonthChange);
                            ChangeCell(product.YearChange);
                        }

                        void ChangeCell(int change)
                        {
                            table.Cell()
                                .Style(cell => Highlight(cell, change))
                                .Style(Cell)
                                .AlignRight()
                                .Text($"{change:+0;-0;0}%");
                        }

                        IContainer HeaderCell(IContainer container) => container
                            .Background(Colors.LightBlue.Lighten4)
                            .Padding(8)
                            .DefaultTextStyle(x => x.Bold());

                        IContainer Cell(IContainer container) => container
                            .BorderBottom(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(8);
                    });
                });
            })
            .GenerateImages(x => "dynamic-composition-value-based-styling.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });

        IContainer Highlight(IContainer container, int change)
        {
            if (change > 5)
                return container
                    .Background(Colors.Green.Lighten4)
                    .DefaultTextStyle(x => x.FontColor(Colors.Green.Darken3).Bold());

            if (change < -5)
                return container
                    .Background(Colors.Red.Lighten4)
                    .DefaultTextStyle(x => x.FontColor(Colors.Red.Darken3).Bold());

            return container;
        }
    }
}

public record ProductSales(string Name, int MonthChange, int YearChange);
