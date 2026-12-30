using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.DynamicComposition;

public class DynamicCompositionMixedContentBlocksExample
{
    [Test]
    public void Example()
    {
        var blocks = new List<ContentBlock>
        {
            new HeadingBlock("Content blocks"),
            new ParagraphBlock(
                "This document was created from a list. " +
                "The type of each block decides how it looks."),
            new QuoteBlock("A quote is written in italics, with a line on the left."),
            new HeadingBlock("Any order"),
            new ParagraphBlock(
                "Blocks can be added, removed and moved " +
                "without any changes in the layout code.")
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

                    page.Content().Column(column =>
                    {
                        column.Spacing(15);

                        foreach (var block in blocks)
                            column.Item().Compose(c => Block(c, block));
                    });
                });
            })
            .GenerateImages(x => "dynamic-composition-content-blocks.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });

        void Block(IContainer container, ContentBlock block)
        {
            switch (block)
            {
                case HeadingBlock heading:
                    container.Text(heading.Text).FontSize(28).Bold();
                    break;

                case ParagraphBlock paragraph:
                    container.Text(paragraph.Text);
                    break;

                case QuoteBlock quote:
                    container
                        .BorderLeft(4)
                        .BorderColor(Colors.LightBlue.Darken2)
                        .PaddingLeft(15)
                        .Text(quote.Text)
                        .Italic();
                    break;

                default:
                    throw new NotSupportedException(block.GetType().Name);
            }
        }
    }
}

public abstract record ContentBlock;
public record HeadingBlock(string Text) : ContentBlock;
public record ParagraphBlock(string Text) : ContentBlock;
public record QuoteBlock(string Text) : ContentBlock;
