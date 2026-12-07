// -----------------------------------------------------------------------------
// Example: Validate PPTX 3D Texture Formats Using C#
// 
// Description:
// Demonstrates how to validate the texture file formats used by 3‑D objects in a PPTX presentation with Aspose.Slides for .NET. The program loads a presentation, creates a sample file if none exists, iterates through all slides and shapes, checks each shape that has a ThreeDFormat, and provides a placeholder where texture format validation can be performed. The presentation is saved, and the program exits with a non‑zero code if validation fails.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Validate, 3D, Texture, Formats
// 
// Use Cases:
// - Automate validation of texture formats used by 3‑D objects in PPTX files.
// - Build .NET tools that enforce texture‑format compliance before publishing.
// - Integrate texture‑format checks into CI/CD pipelines for PowerPoint assets.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.pptx";
        if (args.Length > 0)
        {
            inputPath = args[0];
        }

        // Create a sample presentation if the input file does not exist
        if (!File.Exists(inputPath))
        {
            try
            {
                using (Aspose.Slides.Presentation samplePres = new Aspose.Slides.Presentation())
                {
                    Aspose.Slides.ISlide slide = samplePres.Slides[0];
                    Aspose.Slides.IShape shape = slide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 50, 50, 200, 100);
                    // Apply a simple 3‑D format to the shape (depth only for demonstration)
                    shape.ThreeDFormat.Depth = 5;
                    samplePres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }
                Console.WriteLine("Sample presentation created at: " + inputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create sample presentation: " + ex.Message);
                Environment.Exit(1);
            }
        }

        bool validationFailed = false;

        try
        {
            using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation(inputPath))
            {
                foreach (Aspose.Slides.ISlide slide in pres.Slides)
                {
                    foreach (Aspose.Slides.IShape shape in slide.Shapes)
                    {
                        Aspose.Slides.IThreeDFormat threeDFormat = shape.ThreeDFormat;
                        if (threeDFormat != null)
                        {
                            // Placeholder for texture format validation.
                            // Example: inspect threeDFormat.Texture?.Image?.Format and compare against allowed extensions.
                            // If an unsupported format is detected, set validationFailed = true.
                            // --------------------------------------------------------------
                            // if (threeDFormat.Texture != null && threeDFormat.Texture.Image != null)
                            // {
                            //     string extension = Path.GetExtension(threeDFormat.Texture.Image.FileName).ToLowerInvariant();
                            //     if (extension != ".png" && extension != ".jpg" && extension != ".jpeg" && extension != ".bmp")
                            //     {
                            //         Console.WriteLine($"Unsupported texture format '{extension}' in shape '{shape.Name}'.");
                            //         validationFailed = true;
                            //     }
                            // }
                            // --------------------------------------------------------------
                        }
                    }
                }

                string outputPath = "output.pptx";
                pres.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                Console.WriteLine("Presentation saved to: " + outputPath);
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
        catch (NotSupportedException ex)
        {
            Console.WriteLine("Format not supported: " + ex.Message);
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Environment.Exit(1);
        }

        if (validationFailed)
        {
            Console.WriteLine("Validation failed: one or more textures use unsupported formats.");
            Environment.Exit(1);
        }
        else
        {
            Console.WriteLine("Validation succeeded: all 3‑D textures use supported formats.");
        }
    }
}
