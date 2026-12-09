// -----------------------------------------------------------------------------
// Example: Load PPTX 3D JPEG Texture Using C#
// 
// Description:
// Demonstrates loading an existing PPTX file (or creating one if missing),
// adding a JPEG image as a texture to a 3‑D rectangle shape, configuring basic
// 3‑D material and extrusion settings, and saving the modified presentation.
// Utilizes Aspose.Slides for .NET to manipulate PowerPoint files.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, JPEG, Texture, 3D, Presentation
// 
// Use Cases:
// - Apply a JPEG texture to a 3‑D shape in an existing PowerPoint file.
// - Automate texture mapping for 3‑D objects in presentations.
// - Build .NET tools that modify PPTX files with custom 3‑D visual effects.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace LoadPptx3dJpegTexture
{
    class Program
    {
        static void Main(string[] args)
        {
            string presentationPath = "input.pptx";
            string textureImagePath = "texture.jpg";
            string outputPath = "output.pptx";

            // Ensure input presentation exists; create a minimal one if missing
            if (!File.Exists(presentationPath))
            {
                try
                {
                    Aspose.Slides.Presentation placeholderPresentation = new Aspose.Slides.Presentation();
                    placeholderPresentation.Save(presentationPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    placeholderPresentation.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create placeholder presentation: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            // Ensure texture image exists; create a simple JPEG if missing
            if (!File.Exists(textureImagePath))
            {
                try
                {
                    Bitmap bmp = new Bitmap(200, 200);
                    Graphics g = Graphics.FromImage(bmp);
                    g.Clear(Color.Blue);
                    g.Dispose();
                    bmp.Save(textureImagePath, ImageFormat.Jpeg);
                    bmp.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create placeholder texture image: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(presentationPath);

                // Add JPEG image to the presentation's image collection
                byte[] imageBytes = File.ReadAllBytes(textureImagePath);
                Aspose.Slides.IPPImage textureImage = presentation.Images.AddImage(imageBytes);

                // Add a rectangle shape to act as the 3‑D object
                Aspose.Slides.IAutoShape shape = presentation.Slides[0].Shapes.AddAutoShape(
                    Aspose.Slides.ShapeType.Rectangle, 100, 100, 300, 200);

                // Configure 3‑D material and extrusion
                shape.ThreeDFormat.Material = Aspose.Slides.MaterialPresetType.Plastic;
                shape.ThreeDFormat.Depth = 5.0;
                shape.ThreeDFormat.ExtrusionHeight = 100.0;

                // Apply JPEG texture as picture fill
                shape.FillFormat.FillType = Aspose.Slides.FillType.Picture;
                shape.FillFormat.PictureFillFormat.Picture.Image = textureImage;

                // Save the modified presentation
                presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                presentation.Dispose();

                Console.WriteLine("Presentation saved successfully to " + outputPath);
            }
            catch (NotSupportedException)
            {
                Console.WriteLine("Error: The file format is not supported.");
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
