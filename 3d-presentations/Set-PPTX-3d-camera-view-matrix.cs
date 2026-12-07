// -----------------------------------------------------------------------------
// Example: Set PPTX 3D Camera View Matrix Using C#
// 
// Description:
// Demonstrates how to set a 3D camera view matrix (via rotation) for shapes that have 3D formatting in a PPTX file using C# and Aspose.Slides for .NET. The program creates a sample presentation if none exists, applies a predefined rotation to each 3D shape's camera, and saves the modified file.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, 3D, Camera, View Matrix, Rotation
// 
// Use Cases:
// - Automate setting a 3D camera view matrix for PPTX files.
// - Build C# tools that modify 3D camera properties in PowerPoint presentations.
// - Generate or transform PPTX files with custom 3D camera angles in .NET applications.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace Set3DCameraView
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.pptx";
            string outputPath = "output.pptx";

            try
            {
                // Create a sample presentation if the input file does not exist
                if (!File.Exists(inputPath))
                {
                    Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                    Aspose.Slides.ISlide sampleSlide = samplePresentation.Slides[0];
                    Aspose.Slides.IShape sampleShape = sampleSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 100, 100, 300, 200);
                    // Ensure the shape has a 3D format (camera will be created automatically)
                    if (sampleShape.ThreeDFormat != null && sampleShape.ThreeDFormat.Camera != null)
                    {
                        // Set an initial rotation so the camera object exists
                        sampleShape.ThreeDFormat.Camera.SetRotation(0f, 0f, 0f);
                    }
                    samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePresentation.Dispose();
                }

                // Load the presentation
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);

                // Iterate through all slides
                for (int slideIndex = 0; slideIndex < presentation.Slides.Count; slideIndex++)
                {
                    Aspose.Slides.ISlide slide = presentation.Slides[slideIndex];

                    // Iterate through all shapes on the slide
                    for (int shapeIndex = 0; shapeIndex < slide.Shapes.Count; shapeIndex++)
                    {
                        Aspose.Slides.IShape shape = slide.Shapes[shapeIndex];

                        // Check if the shape has 3D formatting and a camera
                        if (shape.ThreeDFormat != null && shape.ThreeDFormat.Camera != null)
                        {
                            // Apply predefined rotation: 30° X, 45° Y, 0° Z
                            shape.ThreeDFormat.Camera.SetRotation(30f, 45f, 0f);
                        }
                    }
                }

                // Save the modified presentation
                presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                presentation.Dispose();

                Console.WriteLine("3D camera view matrix applied successfully. Output saved to: " + outputPath);
            }
            catch (Aspose.Slides.PptxUnsupportedFormatException)
            {
                Console.WriteLine("The provided file format is not supported.");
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
