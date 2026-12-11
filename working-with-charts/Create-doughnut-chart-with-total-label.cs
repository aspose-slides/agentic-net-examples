// -----------------------------------------------------------------------------
// Example: Create Doughnut Chart with Central Total Label using C#
// 
// Description:
// Demonstrates how to generate a PowerPoint presentation containing a doughnut
// chart with a total value displayed at the center. Uses Aspose.Slides for .NET
// to build the chart, populate data, and add a centered label. The resulting
// PPTX file can be opened in PowerPoint.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Doughnut Chart, Total Label, Chart Automation
// 
// Use Cases:
// - Automate creation of financial or statistical doughnut charts with summary totals.
// - Integrate chart generation into reporting tools or batch processing pipelines.
// - Produce presentation assets programmatically without manual PowerPoint editing.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace DoughnutChartWithTotal
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Create a new presentation
                using (Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation())
                {
                    // Access the first slide
                    Aspose.Slides.ISlide slide = presentation.Slides[0];

                    // Add a doughnut chart
                    Aspose.Slides.Charts.IChart chart = slide.Shapes.AddChart(
                        Aspose.Slides.Charts.ChartType.Doughnut,
                        50f, 50f, 500f, 400f);

                    // Remove default series and categories
                    chart.ChartData.Series.Clear();
                    chart.ChartData.Categories.Clear();

                    // Get the chart data workbook
                    Aspose.Slides.Charts.IChartDataWorkbook workbook = chart.ChartData.ChartDataWorkbook;
                    int worksheetIndex = 0;

                    // Define categories and values
                    string[] categories = new string[] { "Category A", "Category B", "Category C" };
                    double[] values = new double[] { 30.0, 50.0, 20.0 };

                    // Add categories to the chart
                    for (int i = 0; i < categories.Length; i++)
                    {
                        chart.ChartData.Categories.Add(
                            workbook.GetCell(worksheetIndex, i + 1, 0, categories[i]));
                    }

                    // Add a series for the doughnut chart
                    Aspose.Slides.Charts.IChartSeries series = chart.ChartData.Series.Add(
                        workbook.GetCell(worksheetIndex, 0, 1, "Series 1"),
                        Aspose.Slides.Charts.ChartType.Doughnut);

                    // Populate series data points using workbook cells
                    for (int i = 0; i < values.Length; i++)
                    {
                        Aspose.Slides.Charts.IChartDataCell valueCell = workbook.GetCell(
                            worksheetIndex, i + 1, 1, values[i]);
                        series.DataPoints.AddDataPointForDoughnutSeries(valueCell);
                    }

                    // Show percentage values on the doughnut slices
                    series.Labels.DefaultDataLabelFormat.ShowPercentage = true;

                    // Calculate total sum of values
                    double total = 0;
                    foreach (double v in values)
                    {
                        total += v;
                    }

                    // Add a central label (auto shape) to display the total
                    Aspose.Slides.IAutoShape totalLabel = slide.Shapes.AddAutoShape(
                        Aspose.Slides.ShapeType.Rectangle,
                        chart.X + chart.Width / 2 - 50f,
                        chart.Y + chart.Height / 2 - 15f,
                        100f,
                        30f);

                    // Add text frame with the total value
                    Aspose.Slides.ITextFrame textFrame = totalLabel.AddTextFrame(total.ToString());
                    textFrame.TextFrameFormat.CenterText = Aspose.Slides.NullableBool.True;

                    // Save the presentation
                    string outputPath = "DoughnutChartWithTotal.pptx";
                    presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
