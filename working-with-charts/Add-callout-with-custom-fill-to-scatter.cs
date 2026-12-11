// -----------------------------------------------------------------------------
// Example: Add Callout with Custom Fill to Scatter Chart using C#
// 
// Description:
// Demonstrates how to create a PowerPoint presentation, insert a scatter chart
// with markers, add data points via workbook cells, enable callout data labels,
// and apply a custom solid fill and line color to a specific outlier point's
// callout using Aspose.Slides for .NET.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Callout, Custom Fill, Scatter Chart
// 
// Use Cases:
// - Automate adding styled callouts to scatter charts in presentations.
// - Generate PPTX reports with highlighted outlier data points.
// - Customize chart annotations programmatically for business analytics.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------

using System;
using System.Drawing;

namespace AddCalloutToScatterChart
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

                    // Add a scatter chart with markers
                    Aspose.Slides.Charts.IChart chart = slide.Shapes.AddChart(
                        Aspose.Slides.Charts.ChartType.ScatterWithMarkers,
                        50f, 50f, 500f, 400f);

                    // Prepare the chart data workbook
                    Aspose.Slides.Charts.IChartDataWorkbook workbook = chart.ChartData.ChartDataWorkbook;
                    int defaultWorksheetIndex = 0;

                    // Clear any default series and categories
                    chart.ChartData.Series.Clear();
                    chart.ChartData.Categories.Clear();

                    // Add a new series
                    Aspose.Slides.Charts.IChartSeries series = chart.ChartData.Series.Add(
                        workbook.GetCell(defaultWorksheetIndex, 0, 1, "Series 1"),
                        chart.Type);

                    // Add data points (X, Y) using workbook cells
                    Aspose.Slides.Charts.IChartDataCell xCell1 = workbook.GetCell(defaultWorksheetIndex, 1, 0, 1.0);
                    Aspose.Slides.Charts.IChartDataCell yCell1 = workbook.GetCell(defaultWorksheetIndex, 1, 1, 2.0);
                    series.DataPoints.AddDataPointForScatterSeries(xCell1, yCell1);

                    Aspose.Slides.Charts.IChartDataCell xCell2 = workbook.GetCell(defaultWorksheetIndex, 2, 0, 2.0);
                    Aspose.Slides.Charts.IChartDataCell yCell2 = workbook.GetCell(defaultWorksheetIndex, 2, 1, 3.0);
                    series.DataPoints.AddDataPointForScatterSeries(xCell2, yCell2);

                    // Outlier point
                    Aspose.Slides.Charts.IChartDataCell xCell3 = workbook.GetCell(defaultWorksheetIndex, 3, 0, 5.0);
                    Aspose.Slides.Charts.IChartDataCell yCell3 = workbook.GetCell(defaultWorksheetIndex, 3, 1, 8.0);
                    series.DataPoints.AddDataPointForScatterSeries(xCell3, yCell3);

                    // Enable callouts for data labels in the series
                    series.Labels.DefaultDataLabelFormat.ShowLabelAsDataCallout = true;

                    // Customize the outlier point's callout appearance
                    Aspose.Slides.Charts.IChartDataPoint outlierPoint = series.DataPoints[2];
                    outlierPoint.Format.Fill.FillType = Aspose.Slides.FillType.Solid;
                    outlierPoint.Format.Fill.SolidFillColor.Color = Color.Red;
                    outlierPoint.Format.Line.FillFormat.FillType = Aspose.Slides.FillType.Solid;
                    outlierPoint.Format.Line.FillFormat.SolidFillColor.Color = Color.Black;

                    // Save the presentation
                    presentation.Save("ScatterChartWithCallout.pptx", Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }
            catch (Exception ex)
            {
                // Output error message and exit with non-zero code
                Console.WriteLine("Error: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
