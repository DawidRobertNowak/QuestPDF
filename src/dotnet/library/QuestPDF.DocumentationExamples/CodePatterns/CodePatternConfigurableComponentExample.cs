using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternConfigurableComponentExample
{
    [Test]
    public void Example()
    {
        var seller = new Address("Seller Company", "12 Factory Street", "London");
        var customer = new Address("Customer Company", "8 Park Avenue", "Oxford");

        var section = new SectionComponent();

        section.Text("Invoice", "12/2026");
        section.Custom("Status").Text("Paid").FontColor(Colors.Green.Darken2).Bold();
        section.Custom("Seller").Component(new AddressComponent(seller));
        section.Custom("Customer").Component(new AddressComponent(customer));

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(450, 0));
                    page.MaxSize(new PageSize(450, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Component(section);
                });
            })
            .GenerateImages(x => "code-pattern-component-configurable.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public class SectionComponent : IComponent
{
    private readonly List<(string Label, IContainer Content)> fields = [];

    public void Text(string label, string text)
    {
        Custom(label).Text(text);
    }

    public IContainer Custom(string label)
    {
        var content = EmptyContainer.Create();
        fields.Add((label, content));
        return content;
    }

    public void Compose(IContainer container)
    {
        container.Column(column =>
        {
            foreach (var field in fields)
            {
                column.Item().Row(row =>
                {
                    row.FixedItem(120)
                        .Border(1, Colors.Grey.Medium)
                        .Background(Colors.Grey.Lighten3)
                        .Padding(10)
                        .Text(field.Label);

                    row.FlexItem()
                        .Border(1, Colors.Grey.Medium)
                        .Padding(10)
                        .Element(field.Content);
                });
            }
        });
    }
}
