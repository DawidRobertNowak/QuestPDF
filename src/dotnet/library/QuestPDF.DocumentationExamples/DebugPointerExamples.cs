using QuestPDF.Drawing.Exceptions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace QuestPDF.DocumentationExamples;

public class DebugPointerExamples
{
    [Test]
    public void Example()
    {
        var previousValue = QuestPDF.Settings.EnableDetailedLayoutErrors;

        try
        {
            QuestPDF.Settings.EnableDetailedLayoutErrors = true;

            var document = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);

                    page.Content().Column(column =>
                    {
                        column.Item()
                            .DebugPointer("Product name")
                            .Text("Laptop");

                        column.Item()
                            .DebugPointer("Product image")
                            .Height(2000)
                            .Placeholder();
                    });
                });
            });

            var exception = Assert.Throws<DocumentLayoutException>(() => document.GeneratePdf());
            Assert.That(exception!.Message, Does.Contain("-> Product image"));
            Assert.That(exception.Message, Does.Not.Contain("-> Product name"));
        }
        finally
        {
            QuestPDF.Settings.EnableDetailedLayoutErrors = previousValue;
        }
    }
}
