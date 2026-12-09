// -----------------------------------------------------------------------------
// Example: Disable All Animations for Faster Transitions in PowerPoint using C#
//
// Description:
// This console program loads a PPTX file, disables slide show animations to
// improve transition speed, and saves the modified presentation. If the input
// file is missing, a sample PPTX is created automatically. The program exits
// with a non‑zero code on any failure.
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Disable Animations, Faster Transitions
//
// Use Cases:
// - Automate removal of animations for performance‑critical presentations.
// - Prepare slide decks for environments that do not support animations.
// - Integrate animation cleanup into CI/CD pipelines for PPTX assets.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace DisableAnimationsExample
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.pptx";
            string outputPath = "output.pptx";

            // Create a sample presentation if the input file does not exist
            if (!File.Exists(inputPath))
            {
                try
                {
                    Aspose.Slides.Presentation samplePres = new Aspose.Slides.Presentation();
                    // The default presentation already contains one blank slide
                    samplePres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePres.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample input file: " + ex.Message);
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
                using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation(inputPath))
                {
                    // Disable global slide show animations
                    pres.SlideShowSettings.ShowAnimation = false;

                    // Save the modified presentation
                    pres.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }

                Console.WriteLine("Presentation saved without animations to: " + outputPath);
            }
            catch (NotSupportedException)
            {
                // Format not supported
                Console.WriteLine("The file format is not supported for this operation.");
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
