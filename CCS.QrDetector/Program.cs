using OpenCvSharp;

const string usage = "Usage: <path-to-file>";

if (args.Length != 1)
{
    Console.WriteLine(usage);
    Environment.ExitCode = 2;
    return;
}

var inputPath = args[0];
if (!File.Exists(inputPath))
{
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine(Path.GetFileName(inputPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)));

try
{
    using var img = Cv2.ImRead(inputPath, ImreadModes.Color);
    if (img.Empty())
    {
        Console.Error.WriteLine("Failed to load image.");
        Environment.ExitCode = 3;
        return;
    }

    using var detector = new QRCodeDetector();
    var decoded = detector.DetectAndDecode(img, out var points);

    if (!string.IsNullOrEmpty(decoded))
    {
        Console.WriteLine($"QR valid: {decoded}");
        Environment.ExitCode = 0;
        return;
    }

    Console.Error.WriteLine("No valid QR code found.");
    Environment.ExitCode = 3;
    return;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"QR validation error: {ex.Message}");
    Environment.ExitCode = 3;
    return;
}