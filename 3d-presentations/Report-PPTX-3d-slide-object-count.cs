// -----------------------------------------------------------------------------
// Example: Report PPTX 3D Slide Object Count
//
// Description:
// Demonstrates how to count three‑dimensional objects on each slide of a PPTX
// file using C# and Aspose.Slides for .NET. The program loads a presentation,
// creates a sample file if none is provided, iterates through slides, counts
// shapes with a ThreeDFormat, reports the counts, and saves the result.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, 3D objects, slide analysis
//
// Use Cases:
// - Audit PowerPoint presentations for 3D content usage.
// - Validate that slides contain the expected number of 3D elements.
// - Integrate 3D object counting into automated presentation processing pipelines.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = args.Length > 0 ? args[0] : "input.pptx";

        if (!File.Exists(inputPath))
        {
            try
            {
                Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                Aspose.Slides.ISlide firstSlide = samplePresentation.Slides[0];
                Aspose.Slides.IShape rectangle = firstSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 50, 50, 200, 100);
                samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                samplePresentation.Dispose();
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
                for (int i = 0; i < presentation.Slides.Count; i++)
                {
                    Aspose.Slides.ISlide slide = presentation.Slides[i];
                    int threeDCount = 0;
                    foreach (Aspose.Slides.IShape shape in slide.Shapes)
                    {
                        if (shape.ThreeDFormat != null)
                        {
                            threeDCount++;
                        }
                    }
                    Console.WriteLine($"Slide {i + 1}: {threeDCount} 3D object(s)");
                }
                presentation.Save("output.pptx", Aspose.Slides.Export.SaveFormat.Pptx);
            }
        }
        catch (Aspose.Slides.PptxUnsupportedFormatException ex)
        {
            Console.WriteLine("Unsupported PPTX format: " + ex.Message);
            Environment.Exit(1);
        }
        catch (Aspose.Slides.PptUnsupportedFormatException ex)
        {
            Console.WriteLine("Unsupported PPT format: " + ex.Message);
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
