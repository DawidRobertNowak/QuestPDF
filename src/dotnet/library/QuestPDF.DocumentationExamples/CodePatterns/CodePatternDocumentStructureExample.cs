using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternDocumentStructureExample
{
    [Test]
    public void Example()
    {
        new AnnualReport()
            .CreateDocument()
            .GenerateImages(x => $"code-pattern-document-structure-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void Parameters()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(450, 0));
                    page.MaxSize(new PageSize(450, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Row(row =>
                    {
                        row.FlexItem().Compose(c =>
                            Address(c, "From", "12 Long Street", "Kraków"));

                        row.FlexItem().Compose(c =>
                            Address(c, "To", "5 Garden Square", "London"));

                        void Address(
                            IContainer container, string title, string street, string city)
                        {
                            container.Column(column =>
                            {
                                column.Item().Text(title).Bold();
                                column.Item().Text(street);
                                column.Item().Text(city);
                            });
                        }
                    });
                });
            })
            .GenerateImages(x => "code-pattern-document-structure-parameters.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public class AnnualReport
{
    public Document CreateDocument()
    {
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A5);
            page.Margin(35);
            page.DefaultTextStyle(x => x.FontSize(16));

            page.Content().Column(column =>
            {
                column.Item().Compose(TitlePage);
                column.Item().PageBreak();
                column.Item().Compose(Summary);
                column.Item().PageBreak();
                column.Item().Compose(Details);
            });

            page.Footer().Compose(PageNumber);
        }));
    }

    private void TitlePage(IContainer container)
    {
        container
            .Extend()
            .AlignMiddle()
            .Text("Annual report")
            .AlignCenter()
            .FontColor(Colors.LightBlue.Darken2)
            .FontSize(48)
            .Bold();
    }

    private void Summary(IContainer container)
    {
        container
            .Background(Colors.LightBlue.Lighten4)
            .Padding(20)
            .Column(column =>
            {
                column.Spacing(10);
                column.Item().Text("Summary").FontSize(24).Bold();
                column.Item().Text(Placeholders.LoremIpsum());
            });
    }

    private void Details(IContainer container)
    {
        string[] quarters = ["Winter", "Spring", "Summer", "Autumn"];

        container.Column(column =>
        {
            column.Spacing(10);
            column.Item().Text("Details").FontSize(24).Bold();

            foreach (var quarter in quarters)
            {
                column.Item().Text(quarter).FontSize(20);
                column.Item().Text(Placeholders.LoremIpsum());
            }
        });
    }

    private void PageNumber(IContainer container)
    {
        container.AlignCenter().Text(text => text.CurrentPageNumber());
    }
}
