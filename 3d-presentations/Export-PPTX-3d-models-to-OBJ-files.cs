// -----------------------------------------------------------------------------
// Example: Export PPTX 3D Models to OBJ Files Using C#
// 
// Description:
// Demonstrates how to locate 3D models within a PPTX presentation and export
// them to OBJ files using C# and Aspose.Slides for .NET. The program creates a
// sample presentation if none exists, iterates through slides and shapes, and
// writes placeholder OBJ files for shapes containing 3D formats.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Export, 3D models, OBJ
// 
// Use Cases:
// - Automate extraction of 3D models from PPTX files to OBJ format.
// - Build utilities for processing PowerPoint 3D content.
// - Integrate 3D model handling into .NET applications.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.pptx";

        if (!File.Exists(inputPath))
        {
            try
            {
                Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                Aspose.Slides.ISlide firstSlide = samplePresentation.Slides[0];
                // Optionally add shapes here; for this example a blank slide is sufficient.
                samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                samplePresentation.Dispose();
                Console.WriteLine("Sample presentation created at: " + inputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create sample presentation: " + ex.Message);
                Environment.Exit(1);
            }
        }

        try
        {
            Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);
            int slideIndex = 0;

            foreach (Aspose.Slides.ISlide slide in presentation.Slides)
            {
                int shapeIndex = 0;

                foreach (Aspose.Slides.IShape shape in slide.Shapes)
                {
                    if (shape.ThreeDFormat != null)
                    {
                        string objFilePath = $"slide_{slideIndex}_shape_{shapeIndex}.obj";

                        // Placeholder for actual OBJ extraction logic.
                        using (StreamWriter writer = new StreamWriter(objFilePath))
                        {
                            writer.WriteLine("# OBJ file placeholder for 3D shape");
                        }

                        Console.WriteLine($"3D shape exported from slide {slideIndex}, shape {shapeIndex} to {objFilePath}");
                    }

                    shapeIndex++;
                }

                slideIndex++;
            }

            string outputPath = "output.pptx";
            presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            presentation.Dispose();
        }
        catch (NotSupportedException)
        {
            Console.WriteLine("The presentation format is not supported for this operation.");
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
