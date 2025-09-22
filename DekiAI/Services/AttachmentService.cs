using System.Text;
using DekiAI.Models;
using Microsoft.Extensions.Logging;

namespace DekiAI.Services;

public class AttachmentService : IAttachmentService
{
    private readonly ILogger<AttachmentService> _logger;
    private const int MaxFileSize = 1048576; // 1MB
    private readonly HashSet<string> _supportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".md", ".cs", ".js", ".ts", ".json", ".xml", ".html", ".css", ".py", ".java", ".cpp", ".c", ".h",
        ".yml", ".yaml", ".toml", ".ini", ".cfg", ".conf", ".log", ".sql", ".sh", ".bat", ".ps1", ".php", ".rb",
        ".go", ".rs", ".kt", ".swift", ".dart", ".vue", ".jsx", ".tsx", ".scss", ".less", ".svg", ".dockerfile"
    };

    public AttachmentService(ILogger<AttachmentService> logger)
    {
        _logger = logger;
    }

    public async Task<Attachment> ProcessFileAttachmentAsync(string filePath)
    {
        _logger.LogDebug("Processing file attachment: {FilePath}", filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        if (!IsValidFileForAttachment(filePath))
        {
            throw new ArgumentException($"File type not supported for attachment: {Path.GetExtension(filePath)}");
        }

        var fileInfo = new FileInfo(filePath);
        
        if (fileInfo.Length > MaxFileSize)
        {
            throw new ArgumentException($"File size ({FormatFileSize(fileInfo.Length)}) exceeds maximum allowed size ({FormatFileSize(MaxFileSize)})");
        }

        var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
        
        // Check for binary content by looking for null bytes
        if (content.Contains('\0'))
        {
            throw new ArgumentException("Binary files are not supported for attachments");
        }

        var attachment = new Attachment
        {
            FilePath = fileInfo.FullName,
            FileName = fileInfo.Name,
            Content = content,
            ContentType = GetContentType(fileInfo.Extension),
            FileSize = fileInfo.Length,
            CreatedAt = DateTime.Now
        };

        _logger.LogInformation("Successfully processed attachment: {FileName} ({Size})", 
            attachment.FileName, FormatFileSize(attachment.FileSize));

        return attachment;
    }

    public async Task<List<Attachment>> ProcessMultipleFileAttachmentsAsync(IEnumerable<string> filePaths)
    {
        var attachments = new List<Attachment>();
        var errors = new List<string>();

        foreach (var filePath in filePaths)
        {
            try
            {
                var attachment = await ProcessFileAttachmentAsync(filePath);
                attachments.Add(attachment);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to process attachment {FilePath}: {Error}", filePath, ex.Message);
                errors.Add($"{filePath}: {ex.Message}");
            }
        }

        if (errors.Any() && !attachments.Any())
        {
            throw new AggregateException("Failed to process any attachments", 
                errors.Select(e => new Exception(e)));
        }

        if (errors.Any())
        {
            _logger.LogWarning("Some attachments failed to process: {Errors}", string.Join("; ", errors));
        }

        return attachments;
    }

    public bool IsValidFileForAttachment(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        var extension = Path.GetExtension(filePath);
        return _supportedExtensions.Contains(extension);
    }

    public string FormatAttachmentsForChat(List<Attachment> attachments)
    {
        if (!attachments.Any())
            return string.Empty;

        var sb = new StringBuilder();
        sb.AppendLine("\n📎 **Attached Files:**");

        foreach (var attachment in attachments)
        {
            sb.AppendLine($"\n**File: {attachment.FileName}** ({FormatFileSize(attachment.FileSize)})");
            sb.AppendLine("```");
            sb.AppendLine(attachment.Content);
            sb.AppendLine("```");
        }

        return sb.ToString();
    }

    private string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".txt" => "text/plain",
            ".md" => "text/markdown",
            ".cs" => "text/x-csharp",
            ".js" => "text/javascript",
            ".ts" => "text/typescript",
            ".json" => "application/json",
            ".xml" => "application/xml",
            ".html" => "text/html",
            ".css" => "text/css",
            ".py" => "text/x-python",
            ".java" => "text/x-java",
            ".cpp" or ".c" => "text/x-c",
            ".h" => "text/x-c-header",
            ".yml" or ".yaml" => "text/yaml",
            ".sql" => "text/x-sql",
            ".sh" => "text/x-shellscript",
            ".bat" => "text/x-batch",
            ".ps1" => "text/x-powershell",
            ".php" => "text/x-php",
            ".rb" => "text/x-ruby",
            ".go" => "text/x-go",
            ".rs" => "text/x-rust",
            ".kt" => "text/x-kotlin",
            ".swift" => "text/x-swift",
            ".dart" => "text/x-dart",
            ".vue" => "text/x-vue",
            ".jsx" => "text/jsx",
            ".tsx" => "text/tsx",
            ".scss" => "text/x-scss",
            ".less" => "text/x-less",
            ".svg" => "image/svg+xml",
            _ => "text/plain"
        };
    }

    private static string FormatFileSize(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int counter = 0;
        decimal number = bytes;

        while (Math.Round(number / 1024) >= 1)
        {
            number /= 1024;
            counter++;
        }

        return $"{number:n1} {suffixes[counter]}";
    }
}
