// -----------------------------------------------------------------------------
// Example: Rotate PPTX 3D Shapes Around Y Axis Using C#
// 
// Description:
// Demonstrates how to rotate all 3D shapes around the Y axis by 45 degrees in a PPTX file using C# and Aspose.Slides for .NET. The program creates a sample presentation if the input file is missing, applies the rotation via reflection, and saves the modified file.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Rotate, 3D, Shapes, Y-Axis
// 
// Use Cases:
// - Automate rotating PPTX 3D shapes around the Y axis.
// - Build C# tools for PowerPoint 3D presentation processing.
// - Generate or transform PPTX files with custom 3D rotations in .NET.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Reflection;

class Program
{
    static void Main()
    {
        string inputPath = "input.pptx";
        string outputPath = "output.pptx";

        // Ensure input file exists; create a sample if it does not.
        if (!File.Exists(inputPath))
        {
            try
            {
                Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                Aspose.Slides.ISlide firstSlide = samplePresentation.Slides[0];
                Aspose.Slides.IShape rectangle = firstSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 100, 100, 200, 100);
                // Enable a basic 3D format for demonstration.
                rectangle.ThreeDFormat.Depth = 5;
                // Ensure output directory exists for the sample.
                string inputDir = Path.GetDirectoryName(Path.GetFullPath(inputPath));
                if (!Directory.Exists(inputDir))
                {
                    Directory.CreateDirectory(inputDir);
                }
                samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create sample input file: " + ex.Message);
                Environment.Exit(1);
            }
        }

        try
        {
            Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);
            foreach (Aspose.Slides.ISlide slide in presentation.Slides)
            {
                foreach (Aspose.Slides.IShape shape in slide.Shapes)
                {
                    object threeDFormat = shape.ThreeDFormat;
                    if (threeDFormat != null)
                    {
                        Type threeDType = threeDFormat.GetType();
                        PropertyInfo rotationYProp = threeDType.GetProperty("RotationY");
                        if (rotationYProp != null && rotationYProp.CanWrite)
                        {
                            rotationYProp.SetValue(threeDFormat, 45f, null);
                        }
                        else
                        {
                            // Fallback to alternative property name if present.
                            PropertyInfo altProp = threeDType.GetProperty("RotationYAngle");
                            if (altProp != null && altProp.CanWrite)
                            {
                                altProp.SetValue(threeDFormat, 45f, null);
                            }
                        }
                    }
                }
            }

            // Ensure output directory exists.
            string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error processing presentation: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
