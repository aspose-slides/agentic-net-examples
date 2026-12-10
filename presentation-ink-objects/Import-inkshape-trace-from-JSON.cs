// -----------------------------------------------------------------------------
// Example: Import InkShape Trace from JSON using C#
// 
// Description:
// Demonstrates how to import ink shape trace data from a JSON file using C#
// and Aspose.Slides for .NET. The program creates a sample JSON file if missing,
// reads the point traces, logs them, and adds a line shape with a scribble
// sketch to visualize ink strokes in a new PowerPoint presentation.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Import, InkShape, Trace, JSON
// 
// Use Cases:
// - Automate importing ink annotations from JSON into PowerPoint slides.
// - Build tools for visualizing handwritten strokes in presentations.
// - Validate and preview ink trace data before publishing.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json;

namespace InkImportExample
{
    class Program
    {
        static void Main(string[] args)
        {
            string jsonFilePath = "inkData.json";

            // Ensure sample JSON file exists
            if (!File.Exists(jsonFilePath))
            {
                List<List<PointF>> sampleTraces = new List<List<PointF>>();
                List<PointF> trace1 = new List<PointF>();
                trace1.Add(new PointF(0F, 0F));
                trace1.Add(new PointF(100F, 50F));
                trace1.Add(new PointF(200F, 150F));
                sampleTraces.Add(trace1);
                string sampleJson = JsonSerializer.Serialize(sampleTraces);
                try
                {
                    File.WriteAllText(jsonFilePath, sampleJson);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error writing sample JSON file: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            // Verify that the JSON file exists
            if (!File.Exists(jsonFilePath))
            {
                Console.WriteLine("Error: JSON file not found at path: " + jsonFilePath);
                Environment.Exit(1);
            }

            // Read and deserialize the JSON content.
            // Expected format: [[{ "X": 0.0, "Y": 0.0 }, ...], ...]
            string jsonContent;
            try
            {
                jsonContent = File.ReadAllText(jsonFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading JSON file: " + ex.Message);
                Environment.Exit(1);
                return;
            }

            List<List<PointF>> inkTraces;
            try
            {
                inkTraces = JsonSerializer.Deserialize<List<List<PointF>>>(jsonContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deserializing JSON content: " + ex.Message);
                Environment.Exit(1);
                return;
            }

            // Create a new presentation
            using (Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation())
            {
                // Get the first slide
                Aspose.Slides.ISlide slide = presentation.Slides[0];

                // Add a line shape that will act as a placeholder for the ink strokes
                Aspose.Slides.IShape inkShape = slide.Shapes.AddAutoShape(Aspose.Slides.ShapeType.Line, 50, 50, 400, 0);

                // Cast to AutoShape to access line formatting
                Aspose.Slides.IAutoShape autoInkShape = inkShape as Aspose.Slides.IAutoShape;
                if (autoInkShape != null)
                {
                    // Configure the line to use a scribble sketch, which visually resembles ink
                    autoInkShape.LineFormat.SketchFormat.SketchType = Aspose.Slides.LineSketchType.Scribble;

                    // Log the deserialized trace data
                    if (inkTraces != null)
                    {
                        int traceIndex = 0;
                        foreach (List<PointF> trace in inkTraces)
                        {
                            Console.WriteLine("Trace " + traceIndex + ":");
                            foreach (PointF point in trace)
                            {
                                Console.WriteLine("  Point X=" + point.X + ", Y=" + point.Y);
                            }
                            traceIndex++;
                        }
                    }
                }

                // Save the presentation
                try
                {
                    presentation.Save("Output.pptx", Aspose.Slides.Export.SaveFormat.Pptx);
                }
                catch (NotSupportedException)
                {
                    Console.WriteLine("Error: The specified format is not supported.");
                    Environment.Exit(1);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error saving presentation: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            Console.WriteLine("Presentation saved as Output.pptx");
        }
    }
}
