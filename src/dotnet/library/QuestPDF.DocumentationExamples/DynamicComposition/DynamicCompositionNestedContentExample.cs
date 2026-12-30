using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.DynamicComposition;

public class DynamicCompositionNestedContentExample
{
    [Test]
    public void Example()
    {
        var catalog = new Category("All products",
            new Category("Electronics",
                new Category("Computers",
                    new Category("Laptops"),
                    new Category("Desktops")),
                new Category("Audio")),
            new Category("Office supplies",
                new Category("Paper"),
                new Category("Pens")));

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(400, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Compose(c => Tree(c, catalog));
                });
            })
            .GenerateImages(x => "dynamic-composition-recursive-content.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });

        void Tree(IContainer container, Category category)
        {
            container.Column(column =>
            {
                column.Spacing(8);
                column.Item().Text(category.Name);

                foreach (var child in category.Children)
                    column.Item().PaddingLeft(25).Compose(c => Tree(c, child));
            });
        }
    }

    public record Category(string Name, params Category[] Children);
}
