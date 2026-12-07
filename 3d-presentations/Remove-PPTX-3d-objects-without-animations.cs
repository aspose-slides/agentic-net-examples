// -----------------------------------------------------------------------------
// Example: Remove 3D Shapes Without Animations from PPTX using C#
//
// Description:
// This console program loads a PowerPoint PPTX file, identifies shapes that have
// 3‑D formatting but no associated animation effects, removes those shapes, and
// saves the cleaned presentation. If the input file does not exist, a sample
// presentation with both animated and non‑animated 3‑D shapes is created.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Remove 3D Shapes, Animation, Cleanup
//
// Use Cases:
// - Clean up presentations by deleting unused 3‑D objects before distribution.
// - Prepare PPTX files for platforms that lack 3‑D rendering support.
// - Automate preprocessing of slides in a document workflow pipeline.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string inputPath = "input.pptx";
        string outputPath = "output.pptx";

        if (!File.Exists(inputPath))
        {
            try
            {
                Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
                Aspose.Slides.ISlide sampleSlide = samplePresentation.Slides[0];

                // Add a non‑animated 3‑D rectangle
                Aspose.Slides.IShape shapeNoAnim = sampleSlide.Shapes.AddAutoShape(
                    Aspose.Slides.ShapeType.Rectangle, 50, 50, 200, 100);
                shapeNoAnim.ThreeDFormat.Depth = 5;

                // Add an animated 3‑D ellipse
                Aspose.Slides.IShape shapeAnim = sampleSlide.Shapes.AddAutoShape(
                    Aspose.Slides.ShapeType.Ellipse, 300, 50, 200, 100);
                shapeAnim.ThreeDFormat.Depth = 5;
                sampleSlide.Timeline.MainSequence.AddEffect(
                    shapeAnim,
                    Aspose.Slides.Animation.EffectType.Appear,
                    Aspose.Slides.Animation.EffectSubtype.None,
                    0);

                samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                samplePresentation.Dispose();
                Console.WriteLine("Sample input file created: " + inputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating sample presentation: " + ex.Message);
                Environment.Exit(1);
            }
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

        foreach (Aspose.Slides.ISlide slide in presentation.Slides)
        {
            List<Aspose.Slides.IShape> shapesToRemove = new List<Aspose.Slides.IShape>();
            foreach (Aspose.Slides.IShape shape in slide.Shapes)
            {
                if (shape.ThreeDFormat != null && shape.ThreeDFormat.Depth > 0)
                {
                    bool hasAnimation = false;
                    Aspose.Slides.Animation.ISequence mainSeq = slide.Timeline.MainSequence;
                    for (int i = 0; i < mainSeq.Count; i++)
                    {
                        Aspose.Slides.Animation.IEffect effect = mainSeq[i];
                        if (effect.TargetShape == shape)
                        {
                            hasAnimation = true;
                            break;
                        }
                    }
                    if (!hasAnimation)
                    {
                        shapesToRemove.Add(shape);
                    }
                }
            }

            foreach (Aspose.Slides.IShape shape in shapesToRemove)
            {
                slide.Shapes.Remove(shape);
            }
        }

        try
        {
            presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            Console.WriteLine("Processed presentation saved as: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving presentation: " + ex.Message);
            Environment.Exit(1);
        }
        finally
        {
            if (presentation != null)
            {
                presentation.Dispose();
            }
        }
    }
}
