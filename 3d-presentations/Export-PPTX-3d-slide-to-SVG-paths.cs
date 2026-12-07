// -----------------------------------------------------------------------------
// Example: Export 3D Slide from PPTX to SVG Paths using C#
//
// Description:
// Demonstrates loading a PowerPoint PPTX file, creating a sample presentation
// if the input file is missing, and exporting the first slide (including any
// 3D objects) to an SVG file using Aspose.Slides for .NET. The resulting SVG
// contains vector paths representing the slide content.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, SVG, Export, 3D, Slide, Paths
//
// Use Cases:
// - Automate conversion of PPTX slides with 3D content to scalable SVG graphics.
// - Integrate slide rendering into .NET applications for reporting or visualization.
// - Validate slide export pipelines in CI/CD environments.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace SvgExportExample
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.pptx";
            string outputPath = "slide.svg";

            if (args.Length >= 2)
            {
                inputPath = args[0];
                outputPath = args[1];
            }

            if (!File.Exists(inputPath))
            {
                try
                {
                    using (Aspose.Slides.Presentation samplePres = new Aspose.Slides.Presentation())
                    {
                        Aspose.Slides.ISlide slide = samplePres.Slides[0];
                        Aspose.Slides.IAutoShape shape = slide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 50, 50, 300, 150);
                        shape.TextFrame.Text = "Sample Slide";
                        samplePres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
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
                using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation(inputPath))
                {
                    Aspose.Slides.Export.SVGOptions svgOptions = new Aspose.Slides.Export.SVGOptions();
                    using (FileStream fs = File.Create(outputPath))
                    {
                        pres.Slides[0].WriteAsSvg(fs, svgOptions);
                    }

                    pres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }
            catch (NotSupportedException)
            {
                Console.WriteLine("The specified file format is not supported for SVG conversion.");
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
