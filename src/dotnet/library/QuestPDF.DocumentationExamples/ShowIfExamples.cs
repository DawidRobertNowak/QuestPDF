using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ShowIfExamples
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(400);
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Column(column =>
                        {
                            var products = new[]
                            {
                                (Name: "Laptop", IsOnSale: true),
                                (Name: "Keyboard", IsOnSale: false),
                                (Name: "Monitor", IsOnSale: true),
                                (Name: "Headphones", IsOnSale: false)
                            };

                            foreach (var product in products)
                            {
                                column.Item().Border(1).Padding(10).Row(row =>
                                {
                                    row.FlexItem().Text(product.Name);

                                    row.AutoItem()
                                        .ShowIf(product.IsOnSale)
                                        .Text("On sale")
                                        .FontColor(Colors.LightBlue.Darken2);
                                });
                            }
                        });
                });
            })
            .GenerateImages(x => $"show-if.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
