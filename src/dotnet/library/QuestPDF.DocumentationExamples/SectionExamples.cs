using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class SectionExamples
{
    [Test]
    public void Example()
    {
        var result = Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A5.Landscape());
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content().Column(column =>
                    {
                        (string Name, string Meaning)[] terms =
                        [
                            ("Array",
                                "A data structure that stores a fixed-size " +
                                "sequence of elements, all of the same type, in a " +
                                "contiguous block of memory. Arrays allow quick " +
                                "access to elements using an index and are " +
                                "commonly used to manage collections of data."),
                            ("Bit",
                                "The smallest unit of data in computing, " +
                                "representing either a 0 or a 1. Multiple bits " +
                                "are combined to form bytes, which are used to " +
                                "store larger data values."),
                            ("Byte",
                                "A unit of digital information that consists of 8 " +
                                "bits. A byte is commonly used to store a single " +
                                "character of text, such as a letter or a number, " +
                                "in computer memory.")
                        ];

                        column.Item().Text("Glossary").FontSize(32);

                        foreach (var term in terms)
                        {
                            column.Item()
                                .SectionLink(term.Name)
                                .Text(term.Name)
                                .FontColor(Colors.LightBlue.Darken2)
                                .Underline();
                        }

                        foreach (var term in terms)
                        {
                            column.Item().PageBreak();

                            column.Item().Section(term.Name).Text(text =>
                            {
                                text.Span(term.Name + "\n").FontSize(32);
                                text.Span(term.Meaning);
                            });
                        }
                    });
                });
            });

        result.GeneratePdf("section.pdf");
        result.GenerateImages(x => $"section-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void TableOfContents()
    {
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
                        string[] chapters = ["Introduction", "Research", "Summary"];

                        column.Spacing(10);

                        foreach (var chapter in chapters)
                        {
                            column.Item().SectionLink(chapter).Row(row =>
                            {
                                row.Spacing(5);

                                row.AutoItem().MaxWidth(350).Text(chapter);

                                row.FlexItem()
                                    .AlignBottom()
                                    .PaddingBottom(5)
                                    .LineHorizontal(1.5f)
                                    .LineDashPattern([1.5f, 4.5f]);

                                row.AutoItem().AlignBottom().Text(text =>
                                {
                                    text.BeginPageNumberOfSection(chapter);
                                });
                            });
                        }

                        foreach (var chapter in chapters)
                        {
                            column.Item().PageBreak();
                            column.Item().Section(chapter).Text(chapter).FontSize(32);
                        }
                    });
                });
            })
            .GenerateImages(x => $"section-table-of-contents-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
