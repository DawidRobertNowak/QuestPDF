using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class RotateExamples
{
    [Test]
    public void RotateLayoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Row(row =>
                        {
                            row.AutoItem()
                                .Background(Colors.LightBlue.Darken3)
                                .RotateLayoutCounterclockwise()
                                .Padding(5)
                                .AlignCenter()
                                .Text("Definition")
                                .FontColor(Colors.White);

                            row.FlexItem()
                                .Background(Colors.Grey.Lighten2)
                                .Padding(15)
                                .Text("A variable is a named storage location in memory that holds a value.");
                        });
                });
            })
            .GenerateImages(x => "rotate-layout.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void RotateLayoutWithoutExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(400, 1000));
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Row(row =>
                        {
                            row.AutoItem()
                                .Background(Colors.LightBlue.Darken3)
                                .Padding(5)
                                .AlignCenter()
                                .Text("Definition")
                                .FontColor(Colors.White);

                            row.FlexItem()
                                .Background(Colors.Grey.Lighten2)
                                .Padding(15)
                                .Text("A variable is a named storage location in memory that holds a value.");
                        });
                });
            })
            .GenerateImages(x => "rotate-layout-without.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }

    [Test]
    public void RotateAngleExample()
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(0, 0));
                    page.MaxSize(new PageSize(1000, 1000));
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(20));

                    page.Content()
                        .Border(1, Colors.LightBlue.Darken3)
                        .ZIndex(1) // puts the border behind the grey box
                        .Rotate(15)
                        .Background(Colors.Grey.Lighten2)
                        .Padding(20)
                        .Text("Rotated content");
                });
            })
            .GenerateImages(x => "rotate-angle.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}
