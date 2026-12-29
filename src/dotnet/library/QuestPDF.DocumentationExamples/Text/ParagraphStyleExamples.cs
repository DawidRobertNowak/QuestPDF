using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.Text;

public class ParagraphStyleExamples
{
    [Test]
    public void DefaultTextStyle()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.DefaultTextStyle(x => x
                            .Light()
                            .LetterSpacing(-0.1f)
                            .WordSpacing(0.1f));

                        text.Span("Changing typography settings helps create ");

                        text.Span("significant")
                            .Black()
                            .LetterSpacing(0.2f)
                            .BackgroundColor(Colors.Grey.Lighten2);

                        text.Span(" visual contrast.");
                    });
                });
            })
            .GenerateImages(x => "text-paragraph-default-style.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void AlignmentWithSpans()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(360, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.AlignCenter();

                        text.Span("Centering applies to both spans, ");
                        text.Span("bold only to this one.").Bold();
                    });
                });
            })
            .GenerateImages(x => "text-paragraph-alignment-spans.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void TextAlignment()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item()
                            .Style(Cell)
                            .Text("This is an example of left-aligned text, " +
                                  "showcasing how the text starts from the left margin " +
                                  "and continues naturally across the container.")
                            .AlignLeft();

                        column.Item()
                            .Style(Cell)
                            .Text("This text is centered within its container, " +
                                  "creating a balanced look, especially for titles " +
                                  "or headers.")
                            .AlignCenter();

                        column.Item()
                            .Style(Cell)
                            .Text("This example demonstrates right-aligned text, " +
                                  "often used for dates or amounts of money.")
                            .AlignRight();

                        column.Item()
                            .Style(Cell)
                            .Text("Justified text adjusts the spacing between words " +
                                  "so that both the left and right edges of the text block " +
                                  "are aligned, which gives it a clean look.")
                            .Justify();

                        static IContainer Cell(IContainer container)
                            => container.Background(Colors.Grey.Lighten2).Padding(10);
                    });
                });
            })
            .GenerateImages(x => "text-paragraph-alignment.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void FirstLineIndentation()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1200));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.ParagraphFirstLineIndentation(40);

                        text.Span("Each paragraph ends with a line break. " +
                                  "A long one is also wrapped into several lines, " +
                                  "but that does not start a new paragraph.\n");

                        text.Span("This is the second paragraph. " +
                                  "Its beginning is easy to notice, " +
                                  "even though the style stays the same.\n");

                        text.Span("The last paragraph needs no line break.");
                    });
                });
            })
            .GenerateImages(x => "text-paragraph-first-line-indentation.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.High, RasterDpi = 144 });
    }
    
    [Test]
    public void Spacing()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(500, 1200));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Text(text =>
                    {
                        text.ParagraphSpacing(10);

                        text.Span("Each paragraph ends with a line break. " +
                                  "A long one is also wrapped into several lines, " +
                                  "but that does not start a new paragraph.\n");

                        text.Span("This is the second paragraph. " +
                                  "Its beginning is easy to notice, " +
                                  "even though the style stays the same.\n");

                        text.Span("The last paragraph needs no line break.");
                    });
                });
            })
            .GenerateImages(x => "text-paragraph-spacing.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.High, RasterDpi = 144 });
    }
    
    [Test]
    public void ClampLines()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(600, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);
                    
                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item()
                            .Background(Colors.Grey.Lighten2)
                            .Padding(10)
                            .Text(Placeholders.LoremIpsum());

                        column.Item()
                            .Background(Colors.Grey.Lighten2)
                            .Padding(10)
                            .Text(Placeholders.LoremIpsum())
                            .ClampLines(3);
                    });
                });
            })
            .GenerateImages(x => "text-paragraph-clamp-lines.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
    
    [Test]
    public void ClampLinesWithCustomEllipsis()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(600, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Text(Placeholders.LoremIpsum())
                        .ClampLines(3, " [...]");
                });
            })
            .GenerateImages(x => "text-paragraph-clamp-lines-custom-ellipsis.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}