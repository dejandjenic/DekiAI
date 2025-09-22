using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DekiAI.Models;
using DekiAI.Utils;
using Microsoft.Extensions.Logging;

namespace DekiAI.Services;

public class OllamaService : IOllamaService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaConfiguration _config;
    private readonly ILogger<OllamaService> _logger;

    public OllamaService(HttpClient httpClient, OllamaConfiguration config, ILogger<OllamaService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_config.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds);
    }

    public async Task<OllamaResponse> ChatAsync(List<Message> messages, List<Tool>? tools = null)
    {
        var request = new OllamaRequest
        {
            Model = _config.ModelName,
            Messages = messages,
            Tools = tools,
            Stream = false
        };

        var jsonContent = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonSnakeCaseNamingPolicy.Instance
        });

        _logger.LogDebug("Sending request to Ollama: {Request}", jsonContent);

        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync("/api/chat", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            _logger.LogDebug("Received response from Ollama: {Response}", responseContent);

            try
            {
                var ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonSnakeCaseNamingPolicy.Instance
                });

                return ollamaResponse ?? throw new InvalidOperationException("Failed to deserialize Ollama response");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize Ollama response. Raw response: {Response}", responseContent);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error communicating with Ollama service");
            throw;
        }
    }

    public async Task<bool> IsModelAvailableAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var models = JsonSerializer.Deserialize<ModelsResponse>(content);

            return models?.Models?.Any(m => m.Name == _config.ModelName) ?? false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking model availability");
            return false;
        }
    }

    private class ModelsResponse
    {
        [JsonPropertyName("models")]
        public List<ModelInfo> Models { get; set; } = new();
    }

    private class ModelInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
