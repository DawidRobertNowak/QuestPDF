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

        foreach (var number in Enumerable.Range(1, 3))
            GenerateSampleDocument($"invoice{number}.pdf", $"Invoice {number}", 1);

        DocumentOperation
            .Load("document.pdf")
            .Encrypt(new DocumentEncryption { UserPassword = "password", OwnerPassword = "owner-password" })
            .Save("protected.pdf");

        File.WriteAllText("data.csv", "Product,Price");
        File.WriteAllText("invoice.xml", "<invoice />");
    }

    [Test]
    public void LoadAndSave()
    {
        DocumentOperation
            .Load("document.pdf")
            // changes to the document
            .Save("result.pdf");

        Assert.That(File.Exists("result.pdf"));
    }

    [Test]
    public void InMemory()
    {
        // generate the document without saving it on the disk
        byte[] input = Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.Content().Text("Created in memory");
                });
            })
            .GeneratePdf();

        byte[] output = DocumentOperation
            .Load(input)
            // changes to the document
            .Save();

        Assert.That(output, Is.Not.Empty);
    }

    [Test]
    public void LoadProtected()
    {
        DocumentOperation
            .Load("protected.pdf", password: "password")
            // changes to the document
            .Save("result.pdf");

        Assert.That(File.Exists("result.pdf"));
    }

    [Test]
    public void TakePages()
    {
        DocumentOperation
            .Load("document.pdf", "1,3,5-10")
            .Save("selected.pdf");

        Assert.That(File.Exists("selected.pdf"));
    }

    [Test]
    public void Linearize()
    {
        DocumentOperation
            .Load("document.pdf")
            .Linearize()
            .Save("web-optimized.pdf");

        Assert.That(File.Exists("web-optimized.pdf"));
    }

    [Test]
    public void Merge()
    {
        DocumentOperation
            .Load("document.pdf")
            .Merge("terms.pdf")            // all pages
            .Merge("appendix.pdf", "1,3")  // only selected pages
            .Save("merged.pdf");

        Assert.That(File.Exists("merged.pdf"));
    }

    [Test]
    public void MergeMany()
    {
        string[] files = ["invoice1.pdf", "invoice2.pdf", "invoice3.pdf"];

        // load the first file
        var operation = DocumentOperation.Load(files[0]);

        // add the remaining ones
        foreach (var file in files.Skip(1))
            operation.Merge(file);

        operation.Save("invoices.pdf");

        Assert.That(File.Exists("invoices.pdf"));
    }

    [Test]
    public void OverlayAndUnderlay()
    {
        // on top of the content
        DocumentOperation
            .Load("document.pdf")
            .AddOverlay("watermark.pdf")
            .Save("with-overlay.pdf");

        // beneath the content
        DocumentOperation
            .Load("document.pdf")
            .AddUnderlay("watermark.pdf")
            .Save("with-underlay.pdf");

        Assert.That(File.Exists("with-underlay.pdf"));
    }

    [Test]
    public void OverlayOptions()
    {
        DocumentOperation
            .Load("document.pdf")
            .AddOverlay(new DocumentOverlay
            {
                FilePath = "watermark.pdf",
                TargetPages = "2-z"
            })
            .Save("with-watermark.pdf");

        Assert.That(File.Exists("with-watermark.pdf"));
    }

    [Test]
    public void Encrypt()
    {
        DocumentOperation
            .Load("document.pdf")
            .Encrypt(new DocumentEncryption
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
            .Load("protected.pdf", password: "password")
            .Decrypt()
            .Save("decrypted.pdf");

        Assert.That(File.Exists("decrypted.pdf"));
    }

    [Test]
    public void RemoveSignatures()
    {
        DocumentOperation
            .Load("document.pdf")
            .RemoveSignatures()
            .Save("unsigned.pdf");

        Assert.That(File.Exists("unsigned.pdf"));
    }

    [Test]
    public void Attachment()
    {
        DocumentOperation
            .Load("document.pdf")
            .AddAttachment(new DocumentAttachment
            {
                FilePath = "data.csv",
                Description = "Source data of the report"
            })
            .Save("with-attachment.pdf");

        Assert.That(File.Exists("with-attachment.pdf"));
    }

    [Test]
    public void AttachmentPdfA()
    {
        // step 1: generate a document that complies with PDF/A-3b
        Document
            .Create(document =>
            {
                document.PDFA_Conformance(PDFA_Conformance.PDFA_3B);

                document.Page(page =>
                {
                    page.Content().Text("Invoice");
                });
            })
            .GeneratePdf("invoice.pdf");

        // step 2: attach the file and describe its relationship
        DocumentOperation
            .Load("invoice.pdf")
            .AddAttachment(new DocumentAttachment
            {
                FilePath = "invoice.xml",
                Description = "Invoice data",
                Relationship = DocumentAttachmentRelationship.Alternative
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
                document.PDFA_Conformance(PDFA_Conformance.PDFA_3B);

                document.Page(page =>
                {
                    page.Content().Text("Your invoice content");
                });
            })
            .GeneratePdf("invoice.pdf");

        // step 2: extend its metadata
        var metadata = @"
            <rdf:Description rdf:about='' xmlns:custom='http://example.com/custom'>
                <custom:Value>Example metadata</custom:Value>
            </rdf:Description>";

        DocumentOperation
            .Load("invoice.pdf")
            .ExtendMetadata(metadata)
            .Save("with-metadata.pdf");

        Assert.That(File.Exists("with-metadata.pdf"));
    }

    [Test]
    public void Combined()
    {
        DocumentOperation
            .Load("document.pdf", "1-5")  // select the first five pages
            .Merge("appendix.pdf")        // append all pages of another file
            .AddOverlay("watermark.pdf")  // draw the watermark on every page
            .AddAttachment(new DocumentAttachment
            {
                FilePath = "data.csv"  // include a file inside the PDF
            })
            .Encrypt(new DocumentEncryption
            {
                AllowContentExtraction = false  // forbid copying text and graphics
            })
            .Linearize()  // optimize for viewing online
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
                        // rotate the text around the center of the page
                        .TranslateX(150)
                        .TranslateY(125)
                        .Rotate(-38)
                        .TranslateX(-200)
                        .TranslateY(-60)
                        .Unconstrained()
                        .Width(400)
                        .Height(120)
                        .AlignCenter()
                        .AlignMiddle()
                        .Text("DRAFT")
                        .FontSize(92)
                        .Bold()
                        .FontColor(Colors.LightBlue.Lighten3);
                });
            })
            .GeneratePdf(fileName);
    }
}
