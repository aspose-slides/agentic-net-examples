// -----------------------------------------------------------------------------
// Example: Create Multi-Level Category Axis Column Chart
//
// Description:
// Demonstrates how to generate a PowerPoint presentation with a clustered column
// chart that uses a two-level category axis (Region → Country). The program
// builds the presentation from scratch, defines hierarchical categories, adds
// a data series, and saves the result as a PPTX file using Aspose.Slides for .NET.
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, multi-level category axis, column chart
//
// Use Cases:
// - Automate creation of PowerPoint charts with hierarchical categories.
// - Build reporting tools that require grouped axis labels.
// - Integrate advanced charting into .NET applications for business analytics.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

class Program
{
    static void Main()
    {
        string outputPath = "MultiLevelCategoryChart.pptx";

        try
        {
            Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation();

            // Add a clustered column chart to the first slide
            Aspose.Slides.Charts.IChart chart = presentation.Slides[0].Shapes.AddChart(
                Aspose.Slides.Charts.ChartType.ClusteredColumn, 50, 50, 500, 400);

            // Clear default chart data
            chart.ChartData.Series.Clear();
            chart.ChartData.Categories.Clear();

            Aspose.Slides.Charts.IChartDataWorkbook workbook = chart.ChartData.ChartDataWorkbook;
            int worksheetIndex = 0;

            // Add multi-level categories (Region -> Country)
            Aspose.Slides.Charts.IChartCategory category;

            // North America -> USA
            category = chart.ChartData.Categories.Add(
                workbook.GetCell(worksheetIndex, "B2", "USA"));
            category.GroupingLevels.SetGroupingItem(0, "North America");
            category.GroupingLevels.SetGroupingItem(1, "USA");

            // North America -> Canada
            category = chart.ChartData.Categories.Add(
                workbook.GetCell(worksheetIndex, "B3", "Canada"));
            category.GroupingLevels.SetGroupingItem(0, "North America");
            category.GroupingLevels.SetGroupingItem(1, "Canada");

            // Europe -> Germany
            category = chart.ChartData.Categories.Add(
                workbook.GetCell(worksheetIndex, "B4", "Germany"));
            category.GroupingLevels.SetGroupingItem(0, "Europe");
            category.GroupingLevels.SetGroupingItem(1, "Germany");

            // Europe -> France
            category = chart.ChartData.Categories.Add(
                workbook.GetCell(worksheetIndex, "B5", "France"));
            category.GroupingLevels.SetGroupingItem(0, "Europe");
            category.GroupingLevels.SetGroupingItem(1, "France");

            // Add a series with data points
            Aspose.Slides.Charts.IChartSeries series = chart.ChartData.Series.Add(
                workbook.GetCell(worksheetIndex, "A1", "Sales"), Aspose.Slides.Charts.ChartType.ClusteredColumn);
            series.DataPoints.AddDataPointForBarSeries(workbook.GetCell(worksheetIndex, "A2", 5000));
            series.DataPoints.AddDataPointForBarSeries(workbook.GetCell(worksheetIndex, "A3", 3000));
            series.DataPoints.AddDataPointForBarSeries(workbook.GetCell(worksheetIndex, "A4", 4000));
            series.DataPoints.AddDataPointForBarSeries(workbook.GetCell(worksheetIndex, "A5", 3500));

            // Save the presentation
            presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("File not found: " + ex.Message);
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
