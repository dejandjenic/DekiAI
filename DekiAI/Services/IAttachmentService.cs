using DekiAI.Models;

namespace DekiAI.Services;

public interface IAttachmentService
{
    Task<Attachment> ProcessFileAttachmentAsync(string filePath);
    Task<List<Attachment>> ProcessMultipleFileAttachmentsAsync(IEnumerable<string> filePaths);
    bool IsValidFileForAttachment(string filePath);
    string FormatAttachmentsForChat(List<Attachment> attachments);
}
