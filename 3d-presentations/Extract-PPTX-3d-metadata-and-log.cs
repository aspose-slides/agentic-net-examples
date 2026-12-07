// -----------------------------------------------------------------------------
// Example: Extract PPTX metadata and log using C#
//
// Description:
// Demonstrates how to extract basic PPTX metadata such as author and creation
// date using Aspose.Slides for .NET, logs the information to the console, and
// saves a copy of the presentation. This can be used to automate metadata
// extraction and validation in PowerPoint processing workflows.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Extract, Metadata, Document Properties
//
// Use Cases:
// - Automate extraction of PPTX author and creation time.
// - Build tools for logging PowerPoint presentation metadata.
// - Validate presentation properties before publishing.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace ExtractPptxMetadata
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = args.Length > 0 ? args[0] : "input.pptx";

            if (!File.Exists(inputPath))
            {
                try
                {
                    using (Aspose.Slides.Presentation samplePres = new Aspose.Slides.Presentation())
                    {
                        samplePres.DocumentProperties.Author = "Sample Author";
                        samplePres.DocumentProperties.Title = "Sample Presentation";
                        samplePres.DocumentProperties.CreatedTime = DateTime.Now;
                        samplePres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                        Console.WriteLine("Sample presentation created: " + inputPath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample presentation: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                using (Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath))
                {
                    Aspose.Slides.IDocumentProperties properties = presentation.DocumentProperties;
                    Console.WriteLine("Author: " + properties.Author);
                    Console.WriteLine("Title: " + properties.Title);
                    Console.WriteLine("Created Time (UTC): " + properties.CreatedTime.ToUniversalTime());
                    Console.WriteLine("Last Saved Time (UTC): " + properties.LastSavedTime.ToUniversalTime());

                    string outputPath = Path.Combine(
                        Path.GetDirectoryName(inputPath) ?? "",
                        Path.GetFileNameWithoutExtension(inputPath) + "_out.pptx");

                    presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    Console.WriteLine("Presentation saved as: " + outputPath);
                }
            }
            catch (Aspose.Slides.PptxUnsupportedFormatException)
            {
                Console.WriteLine("The file format is not supported (PPTX).");
                Environment.Exit(1);
            }
            catch (Aspose.Slides.PptUnsupportedFormatException)
            {
                Console.WriteLine("The file format is not supported (PPT).");
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                Environment.Exit(1);
            }

            Environment.Exit(0);
        }
    }
}
