using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class OutputFormatsExamples
{
    [Test]
    public void Pdf()
    {
        var document = Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Content().Text("Your invoice content");
            });
        });

        // save to a file
        document.GeneratePdf("document.pdf");

        // return as a byte array
        byte[] pdf = document.GeneratePdf();

        // write to a stream
        using var stream = new MemoryStream();
        document.GeneratePdf(stream);

        Assert.That(pdf, Is.Not.Empty);
        Assert.That(stream.Length, Is.GreaterThan(0));
        Assert.That(File.Exists("document.pdf"));
    }

    [Test]
    public void Svg()
    {
        var document = Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Content().Text("Your invoice content");
            });
        });

        ICollection<string> svgPages = document.GenerateSvg();

        var pageNumber = 1;

        foreach (var svgPage in svgPages)
        {
            File.WriteAllText($"page{pageNumber}.svg", svgPage);
            pageNumber++;
        }

        Assert.That(File.Exists("page1.svg"));
    }

    [Test]
    public void Images()
    {
        var document = Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Content().Text("Your invoice content");
            });
        });

        // save to files: image0.png, image1.png, ...
        document.GenerateImages(imageIndex => $"image{imageIndex}.png");

        // return as byte arrays
        IEnumerable<byte[]> images = document.GenerateImages();

        Assert.That(images.Count(), Is.EqualTo(1));
        Assert.That(File.Exists("image0.png"));
    }

    [Test]
    public void ImageSettings()
    {
        var document = Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Content().Text("Your invoice content");
            });
        });

        var settings = new ImageGenerationSettings
        {
            ImageFormat = ImageFormat.Jpeg,
            ImageCompressionQuality = ImageCompressionQuality.Medium,
            RasterDpi = 144
        };

        document.GenerateImages(imageIndex => $"image{imageIndex}.jpg", settings);

        Assert.That(File.Exists("image0.jpg"));
    }
}
