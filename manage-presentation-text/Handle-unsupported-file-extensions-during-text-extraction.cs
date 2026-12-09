// -----------------------------------------------------------------------------
// Example: Extract raw text from PowerPoint with unsupported format handling
//
// Description:
// Demonstrates how to extract plain text from each slide of a PPTX or PPT file
// using Aspose.Slides for .NET while validating the input file and handling
// unsupported format exceptions. The program creates a sample presentation if
// none exists, reads slide text, outputs it to the console, and saves the file.
// 
// Keywords:
// C#, PowerPoint, PPTX, PPT, Aspose.Slides for .NET, text extraction, unsupported format handling
//
// Use Cases:
// - Indexing presentation content for search engines.
// - Building tools that need robust text extraction from slides.
// - Safely processing user-provided PPT/PPTX files with format validation.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Text;

namespace AsposeSlidesExample
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = args.Length > 0 ? args[0] : "sample.pptx";

            if (!File.Exists(inputPath))
            {
                try
                {
                    using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation())
                    {
                        Aspose.Slides.ISlide slide = pres.Slides[0];
                        Aspose.Slides.IAutoShape shape = (Aspose.Slides.IAutoShape)slide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 50, 50, 400, 100);
                        shape.AddTextFrame("Sample slide text.");
                        pres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error creating sample file: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation(inputPath))
                {
                    for (int i = 0; i < pres.Slides.Count; i++)
                    {
                        Aspose.Slides.ISlide slide = pres.Slides[i];
                        StringBuilder slideText = new StringBuilder();

                        foreach (Aspose.Slides.IShape shape in slide.Shapes)
                        {
                            Aspose.Slides.IAutoShape autoShape = shape as Aspose.Slides.IAutoShape;
                            if (autoShape != null && autoShape.TextFrame != null)
                            {
                                slideText.AppendLine(autoShape.TextFrame.Text);
                            }
                        }

                        Console.WriteLine("Slide " + (i + 1) + " Text:");
                        Console.WriteLine(slideText.ToString());
                        Console.WriteLine("---------------------------");
                    }

                    // Save presentation before exit (no modifications in this example)
                    pres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }
            catch (Aspose.Slides.PptUnsupportedFormatException ex)
            {
                Console.WriteLine("Warning: Unsupported PPT format - " + ex.Message);
                Environment.Exit(1);
            }
            catch (Aspose.Slides.PptxUnsupportedFormatException ex)
            {
                Console.WriteLine("Warning: Unsupported PPTX format - " + ex.Message);
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
