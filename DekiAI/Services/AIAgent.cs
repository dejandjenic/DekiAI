using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using DekiAI.Models;
using Microsoft.Extensions.Logging;

namespace DekiAI.Services;

public class AIAgent
{
    private readonly IOllamaService _ollamaService;
    private readonly IFunctionService _functionService;
    private readonly IAttachmentService _attachmentService;
    private readonly ILogger<AIAgent> _logger;
    private readonly List<Message> _conversationHistory;

    public AIAgent(IOllamaService ollamaService, IFunctionService functionService, IAttachmentService attachmentService, ILogger<AIAgent> logger)
    {
        _ollamaService = ollamaService;
        _functionService = functionService;
        _attachmentService = attachmentService;
        _logger = logger;
        _conversationHistory = new List<Message>();
    }

    public async Task<string> ProcessMessageAsync(string userMessage)
    {
        return await ProcessMessageWithAttachmentsAsync(userMessage, null);
    }

    public async Task<string> ProcessMessageWithAttachmentsAsync(string userMessage, IEnumerable<string>? filePaths)
    {
        _logger.LogInformation("Processing user message with attachments: {Message}, Files: {FileCount}", 
            userMessage, filePaths?.Count() ?? 0);

        // Process attachments if provided
        List<Attachment>? attachments = null;
        if (filePaths?.Any() == true)
        {
            try
            {
                attachments = await _attachmentService.ProcessMultipleFileAttachmentsAsync(filePaths);
                _logger.LogInformation("Successfully processed {Count} attachments", attachments.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process file attachments");
                return $"Error processing file attachments: {ex.Message}";
            }
        }

        // Combine user message with attachment content
        var combinedContent = userMessage;
        if (attachments?.Any() == true)
        {
            combinedContent += _attachmentService.FormatAttachmentsForChat(attachments);
        }

        // Add user message with attachments to conversation history
        var userMessageObj = new Message
        {
            Role = "user",
            Content = combinedContent,
            Attachments = attachments
        };
        _conversationHistory.Add(userMessageObj);

        var availableFunctions = _functionService.GetAvailableFunctions();
        var maxIterations = 5; // Prevent infinite loops
        var iteration = 0;

        while (iteration < maxIterations)
        {
            iteration++;
            _logger.LogDebug("Processing iteration {Iteration}", iteration);

            try
            {
                var response = await _ollamaService.ChatAsync(_conversationHistory, availableFunctions);

                _logger.LogDebug("AI Response: {Content}", response.Message.Content);
                _logger.LogDebug("Tool Calls Count: {Count}", response.Message.ToolCalls?.Count ?? 0);

                // Add AI response to conversation history
                _conversationHistory.Add(response.Message);

                // Check if AI wants to call functions
                if (response.Message.ToolCalls?.Any() == true)
                {
                    _logger.LogInformation("AI requested {Count} function calls", response.Message.ToolCalls.Count);

                    // Execute each function call
                    foreach (var toolCall in response.Message.ToolCalls)
                    {
                        var argumentsJson = toolCall.Function.Arguments.GetRawText();
                        var functionResult = await _functionService.ExecuteFunctionAsync(
                            toolCall.Function.Name, 
                            argumentsJson);

                        _logger.LogDebug("Function {FunctionName} with args {Args} returned: {Result}", 
                            toolCall.Function.Name, argumentsJson, functionResult);

                        // Add function result as a message
                        _conversationHistory.Add(new Message
                        {
                            Role = "tool",
                            Content = functionResult
                        });
                    }

                    // Continue the conversation with function results
                    continue;
                }

                // Check if AI returned function call as text (fallback parsing)
                var functionCallMatch = TryParseFunctionCallFromText(response.Message.Content);
                if (functionCallMatch != null)
                {
                    _logger.LogInformation("Detected function call in text response: {FunctionName}", functionCallMatch.FunctionName);

                    var functionResult = await _functionService.ExecuteFunctionAsync(
                        functionCallMatch.FunctionName, 
                        functionCallMatch.Arguments);

                    _logger.LogDebug("Function {FunctionName} returned: {Result}", 
                        functionCallMatch.FunctionName, functionResult);

                    // Add function result as a message and continue conversation
                    _conversationHistory.Add(new Message
                    {
                        Role = "assistant",
                        Content = $"I'll get the {functionCallMatch.FunctionName} information for you."
                    });

                    _conversationHistory.Add(new Message
                    {
                        Role = "tool",
                        Content = functionResult
                    });

                    // Continue the conversation with function results
                    continue;
                }

                // No function calls, return the AI's response
                return response.Message.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AI agent processing");
                return $"I encountered an error while processing your request: {ex.Message}";
            }
        }

        return "I've reached the maximum number of processing iterations. Please try rephrasing your request.";
    }

    public async Task<string> AttachFilesAndProcessAsync(string userMessage, params string[] filePaths)
    {
        return await ProcessMessageWithAttachmentsAsync(userMessage, filePaths);
    }

    public void ClearConversation()
    {
        _conversationHistory.Clear();
        _logger.LogInformation("Conversation history cleared");
    }

    public List<Message> GetConversationHistory()
    {
        return _conversationHistory.ToList();
    }

    public async Task<string> StartConversationAsync()
    {
        // Check if model is available
        var isAvailable = await _ollamaService.IsModelAvailableAsync();
        if (!isAvailable)
        {
            return "Warning: The specified model might not be available on the Ollama server.";
        }

        return "AI Agent initialized successfully! I can help you with weather information, calculations, system information, and file attachments. What would you like to know?";
    }

    private FunctionCallMatch? TryParseFunctionCallFromText(string content)
    {
        try
        {
            // Look for JSON function call pattern in the response
            if (content.Contains("\"function\"") && content.Contains("\"arguments\""))
            {
                var startIndex = content.IndexOf('{');
                var endIndex = content.LastIndexOf('}');

                if (startIndex >= 0 && endIndex > startIndex)
                {
                    var jsonPart = content.Substring(startIndex, endIndex - startIndex + 1);
                    var functionCall = JsonSerializer.Deserialize<TextFunctionCall>(jsonPart);

                    if (functionCall != null && !string.IsNullOrEmpty(functionCall.Function))
                    {
                        var argumentsJson = JsonSerializer.Serialize(functionCall.Arguments ?? new Dictionary<string, object>());
                        return new FunctionCallMatch 
                        { 
                            FunctionName = functionCall.Function, 
                            Arguments = argumentsJson 
                        };
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to parse function call from text");
        }

        return null;
    }

    private class FunctionCallMatch
    {
        public string FunctionName { get; set; } = string.Empty;
        public string Arguments { get; set; } = string.Empty;
    }

    private class TextFunctionCall
    {
        [JsonPropertyName("function")]
        public string Function { get; set; } = string.Empty;

        [JsonPropertyName("arguments")]
        public Dictionary<string, object>? Arguments { get; set; }
    }
}
