using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternDocumentStructureExample
{
    [Test]
    public void Example()
    {
        new MultiSectionReport()
            .CreateDocument()
            .GenerateImages(x => $"code-pattern-document-structure-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void Parameters()
    {
        new MultiSectionReportWithParameters()
            .CreateDocument()
            .GenerateImages(x => $"code-pattern-document-structure-parameters-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public class MultiSectionReport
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
                column.Item().Compose(RedSection);
                column.Item().PageBreak();
                column.Item().Compose(GreenSection);
            });

            page.Footer().Compose(PageNumber);
        }));
    }

    private void TitlePage(IContainer container)
    {
        container
            .Extend()
            .AlignMiddle()
            .Text("Multi-section report")
            .AlignCenter()
            .FontSize(48)
            .Bold();
    }

    private void RedSection(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            column.Item()
                .Background(Colors.Red.Lighten3)
                .Padding(10)
                .Text("Red section")
                .FontSize(24)
                .Bold();

            column.Item().Text(Placeholders.LoremIpsum());

            column.Item().Inlined(inlined =>
            {
                inlined.Spacing(15);

                for (var i = 0; i < 6; i++)
                {
                    inlined.Item()
                        .Width(106)
                        .Height(75)
                        .Background(Colors.Red.Lighten3);
                }
            });
        });
    }

    private void GreenSection(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            column.Item()
                .Background(Colors.Green.Lighten3)
                .Padding(10)
                .Text("Green section")
                .FontSize(24)
                .Bold();

            column.Item().Text(Placeholders.LoremIpsum());

            column.Item().Inlined(inlined =>
            {
                inlined.Spacing(15);

                for (var i = 0; i < 12; i++)
                {
                    inlined.Item()
                        .Width(106)
                        .Height(75)
                        .Background(Colors.Green.Lighten3);
                }
            });
        });
    }

    private void PageNumber(IContainer container)
    {
        container.AlignCenter().Text(text => text.CurrentPageNumber());
    }
}

public class MultiSectionReportWithParameters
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
                column.Item().Compose(c => Section(c, "Red", Colors.Red.Lighten3, 6));
                column.Item().PageBreak();
                column.Item().Compose(c => Section(c, "Green", Colors.Green.Lighten3, 12));
                column.Item().PageBreak();
                column.Item().Compose(c => Section(c, "Blue", Colors.Blue.Lighten3, 6));
                column.Item().PageBreak();
                column.Item().Compose(c => Section(c, "Yellow", Colors.Yellow.Lighten3, 3));
            });

            page.Footer().Compose(PageNumber);
        }));
    }

    private void TitlePage(IContainer container)
    {
        container
            .Extend()
            .AlignMiddle()
            .Text("Multi-section report")
            .AlignCenter()
            .FontSize(48)
            .Bold();
    }

    private void Section(
        IContainer container, string name, Color color, int boxes)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            column.Item()
                .Background(color)
                .Padding(10)
                .Text($"{name} section")
                .FontSize(24)
                .Bold();

            column.Item().Text(Placeholders.LoremIpsum());

            column.Item().Inlined(inlined =>
            {
                inlined.Spacing(15);

                for (var i = 0; i < boxes; i++)
                {
                    inlined.Item()
                        .Width(106)
                        .Height(75)
                        .Background(color);
                }
            });
        });
    }

    private void PageNumber(IContainer container)
    {
        container.AlignCenter().Text(text => text.CurrentPageNumber());
    }
}
