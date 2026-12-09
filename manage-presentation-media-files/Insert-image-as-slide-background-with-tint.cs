// -----------------------------------------------------------------------------
// Example: Insert image as slide background with tint using C#
//
// Description:
// Demonstrates how to set an image as the background of a PowerPoint slide and apply a semi‑transparent blue tint overlay using Aspose.Slides for .NET. The program creates a presentation, ensures a sample background image exists, applies it, adds a 50% transparent blue rectangle, and saves the PPTX file.
//
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Insert image background, Tint, Slide styling
//
// Use Cases:
// - Automate adding branded tinted backgrounds to presentations.
// - Generate slide decks with consistent visual themes programmatically.
// - Prepare PPTX files for marketing or reporting with custom background effects.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace InsertImageBackgroundWithTint
{
    class Program
    {
        static void Main(string[] args)
        {
            string imagePath = "background.jpg";

            // Ensure sample background image exists
            if (!File.Exists(imagePath))
            {
                try
                {
                    using (Bitmap bmp = new Bitmap(800, 600))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(Color.LightGray);
                        }
                        bmp.Save(imagePath, ImageFormat.Jpeg);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error creating sample image: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                using (Aspose.Slides.Presentation pres = new Aspose.Slides.Presentation())
                {
                    byte[] imageBytes = File.ReadAllBytes(imagePath);
                    Aspose.Slides.IPPImage backgroundImage = pres.Images.AddImage(imageBytes);

                    Aspose.Slides.IBackground slideBackground = pres.Slides[0].Background;
                    slideBackground.Type = Aspose.Slides.BackgroundType.OwnBackground;
                    slideBackground.FillFormat.FillType = Aspose.Slides.FillType.Picture;
                    slideBackground.FillFormat.PictureFillFormat.PictureFillMode = Aspose.Slides.PictureFillMode.Stretch;
                    slideBackground.FillFormat.PictureFillFormat.Picture.Image = backgroundImage;

                    float slideWidth = pres.SlideSize.Size.Width;
                    float slideHeight = pres.SlideSize.Size.Height;

                    Aspose.Slides.IShape overlayShape = pres.Slides[0].Shapes.AddAutoShape(
                        Aspose.Slides.ShapeType.Rectangle, 0, 0, slideWidth, slideHeight);
                    overlayShape.FillFormat.FillType = Aspose.Slides.FillType.Solid;
                    overlayShape.FillFormat.SolidFillColor.Color = Color.FromArgb(128, Color.Blue);

                    // Remove outline
                    overlayShape.LineFormat.FillFormat.FillType = Aspose.Slides.FillType.Solid;
                    overlayShape.LineFormat.FillFormat.SolidFillColor.Color = Color.Transparent;

                    pres.Save("OutputWithBackgroundAndTint.pptx", Aspose.Slides.Export.SaveFormat.Pptx);
                }
            }
            catch (NotSupportedException)
            {
                Console.WriteLine("Error: The specified file format is not supported.");
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
