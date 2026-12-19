using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.Text;

public class TextStyleExamples
{
    [Test]
    public void FontSize()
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
                            .Text("This is small text (16pt)")
                            .FontSize(16);

                        column.Item()
                            .Text("This is medium text (24pt)")
                            .FontSize(24);

                        column.Item()
                            .Text("This is large text (36pt)")
                            .FontSize(36);
                    });
                });
            })
            .GenerateImages(x => "text-font-size.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void FontFamily()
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
                            .Text("This is text with default font (Lato)");

                        column.Item()
                            .Text("This is text with Noto Serif font")
                            .FontFamily("Noto Serif");

                        column.Item()
                            .Text("This is text with JetBrains Mono font")
                            .FontFamily("JetBrains Mono");
                    });
                });
            })
            .GenerateImages(x => "text-font-family.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void FontFallback()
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
                        .Text("The Arabic word for programming is البرمجة.")
                        .FontFamily("Lato", "Noto Sans Arabic");
                });
            })
            .GenerateImages(x => "text-font-fallback.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void FontFallbackEmoji()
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
                        .Text("Popular emojis include 😊, 😂, ❤️, 👍, and 😎.")
                        .FontFamily("Lato", "Noto Emoji");
                });
            })
            .GenerateImages(x => "text-font-fallback-emoji.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void FontColor()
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

                    page.Content().Text(text =>
                    {
                        text.Span("Each pixel consists of three sub-pixels: ");
                        text.Span("red").FontColor(Colors.Red.Medium);
                        text.Span(", ");
                        text.Span("green").FontColor(Colors.Green.Medium);
                        text.Span(" and ");
                        text.Span("blue").FontColor(Colors.Blue.Medium);
                        text.Span(".");
                    });
                });
            })
            .GenerateImages(x => "text-font-color.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void BackgroundColor()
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
                        text.Span("The term ");

                        text.Span("algorithm")
                            .BackgroundColor(Colors.Yellow.Lighten3);

                        text.Span(" refers to a set of steps that solve a problem.");
                    });
                });
            })
            .GenerateImages(x => "text-font-background.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void FontWeight()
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
                        text.Span("This sentence demonstrates ");
                        text.Span("bold").Bold();
                        text.Span(", ");
                        text.Span("normal").NormalWeight();
                        text.Span(", ");
                        text.Span("light").Light();
                        text.Span(" and ");
                        text.Span("thin").Thin();
                        text.Span(" font weights.");
                    });
                });
            })
            .GenerateImages(x => "text-font-weight.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void Italic()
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
                        text.Span("In this sentence, the word ");
                        text.Span("important").Italic();
                        text.Span(" is emphasized using italics.");
                    });
                });
            })
            .GenerateImages(x => "text-font-italic.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void DecorationTypes()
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

                    page.Content().Text(text =>
                    {
                        text.Span("Text can have an ");
                        text.Span("underline").Underline();
                        text.Span(", ");
                        text.Span("strikethrough").Strikethrough();
                        text.Span(" or ");
                        text.Span("overline").Overline();
                        text.Span(".");
                    });
                });
            })
            .GenerateImages(x => "text-decoration-types.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void DecorationStyles()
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

                    page.Content().Text(text =>
                    {
                        text.Span("The line can be ");
                        text.Span("solid").Underline().DecorationSolid();
                        text.Span(", ");
                        text.Span("double").Underline().DecorationDouble();
                        text.Span(", ");
                        text.Span("wavy").Underline().DecorationWavy();
                        text.Span(", ");
                        text.Span("dotted").Underline().DecorationDotted();
                        text.Span(" or ");
                        text.Span("dashed").Underline().DecorationDashed();
                        text.Span(".");
                    });
                });
            })
            .GenerateImages(x => "text-decoration-styles.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void DecorationsAdvanced()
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
                        text.Span("This text contains a ");

                        text.Span("seriuos")
                            .Underline()
                            .DecorationWavy()
                            .DecorationColor(Colors.Red.Medium)
                            .DecorationThickness(2);

                        text.Span(" typo.");
                    });
                });
            })
            .GenerateImages(x => "text-decoration-advanced.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void SubscriptAndSuperscript()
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
                        text.Span("1 m");
                        text.Span("3").Superscript();
                        text.Span(" of H");
                        text.Span("2").Subscript();
                        text.Span("O weighs about 1000 kg.");
                    });
                });
            })
            .GenerateImages(x => "text-subscript-and-superscript.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void LineHeight()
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

                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        float[] lineHeights = [1f, 1.5f, 2f];

                        foreach (var lineHeight in lineHeights)
                        {
                            column.Item()
                                .Background(Colors.Grey.Lighten2)
                                .Padding(5)
                                .Text("A larger line height moves the lines of a " +
                                      "paragraph further apart. The size of the " +
                                      "letters does not change.")
                                .LineHeight(lineHeight);
                        }
                    });
                });
            })
            .GenerateImages(x => "text-line-height.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void LetterSpacing()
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

                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item()
                            .Text("Default spacing between letters");

                        column.Item()
                            .Text("Wider spacing between letters")
                            .LetterSpacing(0.2f);

                        column.Item()
                            .Text("Tighter spacing between letters")
                            .LetterSpacing(-0.05f);
                    });
                });
            })
            .GenerateImages(x => "text-letter-spacing.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void WordSpacing()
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

                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item()
                            .Text("Default spacing between words");

                        column.Item()
                            .Text("Wider spacing between words")
                            .WordSpacing(0.5f);

                        column.Item()
                            .Text("Tighter spacing between words")
                            .WordSpacing(-0.1f);
                    });
                });
            })
            .GenerateImages(x => "text-word-spacing.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void TextFontFeatures()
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
                            .Text("Without ligatures: fly and fight")
                            .FontSize(28);

                        column.Item()
                            .Text("With ligatures: fly and fight")
                            .FontSize(28)
                            .EnableFontFeature(FontFeatures.StandardLigatures);
                    });
                });
            })
            .GenerateImages(x => "text-font-features.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void BreakAnywhere()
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

                    page.Content().Column(column =>
                    {
                        column.Spacing(20);

                        var text = "Related transactions: 8f14e45fceea167a, " +
                                   "5a36dedd4bea2543 and 9b2c7e1f0d4a6c8e.";

                        column.Item()
                            .Background(Colors.Grey.Lighten2)
                            .Text(text);

                        column.Item()
                            .Background(Colors.Grey.Lighten2)
                            .Text(text)
                            .BreakAnywhere();
                    });
                });
            })
            .GenerateImages(x => "text-break-anywhere.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
