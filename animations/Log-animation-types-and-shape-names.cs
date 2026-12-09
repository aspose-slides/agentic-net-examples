// -----------------------------------------------------------------------------
// Example: Log animation types and shape names in a PowerPoint presentation
//
// Description:
// Demonstrates loading a PPTX file, iterating through each slide's main animation
// sequence, and logging each effect's type together with the target shape's name.
// If the input file does not exist, a sample presentation with an animation is
// created. The presentation is saved after processing using Aspose.Slides for .NET.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, animation logging, effect type, shape name
//
// Use Cases:
// - Audit animation effects and associated shapes in existing presentations.
// - Generate reports on slide animations for quality control.
// - Validate animation sequences before publishing.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace AnimationLogger
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "input.pptx";
            string outputPath = "output.pptx";

            try
            {
                // Ensure input file exists; if not, create a sample presentation with an animation.
                if (!File.Exists(inputPath))
                {
                    Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                    Aspose.Slides.ISlide sampleSlide = samplePresentation.Slides[0];
                    Aspose.Slides.IShape sampleShape = sampleSlide.Shapes.AddAutoShape(
                        Aspose.Slides.ShapeType.Rectangle, 100, 100, 200, 50, false);
                    sampleShape.Name = "SampleRectangle";

                    // Add a simple Fly animation to the shape.
                    Aspose.Slides.Animation.ISequence mainSeq = sampleSlide.Timeline.MainSequence;
                    mainSeq.AddEffect(sampleShape, Aspose.Slides.Animation.EffectType.Fly, Aspose.Slides.Animation.EffectSubtype.None, 0);

                    samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    samplePresentation.Dispose();
                }

                // Load the presentation.
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);

                // Iterate through all slides.
                foreach (Aspose.Slides.ISlide slide in presentation.Slides)
                {
                    Aspose.Slides.Animation.ISequence mainSequence = slide.Timeline.MainSequence;

                    // Iterate through each effect in the main sequence.
                    foreach (Aspose.Slides.Animation.IEffect effect in mainSequence)
                    {
                        Aspose.Slides.Animation.EffectType effectType = effect.Type;
                        Aspose.Slides.IShape targetShape = effect.TargetShape;
                        string shapeName = (targetShape != null) ? targetShape.Name : "None";

                        Console.WriteLine("Slide " + slide.SlideNumber + ": Effect Type = " + effectType + ", Shape = " + shapeName);
                    }
                }

                // Save the presentation after processing.
                presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                presentation.Dispose();

                Environment.Exit(0);
            }
            catch (NotSupportedException)
            {
                Console.WriteLine("The file format is not supported.");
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
