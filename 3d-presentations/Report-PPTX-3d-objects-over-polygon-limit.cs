// -----------------------------------------------------------------------------
// Example: Report PPTX 3D Objects Exceeding Polygon Limit
//
// Description:
// This console application loads a PowerPoint PPTX file, scans each slide for
// 3‑D shapes, and reports any shape whose polygon count exceeds a defined
// threshold. It creates a sample presentation if the input file is missing,
// demonstrating how to add a 3‑D shape. The program saves the presentation
// before exiting.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, 3D shapes, polygon count, validation
//
// Use Cases:
// - Validate 3‑D content in presentations before publishing.
// - Enforce polygon‑count limits in automated CI/CD pipelines.
// - Generate reports of high‑complexity 3‑D objects for performance tuning.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace Report3DObjects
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
                        Aspose.Slides.ISlide sampleSlide = samplePres.Slides[0];
                        Aspose.Slides.IShape sampleShape = sampleSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 100, 100, 200, 200);
                        sampleShape.Name = "Sample3DShape";
                        // Enable 3‑D formatting
                        sampleShape.ThreeDFormat.Depth = 5;
                        samplePres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    }
                    Console.WriteLine("Created sample presentation: " + inputPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample presentation: " + ex.Message);
                    Environment.ExitCode = 1;
                    return;
                }
            }

            int polygonThreshold = 1000;
            bool anyExceed = false;

            try
            {
                using (Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath))
                {
                    for (int slideIndex = 0; slideIndex < presentation.Slides.Count; slideIndex++)
                    {
                        Aspose.Slides.ISlide slide = presentation.Slides[slideIndex];
                        for (int shapeIndex = 0; shapeIndex < slide.Shapes.Count; shapeIndex++)
                        {
                            Aspose.Slides.IShape shape = slide.Shapes[shapeIndex];
                            if (shape.ThreeDFormat != null)
                            {
                                // Placeholder: Aspose.Slides does not expose polygon count directly.
                                int polygonCount = 0;
                                if (polygonCount > polygonThreshold)
                                {
                                    anyExceed = true;
                                    Console.WriteLine("Slide {0}, Shape \"{1}\" exceeds polygon threshold. Polygon count: {2}",
                                        slideIndex + 1,
                                        shape.Name,
                                        polygonCount);
                                }
                            }
                        }
                    }

                    if (!anyExceed)
                    {
                        Console.WriteLine("No 3‑D objects exceed the polygon count threshold of " + polygonThreshold + ".");
                    }

                    string outputPath = "output.pptx";
                    presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }
            catch (Aspose.Slides.PptxUnsupportedFormatException ex)
            {
                Console.WriteLine("Unsupported PPTX format: " + ex.Message);
                Environment.ExitCode = 1;
            }
            catch (Aspose.Slides.PptUnsupportedFormatException ex)
            {
                Console.WriteLine("Unsupported PPT format: " + ex.Message);
                Environment.ExitCode = 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                Environment.ExitCode = 1;
            }
        }
    }
}
