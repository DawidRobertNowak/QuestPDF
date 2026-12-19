using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.Text;

public class TextBasicExamples
{
    [Test]
    public void Basic()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Text("Hello, World!");
                });
            })
            .GenerateImages(x => "text-basic.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void BasicWithStyle()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item()
                            .Style(Cell)
                            .Text("Text with blue color")
                            .FontColor(Colors.LightBlue.Darken2);

                        column.Item()
                            .Style(Cell)
                            .Text("Bold and underlined text")
                            .Bold()
                            .Underline();

                        column.Item()
                            .Style(Cell)
                            .Text("Centered small text")
                            .FontSize(12)
                            .AlignCenter();

                        static IContainer Cell(IContainer container) =>
                            container.Background(Colors.Grey.Lighten2).Padding(10);
                    });
                });
            })
            .GenerateImages(x => "text-basic-descriptor.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void Rich()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.Span("The ");
                        text.Span("chemical formula").Underline();
                        text.Span(" of ");
                        text.Span("sulfuric acid")
                            .BackgroundColor(Colors.Amber.Lighten3);
                        text.Span(" is H");
                        text.Span("2").Subscript();
                        text.Span("SO");
                        text.Span("4").Subscript();
                        text.Span(".");
                    });
                });
            })
            .GenerateImages(x => "text-rich.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void Lines()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.Line("Delivery address").Bold();
                        text.Line("Emma Brown");
                        text.Line("12 Garden Street");
                        text.Line("London");
                        text.EmptyLine();
                        text.Span("Please leave the parcel at the reception.");
                    });
                });
            })
            .GenerateImages(x => "text-lines.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void TypographyPattern()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item()
                            .Text("Annual report")
                            .Style(Typography.Title);

                        column.Item()
                            .Text("Revenue")
                            .Style(Typography.Headline);

                        column.Item()
                            .Text("Online orders grew faster than in-store sales.")
                            .Style(Typography.Normal);
                    });
                });
            })
            .GenerateImages(x => "text-typography.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    public static class Typography
    {
        public static TextStyle Title => TextStyle
            .Default
            .FontSize(28)
            .Bold();

        public static TextStyle Headline => TextStyle
            .Default
            .FontSize(20)
            .FontColor(Colors.LightBlue.Darken2);

        public static TextStyle Normal => TextStyle
            .Default
            .FontSize(16)
            .LineHeight(1.25f);
    }

    [Test]
    public void PageNumber()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(28));

                    page.Content()
                        .Text(text =>
                        {
                            text.Line("Chapter 1").FontSize(60);
                            text.Line(Placeholders.LoremIpsum());
                            text.Span(Placeholders.LoremIpsum());
                        });

                    // docs-export
                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                });
            })
            .GenerateImages(x => $"text-page-number-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }

    [Test]
    public void PageNumberOfSection()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(28));

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });

                    page.Content().Column(column =>
                    {
                        string[] chapters = ["Introduction", "Research", "Summary"];

                        column.Item().Text("Contents").FontSize(60);

                        foreach (var chapter in chapters)
                        {
                            column.Item().Row(row =>
                            {
                                row.FlexItem().Text(chapter);

                                row.AutoItem().Text(text =>
                                {
                                    text.BeginPageNumberOfSection(chapter);
                                });
                            });
                        }

                        foreach (var chapter in chapters)
                        {
                            column.Item().PageBreak();

                            column.Item().Section(chapter).Text(text =>
                            {
                                text.Line(chapter).FontSize(60);
                                text.Span(Placeholders.LoremIpsum());
                            });
                        }
                    });
                });
            })
            .GenerateImages(x => $"text-page-number-of-section-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }

    [Test]
    public void PageNumberFormat()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber().Format(number => $"{number:D3}");
                    });
                });
            })
            .GenerateImages(x => "text-page-number-format.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
