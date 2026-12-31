using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class DocumentSettingsExamples
{
    [Test]
    public void Example()
    {
        Document
            .Create(document =>
            {
                document.PDFA_Conformance(PDFA_Conformance.PDFA_3B);
                document.ImageCompressionQuality(ImageCompressionQuality.Medium);
                document.ImageRasterDpi(144);

                document.Page(page =>
                {
                    page.Content().Text("Your document content");
                });
            })
            .GeneratePdf("document.pdf");

        Assert.That(File.Exists("document.pdf"));
    }
}
