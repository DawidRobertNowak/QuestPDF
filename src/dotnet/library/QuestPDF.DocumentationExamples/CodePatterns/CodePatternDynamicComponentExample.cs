using QuestPDF.Elements;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternDynamicComponentExample
{
    [Test]
    public void Example()
    {
        var items = Enumerable
            .Range(1, 16)
            .Select(i => new OrderItem($"Product {i}", Price: 10))
            .ToList();

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content().Dynamic(new SubtotalTableComponent(items));
                });
            })
            .GenerateImages(x => $"code-pattern-dynamic-component-subtotals-{x}.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public record OrderItem(string Name, int Price);

public class SubtotalTableComponent(List<OrderItem> items) : IDynamicComponent<int>
{
    // the number of items shown on the previous pages
    public int State { get; set; }

    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        // 1. Measure the header and footer, for now with a sample subtotal
        var header = CreateRow(context, "Product", "Price");
        var footer = CreateRow(context, "Subtotal", "$0");

        var availableHeight = context.AvailableSize.Height
            - header.Size.Height - footer.Size.Height;

        // 2. Add rows until the next one does not fit
        var rows = new List<IDynamicElement>();
        var subtotal = 0;

        foreach (var item in items.Skip(State))
        {
            var row = CreateRow(context, item.Name, $"${item.Price}");

            // Size.Epsilon prevents rounding errors
            if (row.Size.Height > availableHeight + Size.Epsilon)
                break;

            availableHeight -= row.Size.Height;
            subtotal += item.Price;
            rows.Add(row);
        }

        // 3. Create the footer again, with the correct subtotal
        footer = CreateRow(context, "Subtotal", $"${subtotal}");

        // 4. Remember how many rows have been shown
        State += rows.Count;

        var content = context.CreateElement(container => container.Column(column =>
        {
            column.Item().Background(Colors.LightBlue.Lighten4).Element(header);

            foreach (var row in rows)
                column.Item().BorderBottom(1).Element(row);

            column.Item().Background(Colors.Grey.Lighten3).Element(footer);
        }));

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = State < items.Count
        };
    }

    IDynamicElement CreateRow(DynamicContext context, string name, string price)
    {
        return context.CreateElement(container => container
            .Width(context.AvailableSize.Width)
            .Padding(8)
            .Row(row =>
            {
                row.FlexItem().Text(name);
                row.AutoItem().Text(price);
            }));
    }
}
