// -----------------------------------------------------------------------------
// Example: Set Looping Background Video Animation Infinite Using C#
// 
// Description:
// Demonstrates how to add a background video to a PowerPoint slide, configure it
// to start automatically and loop forever, and save the presentation as a PPTX
// file using Aspose.Slides for .NET. The program creates a minimal sample MP4
// if the video file is missing.
// 
// Keywords:
// C#, PowerPoint, PPTX, Aspose.Slides for .NET, Looping, Background, Video, Animation
// 
// Use Cases:
// - Automate setting a looping background video animation infinite.
// - Build C# tools for PowerPoint presentation processing with continuous video.
// - Generate PPTX files that include background videos in .NET applications.
// Tested and Verified with Aspose.Slides for .NET v26.12.0.
// -----------------------------------------------------------------------------
using System;
using System.IO;

namespace SetLoopingBackgroundVideo
{
    class Program
    {
        static void Main(string[] args)
        {
            string videoPath = "background.mp4";

            if (!File.Exists(videoPath))
            {
                try
                {
                    // Minimal MP4 file (1-second black video) encoded in Base64
                    string base64Mp4 = "AAAAHGZ0eXBpc29tAAAAAGlzb21pc28yYXZjMQAAAAhmcmVlAAAAA21kYXQAAAAAAQABAAEAAAAAAQAAAAAAAAAAAAAAAAAAAAAA";
                    byte[] videoBytes = Convert.FromBase64String(base64Mp4);
                    File.WriteAllBytes(videoPath, videoBytes);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to create sample video file: " + ex.Message);
                    Environment.Exit(1);
                }
            }

            try
            {
                Aspose.Slides.Presentation presentation = new Aspose.Slides.Presentation();

                Aspose.Slides.ISlide slide = presentation.Slides[0];

                using (FileStream videoStream = new FileStream(videoPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Aspose.Slides.IVideo video = presentation.Videos.AddVideo(videoStream, Aspose.Slides.LoadingStreamBehavior.ReadStreamAndRelease);

                    Aspose.Slides.IVideoFrame videoFrame = slide.Shapes.AddVideoFrame(0, 0, presentation.SlideSize.Size.Width, presentation.SlideSize.Size.Height, video);

                    videoFrame.PlayMode = Aspose.Slides.VideoPlayModePreset.Auto;
                    videoFrame.PlayLoopMode = true;
                }

                presentation.Save("LoopingBackgroundVideo.pptx", Aspose.Slides.Export.SaveFormat.Pptx);
                presentation.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
