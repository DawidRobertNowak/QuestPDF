using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternAddressComponentExample
{
    [Test]
    public void Example()
    {
        var seller = new Address("Seller Company", "12 Factory Street", "London");
        var customer = new Address("Customer Company", "8 Park Avenue", "Oxford");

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
                        row.FlexItem().Component(new AddressComponent(seller));
                        row.FlexItem().Component(new AddressComponent(customer));
                    });
                });
            })
            .GenerateImages(x => "code-pattern-component-address.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}

public record Address(string Company, string Street, string City);

public class AddressComponent(Address address) : IComponent
{
    public void Compose(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Text(address.Company).Bold();
            column.Item().Text(address.Street);
            column.Item().Text(address.City);
        });
    }
}
