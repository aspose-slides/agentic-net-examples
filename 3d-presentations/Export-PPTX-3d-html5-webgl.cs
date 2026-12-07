// -----------------------------------------------------------------------------
// Example: Export PPTX 3D Content to HTML5 WebGL using C#
// 
// Description:
// Demonstrates how to export a PowerPoint PPTX file that may contain 3D objects
// to an HTML5 WebGL representation using Aspose.Slides for .NET. The program
// creates a sample PPTX if none exists, configures HTML5 export options, and
// saves the result as a standalone HTML file.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Export, HTML5, WebGL, 3D
// 
// Use Cases:
// - Automate conversion of 3D‑enabled presentations to web‑ready HTML5.
// - Integrate PPTX to HTML5 export into CI pipelines or server‑side services.
// - Generate preview files for PowerPoint content without requiring Office.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace Html5ExportExample
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.pptx";
            string outputDirectory = "output";
            string outputHtmlPath = Path.Combine(outputDirectory, "presentation.html");

            // Ensure input file exists; create a simple sample if missing.
            if (!File.Exists(inputPath))
            {
                try
                {
                    Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                    Aspose.Slides.ISlide sampleSlide = samplePresentation.Slides.AddEmptySlide(samplePresentation.Slides[0].LayoutSlide);
                    Aspose.Slides.IAutoShape sampleShape = (Aspose.Slides.IAutoShape)sampleSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 50, 50, 400, 200);
                    sampleShape.TextFrame.Text = "Sample slide created by example.";
                    samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePresentation.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample PPTX: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            // Ensure output directory exists.
            if (!Directory.Exists(outputDirectory))
            {
                try
                {
                    Directory.CreateDirectory(outputDirectory);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create output directory: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);
                Aspose.Slides.Export.Html5Options html5Options = new Aspose.Slides.Export.Html5Options();
                html5Options.EmbedImages = true;
                html5Options.OutputPath = outputDirectory;

                presentation.Save(outputHtmlPath, Aspose.Slides.Export.SaveFormat.Html5, html5Options);
                presentation.Dispose();

                Console.WriteLine("Presentation exported successfully to: " + outputHtmlPath);
            }
            catch (NotSupportedException)
            {
                Console.WriteLine("The provided file format is not supported for conversion.");
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred during export: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
