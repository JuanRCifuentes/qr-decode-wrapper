using OpenCvSharp;

using var detector = new QRCodeDetector();

while (Console.ReadLine() is { } line)
{
    var path = line.Trim();
    if (path.Length == 0)
        continue;

    ProcessOne(path, detector);
    Console.Out.Flush();
    Console.Error.Flush();
}

Environment.ExitCode = 0;
return;

static void ProcessOne(string inputPath, QRCodeDetector detector)
{
    try
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"ERR File not found: {inputPath}");
            return;
        }

        using var img = Cv2.ImRead(inputPath);
        if (img.Empty())
        {
            Console.Error.WriteLine($"ERR Failed to load image: {inputPath}");
            return;
        }

        var decoded = detector.DetectAndDecode(img, out _);
        
        if (!string.IsNullOrEmpty(decoded))
            Console.WriteLine(decoded);
        else
            Console.Error.WriteLine("No QR code found.");
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"ERR {ex.Message}");
    }
}