using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

[TestFixture]
public class DocumentOperationExamples
{
    [SetUp]
    public void CreateSourceFiles()
    {
        GenerateSampleDocument("document.pdf", "Document", 10);
        GenerateSampleDocument("terms.pdf", "Terms", 2);
        GenerateSampleDocument("appendix.pdf", "Appendix", 3);
        GenerateWatermark("watermark.pdf");

        DocumentOperation
            .LoadFile("document.pdf")
            .Encrypt(new DocumentOperation.Encryption256Bit { UserPassword = "password", OwnerPassword = "owner-password" })
            .Save("protected.pdf");

        File.WriteAllText("data.csv", "Product,Price");
        File.WriteAllText("invoice.xml", "<invoice />");
    }

    [Test]
    public void LoadAndSave()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .TakePages("1-3")
            .Save("selected.pdf");

        Assert.That(File.Exists("selected.pdf"));
    }

    [Test]
    public void LoadProtected()
    {
        DocumentOperation
            .LoadFile("protected.pdf", "password")
            .TakePages("1-3")
            .Save("selected.pdf");

        Assert.That(File.Exists("selected.pdf"));
    }

    [Test]
    public void TakePages()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .TakePages("1,3,5-10")
            .Save("selected.pdf");

        Assert.That(File.Exists("selected.pdf"));
    }

    [Test]
    public void Linearize()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .Linearize()
            .Save("web-optimized.pdf");

        Assert.That(File.Exists("web-optimized.pdf"));
    }

    [Test]
    public void Merge()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .MergeFile("terms.pdf")
            .MergeFile("appendix.pdf")
            .Save("merged.pdf");

        Assert.That(File.Exists("merged.pdf"));
    }

    [Test]
    public void MergeSelected()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .TakePages("1-5")
            .MergeFile("appendix.pdf", "1,3")
            .Save("merged.pdf");

        Assert.That(File.Exists("merged.pdf"));
    }

    [Test]
    public void Overlay()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .OverlayFile(new DocumentOperation.LayerConfiguration
            {
                FilePath = "watermark.pdf",
                RepeatSourcePages = "1"
            })
            .Save("with-watermark.pdf");

        Assert.That(File.Exists("with-watermark.pdf"));
    }

    [Test]
    public void Encrypt()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .Encrypt(new DocumentOperation.Encryption256Bit
            {
                UserPassword = "user-password",
                OwnerPassword = "owner-password",
                AllowPrinting = false,
                AllowContentExtraction = false
            })
            .Save("encrypted.pdf");

        Assert.That(File.Exists("encrypted.pdf"));
    }

    [Test]
    public void Decrypt()
    {
        DocumentOperation
            .LoadFile("protected.pdf", "password")
            .Decrypt()
            .Save("decrypted.pdf");

        Assert.That(File.Exists("decrypted.pdf"));
    }

    [Test]
    public void RemoveRestrictions()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .RemoveRestrictions()
            .Save("unrestricted.pdf");

        Assert.That(File.Exists("unrestricted.pdf"));
    }

    [Test]
    public void Attachment()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .AddAttachment(new DocumentOperation.DocumentAttachment
            {
                FilePath = "data.csv",
                Description = "Supporting data table"
            })
            .Save("with-attachment.pdf");

        Assert.That(File.Exists("with-attachment.pdf"));
    }

    [Test]
    public void AttachmentPdfA()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .AddAttachment(new DocumentOperation.DocumentAttachment
            {
                FilePath = "invoice.xml",
                Description = "Invoice data",
                Relationship = DocumentOperation.DocumentAttachmentRelationship.Alternative
            })
            .Save("with-attachment.pdf");

        Assert.That(File.Exists("with-attachment.pdf"));
    }

    [Test]
    public void ExtendMetadata()
    {
        // step 1: generate a document that complies with PDF/A-3b
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Content().Text("Your invoice content");
                });
            })
            .WithSettings(new DocumentSettings
            {
                PDFA_Conformance = PDFA_Conformance.PDFA_3B
            })
            .GeneratePdf("invoice.pdf");

        // step 2: extend its metadata
        var metadata = @"
            <custom:Metadata xmlns:custom='http://example.com/custom'>
                <custom:Value>Example metadata</custom:Value>
            </custom:Metadata>";

        DocumentOperation
            .LoadFile("invoice.pdf")
            .ExtendMetadata(metadata)
            .Save("with-metadata.pdf");

        Assert.That(File.Exists("with-metadata.pdf"));
    }

    [Test]
    public void Combined()
    {
        DocumentOperation
            .LoadFile("document.pdf")
            .TakePages("1-5")
            .MergeFile("appendix.pdf")
            .OverlayFile(new DocumentOperation.LayerConfiguration
            {
                FilePath = "watermark.pdf",
                RepeatSourcePages = "1"
            })
            .AddAttachment(new DocumentOperation.DocumentAttachment
            {
                FilePath = "data.csv"
            })
            .Encrypt(new DocumentOperation.Encryption256Bit
            {
                OwnerPassword = "owner-password",
                AllowContentExtraction = false
            })
            .Linearize()
            .Save("final.pdf");

        Assert.That(File.Exists("final.pdf"));
    }

    private static void GenerateSampleDocument(string fileName, string title, int numberOfPages)
    {
        Document
            .Create(document =>
            {
                foreach (var pageNumber in Enumerable.Range(1, numberOfPages))
                {
                    document.Page(page =>
                    {
                        page.Size(300, 250);
                        page.Margin(25);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Header().Text($"{title}, page {pageNumber}").FontSize(18).Bold();
                        page.Content().PaddingTop(10).Text(Placeholders.LoremIpsum());
                    });
                }
            })
            .GeneratePdf(fileName);
    }

    private static void GenerateWatermark(string fileName)
    {
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(300, 250);

                    page.Content()
                        .AlignCenter()
                        .AlignMiddle()
                        .Text("DRAFT")
                        .FontSize(72)
                        .Bold()
                        .FontColor(Colors.LightBlue.Darken2.WithOpacity(0.35f));
                });
            })
            .GeneratePdf(fileName);
    }
}
