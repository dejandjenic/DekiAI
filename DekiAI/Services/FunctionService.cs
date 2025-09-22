using System.Text.Json;
using DekiAI.Models;
using Microsoft.Extensions.Logging;

namespace DekiAI.Services;

public class FunctionService : IFunctionService
{
    private readonly ILogger<FunctionService> _logger;

    public FunctionService(ILogger<FunctionService> logger)
    {
        _logger = logger;
    }

    public List<Tool> GetAvailableFunctions()
    {
        return new List<Tool>
        {
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "get_weather",
                    Description = "Get the current weather for a specified location",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["location"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The city and state, e.g. San Francisco, CA"
                            },
                            ["unit"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Temperature unit",
                                Enum = new List<string> { "celsius", "fahrenheit" }
                            }
                        },
                        Required = new List<string> { "location" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "calculate",
                    Description = "Perform mathematical calculations",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["expression"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Mathematical expression to evaluate (e.g., '2 + 3 * 4')"
                            }
                        },
                        Required = new List<string> { "expression" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "get_system_info",
                    Description = "Get information about the current system",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["info_type"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Type of system information to retrieve",
                                Enum = new List<string> { "time", "platform", "memory", "cpu" }
                            }
                        },
                        Required = new List<string> { "info_type" }
                    }
                }
            }
        };
    }

    public async Task<string> ExecuteFunctionAsync(string functionName, string arguments)
    {
        _logger.LogInformation("Executing function: {FunctionName} with arguments: {Arguments}", functionName, arguments);

        try
        {
            var args = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(arguments) ?? new Dictionary<string, JsonElement>();

            return functionName switch
            {
                "get_weather" => await GetWeatherAsync(args),
                "calculate" => await CalculateAsync(args),
                "get_system_info" => await GetSystemInfoAsync(args),
                _ => $"Unknown function: {functionName}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing function {FunctionName}", functionName);
            return $"Error executing function {functionName}: {ex.Message}";
        }
    }

    private async Task<string> GetWeatherAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(100); // Simulate API call

        var location = args?.TryGetValue("location", out var loc) == true ? loc.GetString() ?? "Unknown" : "Unknown";
        var unit = args?.TryGetValue("unit", out var u) == true ? u.GetString() ?? "celsius" : "celsius";

        // Simulate weather data
        var temperature = Random.Shared.Next(-10, 35);
        var conditions = new[] { "sunny", "cloudy", "rainy", "snowy" }[Random.Shared.Next(4)];

        var unitSymbol = unit == "fahrenheit" ? "°F" : "°C";
        if (unit == "fahrenheit")
        {
            temperature = (int)(temperature * 9.0 / 5.0 + 32);
        }

        return JsonSerializer.Serialize(new
        {
            location,
            temperature = $"{temperature}{unitSymbol}",
            conditions,
            humidity = $"{Random.Shared.Next(30, 90)}%",
            timestamp = DateTime.Now
        });
    }

    private async Task<string> CalculateAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(50); // Simulate processing

        var expression = args?.TryGetValue("expression", out var exp) == true ? exp.GetString() ?? "" : "";

        try
        {
            // Simple calculator - in production, use a proper expression evaluator
            var result = EvaluateSimpleExpression(expression);
            return JsonSerializer.Serialize(new
            {
                expression,
                result,
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new
            {
                expression,
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    private async Task<string> GetSystemInfoAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(50); // Simulate processing

        var infoType = args?.TryGetValue("info_type", out var type) == true ? type.GetString() ?? "time" : "time";

        var result = infoType switch
        {
            "time" => (object)new { current_time = DateTime.Now, timezone = TimeZoneInfo.Local.Id },
            "platform" => (object)new { 
                os = Environment.OSVersion.ToString(), 
                framework = Environment.Version.ToString(),
                machine_name = Environment.MachineName
            },
            "memory" => (object)new { 
                working_set = Environment.WorkingSet,
                gc_memory = GC.GetTotalMemory(false)
            },
            "cpu" => (object)new { 
                processor_count = Environment.ProcessorCount,
                is_64bit = Environment.Is64BitProcess
            },
            _ => (object)new { error = "Unknown info type" }
        };

        return JsonSerializer.Serialize(result);
    }

    private double EvaluateSimpleExpression(string expression)
    {
        // Very basic expression evaluator - replace with proper parser in production
        expression = expression.Replace(" ", "");

        // Handle simple operations like "2+3", "10-5", "4*3", "12/4"
        if (expression.Contains('+'))
        {
            var parts = expression.Split('+');
            return double.Parse(parts[0]) + double.Parse(parts[1]);
        }
        if (expression.Contains('-'))
        {
            var parts = expression.Split('-');
            return double.Parse(parts[0]) - double.Parse(parts[1]);
        }
        if (expression.Contains('*'))
        {
            var parts = expression.Split('*');
            return double.Parse(parts[0]) * double.Parse(parts[1]);
        }
        if (expression.Contains('/'))
        {
            var parts = expression.Split('/');
            return double.Parse(parts[0]) / double.Parse(parts[1]);
        }

        return double.Parse(expression);
    }
}
