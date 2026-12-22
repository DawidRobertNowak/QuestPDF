using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class RoundedCornersExamples
{
    [Test]
    public void Consistent()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Border(2, Colors.LightBlue.Darken3)
                        .Background(Colors.LightBlue.Lighten4)
                        .CornerRadius(25)
                        .Padding(25)
                        .Text("Container with rounded corners");
                });
            })
            .GenerateImages(x => "rounded-corners-consistent.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Various()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Background(Colors.LightBlue.Lighten4)
                        .CornerRadius(20)
                        .CornerRadiusBottomLeft(0)
                        .Padding(20)
                        .Text("Speech bubble with one square corner");
                });
            })
            .GenerateImages(x => "rounded-corners-various.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void LeftBorder()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .CornerRadius(10)
                        .BorderLeft(10)
                        .BorderColor(Colors.Green.Darken2)
                        .Background(Colors.Green.Lighten4)
                        .Padding(20)
                        .PaddingLeft(10)
                        .Text("The invoice has been paid in full.");
                });
            })
            .GenerateImages(x => "rounded-corners-left-border.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Image()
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
                        .CornerRadius(25)
                        .Image("Resources/landscape.jpg");
                });
            })
            .GenerateImages(x => "rounded-corners-image.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Complex()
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
                        .Border(1, Colors.Grey.Medium)
                        .CornerRadius(15)
                        .Table(table =>
                        {
                            table.Columns(columns =>
                            {
                                columns.Flex();
                                columns.Fixed(120);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Style(HeaderCell).Text("Product").Bold();
                                header.Cell().Style(HeaderCell).Text("Price").Bold();
                            });

                            table.Cell().Style(Cell).Text("Notebook");
                            table.Cell().Style(Cell).Text("$4.50");

                            table.Cell().Style(Cell).Text("Fountain pen");
                            table.Cell().Style(Cell).Text("$28.00");

                            table.Cell().Style(Cell).Text("Desk lamp");
                            table.Cell().Style(Cell).Text("$39.90");

                            IContainer HeaderCell(IContainer container)
                            {
                                return Cell(container.Background(Colors.Grey.Lighten3));
                            }

                            IContainer Cell(IContainer container)
                            {
                                return container.Border(1, Colors.Grey.Medium).Padding(12);
                            }
                        });
                });
            })
            .GenerateImages(x => "rounded-corners-complex.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
