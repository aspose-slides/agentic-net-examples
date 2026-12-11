// -----------------------------------------------------------------------------
// Example: Add custom marker shape to scatter series in PowerPoint using C#
//
// Description:
// Demonstrates creating a scatter chart in a PPTX file, setting a default
// marker style for the series, and highlighting an outlier data point with a
// larger star-shaped marker using Aspose.Slides for .NET. The program saves the
// resulting presentation to the local file system.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Scatter Chart, Custom Marker, Outlier Highlight
//
// Use Cases:
// - Automate generation of scatter charts with emphasized data points.
// - Build reporting tools that visually highlight outliers in presentations.
// - Programmatically create or modify PPTX files for data analysis dashboards.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new presentation
            Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation();

            // Access the first slide
            Aspose.Slides.ISlide slide = presentation.Slides[0];

            // Add a scatter chart to the slide
            Aspose.Slides.Charts.IChart chart = slide.Shapes.AddChart(
                Aspose.Slides.Charts.ChartType.ScatterWithSmoothLines,
                0, 0, 400, 400);

            // Get the chart data workbook
            Aspose.Slides.Charts.IChartDataWorkbook workbook = chart.ChartData.ChartDataWorkbook;

            // Clear any default series
            chart.ChartData.Series.Clear();

            // Add a new series
            chart.ChartData.Series.Add(
                workbook.GetCell(0, 0, 0, "Series 1"),
                chart.Type);
            Aspose.Slides.Charts.IChartSeries series = chart.ChartData.Series[0];

            // Add data points (including an outlier) using workbook cells
            int row = 0;

            Aspose.Slides.Charts.IChartDataCell xCell1 = workbook.GetCell(0, row, 0, 1.0);
            Aspose.Slides.Charts.IChartDataCell yCell1 = workbook.GetCell(0, row, 1, 2.0);
            Aspose.Slides.Charts.IChartDataPoint point1 = series.DataPoints.AddDataPointForScatterSeries(xCell1, yCell1);
            row++;

            Aspose.Slides.Charts.IChartDataCell xCell2 = workbook.GetCell(0, row, 0, 2.0);
            Aspose.Slides.Charts.IChartDataCell yCell2 = workbook.GetCell(0, row, 1, 3.5);
            Aspose.Slides.Charts.IChartDataPoint point2 = series.DataPoints.AddDataPointForScatterSeries(xCell2, yCell2);
            row++;

            Aspose.Slides.Charts.IChartDataCell xCell3 = workbook.GetCell(0, row, 0, 3.0);
            Aspose.Slides.Charts.IChartDataCell yCell3 = workbook.GetCell(0, row, 1, 2.5);
            Aspose.Slides.Charts.IChartDataPoint point3 = series.DataPoints.AddDataPointForScatterSeries(xCell3, yCell3);
            row++;

            Aspose.Slides.Charts.IChartDataCell xCellOutlier = workbook.GetCell(0, row, 0, 4.0);
            Aspose.Slides.Charts.IChartDataCell yCellOutlier = workbook.GetCell(0, row, 1, 8.0);
            Aspose.Slides.Charts.IChartDataPoint outlier = series.DataPoints.AddDataPointForScatterSeries(xCellOutlier, yCellOutlier);
            row++;

            // Set default marker style for the series
            series.Marker.Size = 10;
            series.Marker.Symbol = Aspose.Slides.Charts.MarkerStyleType.Circle;

            // Highlight the outlier with a larger star-shaped marker
            outlier.Marker.Size = 15;
            outlier.Marker.Symbol = Aspose.Slides.Charts.MarkerStyleType.Star;

            // Save the presentation
            string outputPath = "ScatterChartWithOutlier.pptx";
            presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
