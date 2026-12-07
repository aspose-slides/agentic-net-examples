// -----------------------------------------------------------------------------
// Example: Validate and Assign Names to 3D Shapes in PPTX
//
// Description:
// This console program checks all 3‑D shapes in a PPTX file for non‑empty names,
// assigns a default name to any unnamed 3‑D shape, and saves the validated
// presentation. It creates a sample PPTX with an unnamed 3‑D shape if the input
// file is missing, demonstrating the validation workflow using Aspose.Slides for .NET.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, 3D shapes, shape naming, validation
//
// Use Cases:
// - Ensure all 3‑D objects in a presentation have identifiable names before publishing.
// - Automate naming of unnamed 3‑D shapes for downstream processing.
// - Integrate shape‑name validation into .NET PowerPoint automation pipelines.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace Validate3DShapeNames
{
    class Program
    {
        static void Main()
        {
            string inputPath = "input.pptx";
            string outputPath = "output_validated.pptx";
            int exitCode = 0;

            // Create a sample presentation with an unnamed 3D shape if input does not exist
            if (!File.Exists(inputPath))
            {
                try
                {
                    Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                    Aspose.Slides.ISlide sampleSlide = samplePresentation.Slides[0];
                    Aspose.Slides.IAutoShape threeDShape = (Aspose.Slides.IAutoShape)sampleSlide.Shapes.AddAutoShape(
                        Aspose.Slides.ShapeType.Rectangle, 50, 50, 200, 100);
                    // Apply simple 3D formatting to ensure ThreeDFormat is not null
                    threeDShape.ThreeDFormat.Depth = 5;
                    // Leave the Name property empty to simulate missing name
                    threeDShape.Name = "";
                    samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePresentation.Dispose();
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
                Console.WriteLine("Input file does not exist.");
                Environment.Exit(1);
            }

            Aspose.Slides.Presentation presentation = null;
            try
            {
                presentation = new Aspose.Slides.Presentation(inputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to load presentation: " + ex.Message);
                Environment.Exit(1);
            }

            // Iterate through slides and shapes to validate 3D shape names
            for (int slideIndex = 0; slideIndex < presentation.Slides.Count; slideIndex++)
            {
                Aspose.Slides.ISlide slide = presentation.Slides[slideIndex];
                for (int shapeIndex = 0; shapeIndex < slide.Shapes.Count; shapeIndex++)
                {
                    Aspose.Slides.IShape shape = slide.Shapes[shapeIndex];
                    if (shape.ThreeDFormat != null)
                    {
                        if (string.IsNullOrEmpty(shape.Name))
                        {
                            string defaultName = "3DShape_" + (slideIndex + 1) + "_" + (shapeIndex + 1);
                            Console.WriteLine("Assigning default name to unnamed 3D shape on slide " + (slideIndex + 1) + ": " + defaultName);
                            shape.Name = defaultName;
                        }
                    }
                }
            }

            try
            {
                presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to save validated presentation: " + ex.Message);
                exitCode = 1;
            }

            presentation.Dispose();
            Environment.Exit(exitCode);
        }
    }
}
