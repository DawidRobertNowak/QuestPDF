using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class BarcodeExamples
{
    [Test]
    public void BarcodeExample()
    {
        Settings.UseSystemFonts = false;

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(550, 0));
                    page.MaxSize(new PageSize(550, 1000));
                    page.DefaultTextStyle(x => x.FontSize(16));
                    
                    page.Content()
                        .Background(Colors.Grey.Lighten3)
                        .Padding(25)
                        .Row(row =>
                        {
                            const string productId = "1234567";

                            row.Spacing(20);

                            row.FlexItem().AlignMiddle().Text(text =>
                            {
                                text.Span("Product: ").Bold();
                                text.Span("notebook, A5 format\n");

                                text.Span("Product ID: ").Bold();
                                text.Span(productId);
                            });

                            row.AutoItem()
                                .Background(Colors.White)
                                .PaddingVertical(10)
                                .Width(200)
                                .Height(75)
                                .Svg(size =>
                                {
                                    var writer = new ZXing.BarcodeWriterSvg
                                    {
                                        Format = ZXing.BarcodeFormat.EAN_8,
                                        Options = new ZXing.Common.EncodingOptions
                                        {
                                            Width = (int)size.Width,
                                            Height = (int)size.Height
                                        }
                                    };

                                    return writer.Write(productId).Content;
                                });
                        });
                });
            })
            .GenerateImages(x => "barcode.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
    
    [Test]
    public void QRCodeExample()
    {
        Settings.UseSystemFonts = false;

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(550, 0));
                    page.MaxSize(new PageSize(550, 1000)); 
                    page.DefaultTextStyle(x => x.FontSize(16));
                    
                    page.Content()
                        .Background(Colors.Grey.Lighten3)
                        .Padding(25)
                        .Row(row =>
                        {
                            const string url = "https://www.questpdf.com";

                            row.Spacing(20);

                            row.FlexItem().AlignMiddle().Text(text =>
                            {
                                text.Span("Scan the code to open the QuestPDF website or ");
                                text.Hyperlink("use this link", url)
                                    .Underline()
                                    .FontColor(Colors.LightBlue.Darken2);
                                text.Span(".");
                            });

                            row.FixedItem(140)
                                .AspectRatio(1)
                                .Background(Colors.White)
                                .Svg(size =>
                                {
                                    var writer = new ZXing.BarcodeWriterSvg
                                    {
                                        Format = ZXing.BarcodeFormat.QR_CODE,
                                        Options = new ZXing.Common.EncodingOptions
                                        {
                                            Width = (int)size.Width,
                                            Height = (int)size.Height
                                        }
                                    };

                                    return writer.Write(url).Content;
                                });
                        });
                });
            })
            .GenerateImages(x => "qrcode.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}