using DekiAI.Models;

namespace DekiAI.Services;

public interface IOllamaService
{
    Task<OllamaResponse> ChatAsync(List<Message> messages, List<Tool>? tools = null);
    Task<bool> IsModelAvailableAsync();
}
