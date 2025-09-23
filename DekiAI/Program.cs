using DekiAI.Models;
using DekiAI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// Configure services
var services = new ServiceCollection();

// Add logging
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(LogLevel.Information);
});

// Add HTTP client
services.AddHttpClient<IOllamaService, OllamaService>();

// Configure Ollama
var config = new OllamaConfiguration
{
    //BaseUrl = "http://192.168.2.123:11434",
    //ModelName = "mistral-nemo:12b",
    BaseUrl = "http://localhost:11434",
    ModelName = "devstral:latest",
    //TimeoutSeconds = 120
};
services.AddSingleton(config);

// Register services
services.AddTransient<IOllamaService, OllamaService>();
services.AddTransient<IFunctionService, FunctionService>();
services.AddTransient<IAttachmentService, AttachmentService>();
services.AddTransient<AIAgent>();

// Build service provider
var serviceProvider = services.BuildServiceProvider();

// Create AI Agent
var aiAgent = serviceProvider.GetRequiredService<AIAgent>();
var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

try
{
    Console.WriteLine("🤖 DekiAI - Ollama Function Calling Demo with File Attachments");
    Console.WriteLine("==============================================================");
    Console.WriteLine($"Connecting to: {config.BaseUrl}");
    Console.WriteLine($"Model: {config.ModelName}");
    Console.WriteLine();
    Console.WriteLine("Commands:");
    Console.WriteLine("  - Type your message normally");
    Console.WriteLine("  - Use '@attach <file1> [file2] ...' to attach files");
    Console.WriteLine("  - Use 'clear' to clear conversation history");
    Console.WriteLine("  - Use 'exit', 'quit', or 'bye' to exit");
    Console.WriteLine();

    // Initialize the agent
    var initMessage = await aiAgent.StartConversationAsync();
    Console.WriteLine($"System: {initMessage}");
    Console.WriteLine();

    // Interactive loop
    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("You: ");
        Console.ResetColor();

        var userInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(userInput))
            continue;

        if (userInput.ToLower() is "exit" or "quit" or "bye")
        {
            Console.WriteLine("Goodbye! 👋");
            break;
        }

        if (userInput.ToLower() == "clear")
        {
            aiAgent.ClearConversation();
            Console.WriteLine("Conversation history cleared.");
            continue;
        }

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("AI: ");
        Console.ResetColor();

        try
        {
            // Check if user wants to attach files
            if (userInput.StartsWith("@attach", StringComparison.OrdinalIgnoreCase))
            {
                var response = await ProcessAttachCommand(userInput, aiAgent);
                Console.WriteLine(response);
            }
            else
            {
                var response = await aiAgent.ProcessMessageAsync(userInput);
                Console.WriteLine(response);
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
            logger.LogError(ex, "Error processing message");
        }

        Console.WriteLine();
    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Fatal error: {ex.Message}");
    Console.ResetColor();
    logger.LogError(ex, "Fatal error in application");
}
finally
{
    serviceProvider.Dispose();
}

static async Task<string> ProcessAttachCommand(string input, AIAgent aiAgent)
{
    // Parse the attach command: @attach file1.txt file2.cs "message here"
    var parts = ParseAttachCommand(input);
    
    if (parts.Files.Count == 0)
    {
        return "Usage: @attach <file1> [file2] ... [message]\nExample: @attach Program.cs \"Please review this code\"";
    }

    // Validate file paths
    var validFiles = new List<string>();
    var invalidFiles = new List<string>();

    foreach (var filePath in parts.Files)
    {
        if (File.Exists(filePath))
        {
            validFiles.Add(filePath);
        }
        else
        {
            invalidFiles.Add(filePath);
        }
    }

    if (invalidFiles.Any())
    {
        var errorMsg = $"File(s) not found: {string.Join(", ", invalidFiles)}";
        if (validFiles.Any())
        {
            errorMsg += $"\nWill process valid files: {string.Join(", ", validFiles)}";
        }
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(errorMsg);
        Console.ResetColor();
    }

    if (!validFiles.Any())
    {
        return "No valid files to attach.";
    }

    // Show attachment info
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"📎 Attaching {validFiles.Count} file(s): {string.Join(", ", validFiles.Select(Path.GetFileName))}");
    Console.ResetColor();

    // Process message with attachments
    var message = string.IsNullOrWhiteSpace(parts.Message) ? "Please analyze the attached files." : parts.Message;
    return await aiAgent.ProcessMessageWithAttachmentsAsync(message, validFiles);
}

static (List<string> Files, string Message) ParseAttachCommand(string input)
{
    var files = new List<string>();
    var message = "";

    // Remove @attach prefix
    var content = input.Substring(7).Trim();
    
    // Simple parsing - split by spaces, but handle quoted strings
    var inQuotes = false;
    var currentToken = "";
    var tokens = new List<string>();

    for (int i = 0; i < content.Length; i++)
    {
        var c = content[i];
        
        if (c == '"')
        {
            inQuotes = !inQuotes;
        }
        else if (c == ' ' && !inQuotes)
        {
            if (!string.IsNullOrWhiteSpace(currentToken))
            {
                tokens.Add(currentToken);
                currentToken = "";
            }
        }
        else
        {
            currentToken += c;
        }
    }

    if (!string.IsNullOrWhiteSpace(currentToken))
    {
        tokens.Add(currentToken);
    }

    // Separate files from message
    // If the last token doesn't look like a file (no extension or starts with letter/quote), treat as message
    for (int i = 0; i < tokens.Count; i++)
    {
        var token = tokens[i];
        
        // If token looks like a message (starts with quote, or is the last token and doesn't have file extension)
        if (token.StartsWith('"') || 
            (i == tokens.Count - 1 && !Path.HasExtension(token) && token.Length > 10))
        {
            message = string.Join(" ", tokens.Skip(i)).Trim('"');
            break;
        }
        else
        {
            files.Add(token);
        }
    }

    return (files, message);
}
