using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.DynamicComposition;

public class DynamicCompositionConfigurableTablesExample
{
    [Test]
    public void Example()
    {
        var reportColumns = new List<ReportColumn>
        {
            new("name", "Product"),
            new("stock", "In stock", 100),
            new("price", "Price", 80)
        };

        Generate(reportColumns, "dynamic-composition-runtime-columns.webp");
    }

    [Test]
    public void SelectedColumns()
    {
        var reportColumns = new List<ReportColumn>
        {
            new("stock", "Items", 100),
            new("name", "Name")
        };

        Generate(reportColumns, "dynamic-composition-runtime-columns-selected.webp");
    }

    private static void Generate(List<ReportColumn> reportColumns, string fileName)
    {
        var products = new List<Dictionary<string, string>>
        {
            new() { ["name"] = "Laptop", ["stock"] = "12", ["price"] = "$900" },
            new() { ["name"] = "Monitor", ["stock"] = "30", ["price"] = "$250" },
            new() { ["name"] = "Keyboard", ["stock"] = "45", ["price"] = "$40" }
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
                            foreach (var column in reportColumns)
                            {
                                if (column.Width is float width)
                                    columns.Fixed(width);
                                else
                                    columns.Flex();
                            }
                        });

                        table.Header(header =>
                        {
                            foreach (var column in reportColumns)
                                header.Cell().Style(HeaderCell).Text(column.Header);
                        });

                        foreach (var product in products)
                        {
                            foreach (var column in reportColumns)
                            {
                                table.Cell()
                                    .Style(Cell)
                                    .Text(product.GetValueOrDefault(column.Property));
                            }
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
            .GenerateImages(x => fileName, new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public record ReportColumn(string Property, string Header, float? Width = null);
