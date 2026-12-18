using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class RepeatExamples
{
    [Test]
    public void WithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(29));

                    page.Content()
                        .Column(column =>
                        {
                            var terms = new[]
                            {
                                ("Algorithm",
                                    "A precise set of instructions for solving "
                                    + "a problem or performing a computation."),
                                ("Bug",
                                    "An error or flaw in a program that causes it "
                                    + "to produce incorrect or unexpected results."),
                                ("Variable",
                                    "A named storage location in memory that holds "
                                    + "a value, which can change during execution."),
                                ("Compilation",
                                    "The process of transforming source code into "
                                    + "machine code that a computer can execute."),
                                ("Function",
                                    "A reusable block of code that performs a "
                                    + "specific task and can return a result.")
                            };

                            column.Item().PaddingBottom(20)
                                .Text("Terms and their definitions:").Bold();

                            foreach (var (term, definition) in terms)
                            {
                                column.Item().Row(row =>
                                {
                                    row.FlexItem(2)
                                        .Background(Colors.LightBlue.Lighten5)
                                        .Border(1).Padding(10)
                                        .Text(term);

                                    row.FlexItem(3)
                                        .Border(1).Padding(10)
                                        .Text(definition);
                                });
                            }
                        });
                });
            })
            .GenerateImages(x => $"repeat-without-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }

    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(29));

                    page.Content()
                        .Column(column =>
                        {
                            var terms = new[]
                            {
                                ("Algorithm",
                                    "A precise set of instructions for solving "
                                    + "a problem or performing a computation."),
                                ("Bug",
                                    "An error or flaw in a program that causes it "
                                    + "to produce incorrect or unexpected results."),
                                ("Variable",
                                    "A named storage location in memory that holds "
                                    + "a value, which can change during execution."),
                                ("Compilation",
                                    "The process of transforming source code into "
                                    + "machine code that a computer can execute."),
                                ("Function",
                                    "A reusable block of code that performs a "
                                    + "specific task and can return a result.")
                            };

                            column.Item().PaddingBottom(20)
                                .Text("Terms and their definitions:").Bold();

                            foreach (var (term, definition) in terms)
                            {
                                column.Item().Row(row =>
                                {
                                    row.FlexItem(2)
                                        .Background(Colors.LightBlue.Lighten5)
                                        .Border(1).Padding(10)
                                        .Repeat()
                                        .Text(term);

                                    row.FlexItem(3)
                                        .Border(1).Padding(10)
                                        .Text(definition);
                                });
                            }
                        });
                });
            })
            .GenerateImages(x => $"repeat-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 72 });
    }
}
