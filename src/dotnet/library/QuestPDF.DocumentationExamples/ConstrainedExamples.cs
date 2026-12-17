using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ConstrainedExamples
{
    [Test]
    public void WidthExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Width(400)
                        .Border(1, Colors.LightBlue.Darken3)
                        .Padding(25)
                        .Column(column =>
                        {
                            column.Spacing(15);

                            column.Item()
                                .AlignLeft()
                                .MinWidth(200)
                                .Background(Colors.Grey.Lighten3)
                                .Text("Short text");

                            column.Item()
                                .AlignLeft()
                                .MinWidth(200)
                                .Background(Colors.Grey.Lighten3)
                                .Text("This text is wider than 200 points");

                            column.Item()
                                .AlignLeft()
                                .MaxWidth(200)
                                .Background(Colors.Grey.Lighten3)
                                .Text("Short text");

                            column.Item()
                                .MaxWidth(200)
                                .Background(Colors.Grey.Lighten3)
                                .Text("This text is wider than 200 points");
                        });
                });
            })
            .GenerateImages(x => "width.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
    
    [Test]
    public void HeightExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(650, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content()
                        .Height(250)
                        .Border(1, Colors.LightBlue.Darken3)
                        .Padding(25)
                        .Row(row =>
                        {
                            row.Spacing(15);

                            row.FlexItem()
                                .AlignTop()
                                .MinHeight(100)
                                .Background(Colors.Grey.Lighten3)
                                .Text("Short text");

                            row.FlexItem()
                                .AlignTop()
                                .MinHeight(100)
                                .Background(Colors.Grey.Lighten3)
                                .Text("This long text needs more than 100 points of height");

                            row.FlexItem()
                                .AlignTop()
                                .MaxHeight(100)
                                .Background(Colors.Grey.Lighten3)
                                .Text("Short text");

                            row.FlexItem()
                                // no AlignTop()
                                .MaxHeight(100)
                                .Background(Colors.Grey.Lighten3)
                                .Text("Stretched by the row");
                        });
                });
            })
            .GenerateImages(x => "height.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}