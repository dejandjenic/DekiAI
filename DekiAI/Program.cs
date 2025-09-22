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
    BaseUrl = "http://192.168.2.123:11434",
    ModelName = "mistral-nemo:12b",
    TimeoutSeconds = 60
};
services.AddSingleton(config);

// Register services
services.AddTransient<IOllamaService, OllamaService>();
services.AddTransient<IFunctionService, FunctionService>();
services.AddTransient<AIAgent>();

// Build service provider
var serviceProvider = services.BuildServiceProvider();

// Create AI Agent
var aiAgent = serviceProvider.GetRequiredService<AIAgent>();
var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

try
{
    Console.WriteLine("🤖 DekiAI - Ollama Function Calling Demo");
    Console.WriteLine("=====================================");
    Console.WriteLine($"Connecting to: {config.BaseUrl}");
    Console.WriteLine($"Model: {config.ModelName}");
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
            var response = await aiAgent.ProcessMessageAsync(userInput);
            Console.WriteLine(response);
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