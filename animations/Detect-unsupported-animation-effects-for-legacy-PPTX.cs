// -----------------------------------------------------------------------------
// Example: Detect unsupported animation effects for legacy PPTX using C#
// 
// Description:
// This console program creates a sample PPTX file if none exists, adds an
// animation effect that is not supported by older PowerPoint versions, scans
// the presentation to detect such unsupported effects, reports their locations,
// and saves the modified presentation. It demonstrates how to use Aspose.Slides
// for .NET to validate animation compatibility for legacy PowerPoint versions.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Detect, Unsupported, Animation, Effects
// 
// Use Cases:
// - Identify legacy‑incompatible animation effects in PPTX files.
// - Automate validation of presentations before distribution to older PowerPoint versions.
// - Integrate animation compatibility checks into .NET build or CI pipelines.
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

        try
        {
            if (!File.Exists(inputPath))
            {
                using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation())
                {
                    Aspose.Slides.ISlide slide = pres.Slides[0];
                    Aspose.Slides.IAutoShape shape = (Aspose.Slides.IAutoShape)slide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Rectangle, 100, 100, 200, 50);
                    slide.Timeline.MainSequence.AddEffect(shape, Aspose.Slides.Animation.EffectType.FadedZoom, Aspose.Slides.Animation.EffectSubtype.None, Aspose.Slides.Animation.EffectTriggerType.OnClick);
                    pres.Save(inputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }

            using (Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(inputPath))
            {
                Aspose.Slides.Animation.EffectType[] unsupportedEffects = new Aspose.Slides.Animation.EffectType[]
                {
                    Aspose.Slides.Animation.EffectType.FadedZoom,
                    Aspose.Slides.Animation.EffectType.PathUser,
                    Aspose.Slides.Animation.EffectType.PathFootball
                };

                foreach (Aspose.Slides.ISlide slide in presentation.Slides)
                {
                    Aspose.Slides.Animation.ISequence mainSequence = slide.Timeline.MainSequence;
                    for (int i = 0; i < mainSequence.Count; i++)
                    {
                        Aspose.Slides.Animation.IEffect effect = mainSequence[i];
                        foreach (Aspose.Slides.Animation.EffectType unsupported in unsupportedEffects)
                        {
                            if (effect.Type == unsupported)
                            {
                                Console.WriteLine("Unsupported effect " + unsupported.ToString() + " found on slide " + slide.SlideNumber);
                            }
                        }
                    }
                }

                presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
            }
        }
        catch (Exception ex)
        {
            // Comment: format not supported
            Console.WriteLine("Error: " + ex.Message);
            Environment.Exit(1);
        }
    }
}
