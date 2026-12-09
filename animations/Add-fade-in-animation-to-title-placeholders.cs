// -----------------------------------------------------------------------------
// Example: Add fade in animation to title placeholders using C#
// 
// Description:
// Demonstrates how to add a fade‑in animation effect to title placeholders in a
// PowerPoint PPTX file using C# and Aspose.Slides for .NET. The program creates a
// sample presentation if none exists, applies the animation to each title
// placeholder, and saves the modified file.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Fade Animation, Title Placeholder
// 
// Use Cases:
// - Automatically enhance title placeholders with fade‑in animations in batch PPTX files.
// - Build .NET tools that add predefined animations to generated presentations.
// - Integrate animation logic into PowerPoint generation pipelines.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.pptx");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pptx");

        // Create a sample presentation if the input file does not exist
        if (!File.Exists(inputPath))
        {
            Aspose.Slides.Presentation samplePresentation = new Aspose.Slides.Presentation();
            Aspose.Slides.ILayoutSlide titleLayout = samplePresentation.LayoutSlides[0];
            Aspose.Slides.ISlide titleSlide = samplePresentation.Slides.AddEmptySlide(titleLayout);

            // Set sample title text
            for (int shapeIndex = 0; shapeIndex < titleSlide.Shapes.Count; shapeIndex++)
            {
                Aspose.Slides.IShape shape = titleSlide.Shapes[shapeIndex];
                Aspose.Slides.IAutoShape autoShape = shape as Aspose.Slides.IAutoShape;
                if (autoShape != null && autoShape.Placeholder != null && autoShape.Placeholder.Type == Aspose.Slides.PlaceholderType.Title)
                {
                    autoShape.TextFrame.Text = "Sample Title";
                }
            }

            samplePresentation.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            samplePresentation.Dispose();
        }

        // Verify input file existence
        if (!File.Exists(inputPath))
        {
            Console.WriteLine("Input file does not exist: " + inputPath);
            Environment.Exit(1);
        }

        try
        {
            Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath);

            for (int slideIndex = 0; slideIndex < presentation.Slides.Count; slideIndex++)
            {
                Aspose.Slides.ISlide slide = presentation.Slides[slideIndex];

                for (int shapeIndex = 0; shapeIndex < slide.Shapes.Count; shapeIndex++)
                {
                    Aspose.Slides.IShape shape = slide.Shapes[shapeIndex];
                    Aspose.Slides.IAutoShape autoShape = shape as Aspose.Slides.IAutoShape;

                    if (autoShape != null && autoShape.Placeholder != null && autoShape.Placeholder.Type == Aspose.Slides.PlaceholderType.Title)
                    {
                        slide.Timeline.MainSequence.AddEffect(
                            autoShape,
                            Aspose.Slides.Animation.EffectType.Fade,
                            Aspose.Slides.Animation.EffectSubtype.None,
                            Aspose.Slides.Animation.EffectTriggerType.OnClick);
                    }
                }
            }

            presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            presentation.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error processing presentation: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
