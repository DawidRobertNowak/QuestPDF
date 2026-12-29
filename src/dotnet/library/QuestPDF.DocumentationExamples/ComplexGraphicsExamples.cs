using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ComplexGraphicsExamples
{
    [Test]
    public void SlantedHeader()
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

                    page.Content()
                        .BackgroundLayer(layer => layer.Svg(size =>
                        {
                            return FormattableString.Invariant($"""
                                <svg viewBox="0 0 {size.Width} {size.Height}">
                                    <path
                                        d="M 0 0
                                           H {size.Width}
                                           V {size.Height - 30}
                                           L 0 {size.Height}
                                           Z"
                                        fill="{Colors.LightBlue.Darken2}" />
                                </svg>
                                """);
                        }))
                        .Padding(20)
                        .PaddingBottom(30)
                        .Text("Annual report")
                        .FontColor(Colors.White)
                        .FontSize(28)
                        .Bold();
                });
            })
            .GenerateImages(x => "complex-graphics-slanted-header.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }

    [Test]
    public void OrderStatus()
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

                    page.Content().Row(row =>
                    {
                        AddStep("Ordered", Colors.LightBlue.Darken2);
                        AddStep("Shipped", Colors.LightBlue.Darken2);
                        AddStep("Delivered", Colors.Grey.Darken1);

                        void AddStep(string label, Color color)
                        {
                            row.FlexItem()
                                .BackgroundLayer(layer =>
                                    layer.Svg(size => CreateArrow(size, color)))
                                .PaddingVertical(10)
                                .AlignCenter()
                                .Text(label)
                                .FontColor(Colors.White)
                                .FontSize(16);
                        }

                        string CreateArrow(Size size, Color color)
                        {
                            const int tip = 15;

                            return FormattableString.Invariant($"""
                                <svg viewBox="0 0 {size.Width} {size.Height}">
                                    <path
                                        d="M 0 0
                                           H {size.Width - tip}
                                           L {size.Width} {size.Height / 2}
                                           L {size.Width - tip} {size.Height}
                                           H 0
                                           L {tip} {size.Height / 2}
                                           Z"
                                        fill="{color}" />
                                </svg>
                                """);
                        }
                    });
                });
            })
            .GenerateImages(x => "complex-graphics-order-status.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}
