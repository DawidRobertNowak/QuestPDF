using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

static class MapboxClient
{
    private const string BaseUrl =
        "https://api.mapbox.com/styles/v1/mapbox/streets-v12/static";

    private static readonly HttpClient HttpClient = new();

    public static Task<byte[]> FetchMapAsync(
        double longitude,
        double latitude,
        double zoom,
        int width,
        int height)
    {
        var token = Environment
            .GetEnvironmentVariable("MAPBOX_ACCESS_TOKEN");

        // decimal numbers need a dot in every system language
        var position = FormattableString.Invariant(
            $"{longitude},{latitude},{zoom}");
        var size = $"{width}x{height}@2x";

        return HttpClient.GetByteArrayAsync(
            $"{BaseUrl}/{position}/{size}?access_token={token}");
    }
}

public class MapExample
{
    [Test]
    [Ignore("Requires Mapbox access token")]
    public async Task SimpleExample()
    {
        var map = await MapboxClient.FetchMapAsync(
            longitude: 19.9376,
            latitude: 50.0616,
            zoom: 10,
            width: 500,
            height: 400);
        
        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.ContinuousSize(550);
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Item().Text("Map of Kraków").FontSize(20).Bold();
                        column.Item()
                            .Text("Capital of Lesser Poland Voivodeship")
                            .FontSize(16)
                            .Light();

                        column.Item().PaddingTop(15).Image(map);
                    });
                });
            })
            .GenerateImages(x => "map.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.VeryHigh, RasterDpi = 144 });
    }
}