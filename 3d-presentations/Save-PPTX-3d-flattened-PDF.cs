// -----------------------------------------------------------------------------
// Example: Save PPTX 3D Flattened PDF using C#
//
// Description:
// Demonstrates loading a PPTX file (or creating a sample if missing), configuring
// PDF export options to rasterize 3‑D objects, and saving the presentation as a
// flattened PDF. Uses Aspose.Slides for .NET in a console application.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, PDF, Flattened 3D
//
// Use Cases:
// - Convert PowerPoint files with 3‑D models to PDF with rasterized graphics.
// - Automate PDF generation from PPTX in build pipelines or server services.
// - Ensure PDF compatibility across viewers by flattening 3‑D content.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace AsposeSlidesPdfExport
{
    class Program
    {
        static void Main(string[] args)
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string inputFilePath = Path.Combine(currentDirectory, "input.pptx");
            string outputFilePath = Path.Combine(currentDirectory, "output.pdf");

            try
            {
                if (!File.Exists(inputFilePath))
                {
                    // Create a simple PPTX file as sample input
                    Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                    Aspose.Slides.ISlide titleSlide = samplePresentation.Slides[0];
                    Aspose.Slides.IAutoShape rectangle = (Aspose.Slides.IAutoShape)titleSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 100, 100, 400, 200);
                    rectangle.TextFrame.Text = "Sample Slide";
                    samplePresentation.Save(inputFilePath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePresentation.Dispose();
                }

                // Load the presentation
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputFilePath);

                // Configure PDF export options to flatten 3D objects (rasterize metafiles)
                Aspose.Slides.Export.PdfOptions pdfOptions = new Aspose.Slides.Export.PdfOptions();
                pdfOptions.SaveMetafilesAsPng = true;
                pdfOptions.IncludeOleData = false;

                // Save as PDF
                presentation.Save(outputFilePath, Aspose.Slides.Export.SaveFormat.Pdf, pdfOptions);
                presentation.Dispose();

                Console.WriteLine("Presentation successfully saved as PDF: " + outputFilePath);
            }
            catch (NotSupportedException)
            {
                // Format not supported
                Console.WriteLine("The file format is not supported for conversion.");
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                // General exception handling
                Console.WriteLine("An error occurred: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
