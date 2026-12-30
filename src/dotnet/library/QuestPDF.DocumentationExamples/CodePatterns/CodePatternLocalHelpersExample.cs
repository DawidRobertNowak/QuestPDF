using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples.CodePatterns;

public class CodePatternLocalHelpersExample
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(350, 0));
                    page.MaxSize(new PageSize(350, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(15);

                        column.Item()
                            .Text("Business details")
                            .FontColor(Colors.LightBlue.Darken2)
                            .FontSize(24)
                            .Bold();

                        AddContactItem("phone.svg", "+1 202 555 0100");
                        AddContactItem("email.svg", "contact@example.com");
                        AddContactItem("web.svg", "www.example.com");

                        void AddContactItem(string icon, string label)
                        {
                            column.Item().Row(row =>
                            {
                                row.Spacing(15);
                                row.FixedItem(32).Svg($"Resources/Icons/{icon}");
                                row.FlexItem().AlignMiddle().Text(label);
                            });
                        }
                    });
                });
            })
            .GenerateImages(x => "code-pattern-local-helpers.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
