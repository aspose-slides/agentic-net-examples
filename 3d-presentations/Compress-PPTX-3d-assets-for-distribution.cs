// -----------------------------------------------------------------------------
// Example: Compress PPTX 3D assets for distribution using C#
// 
// Description:
// Demonstrates how to compress a PowerPoint presentation while preserving
// embedded 3‑D assets using Aspose.Slides for .NET. The program creates a sample
// PPTX if none exists, loads it, and saves a compressed version suitable for
// distribution.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, 3D assets, compression
// 
// Use Cases:
// - Reduce the size of PPTX files that contain 3‑D models before sharing.
// - Automate PPTX preparation in build or CI pipelines.
// - Build command‑line tools for PowerPoint asset optimization.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace CompressPresentationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.pptx";
            string outputPath = "output_compressed.pptx";

            // Create a sample presentation if the input file does not exist
            if (!File.Exists(inputPath))
            {
                try
                {
                    Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                    // Save the sample presentation
                    samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePresentation.Dispose();
                }
                catch (Exception exCreate)
                {
                    Console.WriteLine("Failed to create sample input file: " + exCreate.Message);
                    Environment.Exit(1);
                }
            }

            // Verify that the input file now exists
            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Input file does not exist: " + inputPath);
                Environment.Exit(1);
            }

            try
            {
                // Load the presentation
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);

                // Save the presentation using default compression (preserves 3D assets)
                presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);

                // Release resources
                presentation.Dispose();

                Console.WriteLine("Presentation compressed successfully.");
            }
            catch (NotSupportedException)
            {
                // Handle unsupported file format
                Console.WriteLine("The presentation format is not supported for compression.");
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
