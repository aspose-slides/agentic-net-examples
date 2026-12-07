// -----------------------------------------------------------------------------
// Example: List PPTX 3D Models and Enumerate Objects Using C#
// 
// Description:
// Demonstrates loading a PPTX file, creating a sample if missing, enumerating all
// 3‑D shapes, retrieving their effective 3‑D properties (depth, extrusion height,
// light rig type, camera type), counting total 3‑D objects, and saving the
// presentation. Uses Aspose.Slides for .NET in a console application.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, List, 3D Models, Enumerate, ThreeDFormat, IThreeDFormatEffectiveData
// 
// Use Cases:
// - Automate discovery and reporting of 3‑D objects in PowerPoint files.
// - Build tools that validate or transform PPTX presentations containing 3‑D shapes.
// - Integrate 3‑D shape analysis into .NET applications or CI pipelines.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace AsposeSlides3DExample
{
    class Program
    {
        static int Main(string[] args)
        {
            string inputPath = args.Length > 0 ? args[0] : "sample_input.pptx";
            string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", Path.GetFileNameWithoutExtension(inputPath) + "_processed.pptx");

            try
            {
                // Create a sample PPTX with a 3‑D shape if the input file does not exist
                if (!File.Exists(inputPath))
                {
                    Aspose.Slides.Presentation samplePres = new Aspose.Slides.Presentation();
                    Aspose.Slides.ISlide sampleSlide = samplePres.Slides[0];
                    Aspose.Slides.IShape sampleShape = sampleSlide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 100, 100, 300, 200);
                    // Configure basic 3‑D properties
                    sampleShape.ThreeDFormat.Depth = 5.0;
                    sampleShape.ThreeDFormat.ExtrusionHeight = 10.0;
                    // Save the sample presentation
                    samplePres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePres.Dispose();
                }

                // Load the presentation
                Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation(inputPath);
                int threeDObjectCount = 0;

                // Iterate through all slides and shapes
                for (int slideIndex = 0; slideIndex < pres.Slides.Count; slideIndex++)
                {
                    Aspose.Slides.ISlide slide = pres.Slides[slideIndex];
                    for (int shapeIndex = 0; shapeIndex < slide.Shapes.Count; shapeIndex++)
                    {
                        Aspose.Slides.IShape shape = slide.Shapes[shapeIndex];
                        if (shape.ThreeDFormat != null)
                        {
                            threeDObjectCount++;
                            Aspose.Slides.IThreeDFormatEffectiveData effectiveData = shape.ThreeDFormat.GetEffective();
                            Console.WriteLine("Slide {0}, Shape {1}:", slideIndex + 1, shapeIndex + 1);
                            Console.WriteLine("  Depth: {0}", effectiveData.Depth);
                            Console.WriteLine("  Extrusion Height: {0}", effectiveData.ExtrusionHeight);
                            if (effectiveData.LightRig != null)
                            {
                                Console.WriteLine("  Light Rig Type: {0}", effectiveData.LightRig.LightType);
                            }
                            if (effectiveData.Camera != null)
                            {
                                Console.WriteLine("  Camera Type: {0}", effectiveData.Camera.CameraType);
                            }
                        }
                    }
                }

                Console.WriteLine("Total 3D objects found: {0}", threeDObjectCount);

                // Save the processed presentation
                pres.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                pres.Dispose();

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while processing the presentation: {0}", ex.Message);
                // If the exception is due to an unsupported file format, it will be caught here.
                return 1;
            }
        }
    }
}
