using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestPDF.DocumentationExamples;

public class ChartExamples
{
    [Test]
    public void PieChartExample()
    {
        Settings.UseSystemFonts = false;

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(350, 0));
                    page.MaxSize(new PageSize(350, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Item()
                            .Text("Generated documents\nby type [%]")
                            .AlignCenter()
                            .Bold();

                        column.Item().AspectRatio(1).Svg(size =>
                        {
                            using var plot = new ScottPlot.Plot();

                            var pie = plot.Add.Pie([
                                CreateSlice("Certificates", 8, Colors.Grey.Lighten1),
                                CreateSlice("Contracts", 12, Colors.LightBlue.Lighten2),
                                CreateSlice("Reports", 30, Colors.LightBlue.Darken2),
                                CreateSlice("Labels", 12, Colors.Grey.Darken1),
                                CreateSlice("Invoices", 38, Colors.Indigo.Darken4)
                            ]);

                            pie.DonutFraction = 0.5;
                            pie.SliceLabelDistance = 1.5;
                            pie.LineColor = ScottPlot.Colors.White;
                            pie.LineWidth = 3;

                            plot.Axes.Frameless();
                            plot.HideGrid();

                            return plot.GetSvgXml((int)size.Width, (int)size.Height);
                        });

                        ScottPlot.PieSlice CreateSlice(string label, int value, Color color)
                        {
                            return new ScottPlot.PieSlice
                            {
                                Label = label,
                                LabelStyle = { FontSize = 16 },
                                Value = value,
                                FillColor = new ScottPlot.Color(color.Hex)
                            };
                        }
                    });
                });
            })
            .GenerateImages(x => "chart-pie.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
    
    [Test]
    public void BarExample()
    {
        Settings.UseSystemFonts = false;

        Document
            .Create(document =>
            {
                document.Page(page =>
                {
                    page.MinSize(new PageSize(650, 0));
                    page.MaxSize(new PageSize(650, 1000));
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Margin(25);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item()
                            .Text("Documents generated per month")
                            .AlignCenter()
                            .Bold();

                        column.Item().AspectRatio(2).Svg(size =>
                        {
                            double[] positions = [1, 2, 3, 4, 5, 6, 7, 8];
                            double[] values = [120, 150, 135, 180, 210, 195, 240, 285];

                            string[] labels =
                            [
                                "Jan", "Feb", "Mar", "Apr",
                                "May", "Jun", "Jul", "Aug"
                            ];

                            using var plot = new ScottPlot.Plot();

                            foreach (var bar in plot.Add.Bars(positions, values).Bars)
                            {
                                bar.FillColor = new ScottPlot.Color(Colors.LightBlue.Darken2.Hex);
                                bar.LineWidth = 0;
                            }

                            plot.Axes.Bottom.SetTicks(positions, labels);
                            plot.Axes.Bottom.TickLabelStyle.FontSize = 16;
                            plot.Axes.Left.TickLabelStyle.FontSize = 16;
                            plot.Axes.Margins(bottom: 0);
                            plot.Grid.XAxisStyle.IsVisible = false;

                            return plot.GetSvgXml((int)size.Width, (int)size.Height);
                        });
                    });
                });
            })
            .GenerateImages(x => "chart-bars.webp", new ImageGenerationSettings() { ImageFormat = ImageFormat.Webp, ImageCompressionQuality = ImageCompressionQuality.Best, RasterDpi = 144 });
    }
}