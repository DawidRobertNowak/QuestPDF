using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ZugferdExamples
{
    [SetUp]
    public void CreateSourceFiles()
    {
        File.WriteAllText("factur-x.xml", "<invoice />");
        File.Copy("Resources/zugferd-metadata.xml", "zugferd-metadata.xml", overwrite: true);
    }

    [Test]
    public void Example()
    {
        // step 1: generate the invoice as a PDF/A-3b document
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

        // step 2: attach the invoice data and describe it in the metadata
        DocumentOperation
            .Load("invoice.pdf")
            .AddAttachment(new DocumentAttachment
            {
                FilePath = "factur-x.xml",
                MimeType = "text/xml",
                Description = "Invoice data",
                Relationship = DocumentAttachmentRelationship.Alternative
            })
            .ExtendMetadata(File.ReadAllText("zugferd-metadata.xml"))
            .Save("zugferd-invoice.pdf");

        Assert.That(File.Exists("zugferd-invoice.pdf"));
    }
}
