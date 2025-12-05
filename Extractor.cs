using System.Text;
using MsgReader.Outlook;

namespace StuMsgExtractor;

public static class Extractor
{
    public static void Extract(string msgPath, string outputRoot)
    {
        Directory.CreateDirectory(outputRoot);
        using var message = new Storage.Message(msgPath);

        var messageFolderName = Path.GetFileNameWithoutExtension(msgPath) ?? "message";
        var rootFolder = Path.Combine(outputRoot, messageFolderName);
        Directory.CreateDirectory(rootFolder);

        ExtractMessage(message, rootFolder);
    }

    private static void ExtractMessage(Storage.Message message, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        SaveBody(message, outputDirectory);

        var index = 1;
        foreach (var attachment in message.Attachments ?? new List<object>())
        {
            switch (attachment)
            {
                case Storage.Attachment fileAttachment:
                {
                    var fileName = BuildFileName(fileAttachment.FileName, index, "attachment");
                    var targetPath = Path.Combine(outputDirectory, fileName);

                    File.WriteAllBytes(targetPath, fileAttachment.Data);

                    if (LooksLikeMsg(fileName))
                    {
                        using var nestedStream = new MemoryStream(fileAttachment.Data);
                        using var nestedMessage = new Storage.Message(nestedStream);

                        var nestedFolderName = Path.GetFileNameWithoutExtension(fileName) ?? $"message-{index}";
                        var nestedFolder = Path.Combine(outputDirectory, nestedFolderName);

                        ExtractMessage(nestedMessage, nestedFolder);
                    }

                    break;
                }
                case Storage.Message embeddedMessage:
                {
                    var nestedFileName = EnsureMsgExtension(BuildFileName(embeddedMessage.FileName, index, "message"));
                    nestedFileName = SanitizeFileName(nestedFileName);

                    var nestedFilePath = Path.Combine(outputDirectory, nestedFileName);
                    try
                    {
                        embeddedMessage.Save(nestedFilePath);
                    }
                    catch (Exception saveEx)
                    {
                        Console.Error.WriteLine($"Warning: failed to save embedded message to {nestedFilePath}: {saveEx.Message}");
                    }

                    var nestedFolderName = Path.GetFileNameWithoutExtension(nestedFileName) ?? $"message-{index}";
                    var nestedFolder = Path.Combine(outputDirectory, nestedFolderName);

                    ExtractMessage(embeddedMessage, nestedFolder);
                    embeddedMessage.Dispose();
                    break;
                }
                default:
                    break;
            }

            index++;
        }
    }

    private static void SaveBody(Storage.Message message, string outputDirectory)
    {
        if (!string.IsNullOrWhiteSpace(message.BodyHtml))
        {
            File.WriteAllText(Path.Combine(outputDirectory, "body.html"), message.BodyHtml);
        }

        if (!string.IsNullOrWhiteSpace(message.BodyText))
        {
            File.WriteAllText(Path.Combine(outputDirectory, "body.txt"), message.BodyText);
        }
    }

    private static string BuildFileName(string? providedName, int index, string prefix)
    {
        var name = string.IsNullOrWhiteSpace(providedName)
            ? $"{prefix}-{index}"
            : providedName;

        return SanitizeFileName(name);
    }

    private static string EnsureMsgExtension(string name) =>
        Path.HasExtension(name)
            ? name
            : $"{name}.msg";

    private static bool LooksLikeMsg(string fileName) =>
        fileName.EndsWith(".msg", StringComparison.OrdinalIgnoreCase);

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(name.Length);

        foreach (var ch in name)
        {
            builder.Append(Array.IndexOf(invalid, ch) >= 0 ? '_' : ch);
        }

        return builder.ToString();
    }
}
