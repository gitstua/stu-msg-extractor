using MsgReader.Outlook;
using StuMsgExtractor;

return Run(args);

static int Run(string[] arguments)
{
    if (arguments.Length == 0 || arguments[0] is "-h" or "--help")
    {
        PrintUsage();
        return 1;
    }

    var sourcePath = Path.GetFullPath(arguments[0]);
    if (!File.Exists(sourcePath))
    {
        Console.Error.WriteLine($"Source .msg file not found: {sourcePath}");
        return 1;
    }

    var outputRoot = arguments.Length > 1
        ? arguments[1]
        : Path.Combine(Path.GetDirectoryName(sourcePath) ?? Directory.GetCurrentDirectory(),
            Path.GetFileNameWithoutExtension(sourcePath) ?? "output");

    outputRoot = Path.GetFullPath(outputRoot);

    try
    {
        Console.WriteLine($"Extracting attachments from {sourcePath}");
        Extractor.Extract(sourcePath, outputRoot);
        Console.WriteLine($"Attachments written to {outputRoot}");
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine("Extraction failed:");
        Console.Error.WriteLine(ex);
        return 1;
    }
}

static void PrintUsage()
{
    Console.WriteLine("Usage: dotnet run -- <path-to-msg> [output-folder]");
    Console.WriteLine("Extracts all attachments (recursing into nested .msg attachments).");
}
