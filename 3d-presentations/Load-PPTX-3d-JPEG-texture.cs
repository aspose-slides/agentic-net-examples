// -----------------------------------------------------------------------------
// Example: Load PPTX 3D JPEG Texture Using C#
// 
// Description:
// Demonstrates loading an existing PPTX file (or creating one if missing),
// adding a rectangle shape with 3‑D extrusion, applying a JPEG image as a
// picture texture, configuring basic material settings, and saving the result.
// Uses Aspose.Slides for .NET to manipulate PowerPoint PPTX files.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, JPEG, Texture, 3D
// 
// Use Cases:
// - Apply a custom JPEG texture to a 3‑D shape in a presentation.
// - Automate creation of 3‑D visual effects for PowerPoint slides.
// - Generate sample PPTX files with textured 3‑D objects programmatically.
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

            // Ensure the presentation file exists; create a simple one if missing
            if (!File.Exists(presentationPath))
            {
                try
                {
                    using (Aspose.Slides.Presentation newPres = new Aspose.Slides.Presentation())
                    {
                        newPres.Save(presentationPath, Aspose.Slides.Export.SaveFormat.Pptx);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample presentation: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            // Ensure the texture image exists; create a simple JPEG if missing
            if (!File.Exists(textureImagePath))
            {
                try
                {
                    using (Bitmap bmp = new Bitmap(200, 200))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(Color.Blue);
                        }
                        bmp.Save(textureImagePath, ImageFormat.Jpeg);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample texture image: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                using (Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation(presentationPath))
                {
                    // Add JPEG image to the presentation's image collection
                    Aspose.Slides.IPPImage textureImage;
                    using (FileStream imageStream = new FileStream(textureImagePath, FileMode.Open, FileAccess.Read))
                    {
                        textureImage = presentation.Images.AddImage(imageStream);
                    }

                    // Add a rectangle shape to act as the 3‑D object
                    Aspose.Slides.IAutoShape shape = presentation.Slides[0].Shapes.AddAutoShape(
                        Aspose.Slides.ShapeType.Rectangle, 100, 100, 300, 200);

                    // Configure basic 3‑D material and extrusion
                    shape.ThreeDFormat.Material = Aspose.Slides.MaterialPresetType.Plastic;
                    shape.ThreeDFormat.Depth = 5.0;
                    shape.ThreeDFormat.ExtrusionHeight = 100.0;

                    // Apply JPEG texture as picture fill
                    shape.FillFormat.FillType = Aspose.Slides.FillType.Picture;
                    shape.FillFormat.PictureFillFormat.Picture.Image = textureImage;

                    // Save the modified presentation
                    presentation.Save(outputPath, Aspose.Slides.Export.SaveFormat.Pptx);
                }

                Console.WriteLine("Presentation saved successfully to " + outputPath);
            }
            catch (NotSupportedException)
            {
                // Format not supported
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
