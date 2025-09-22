using System.Linq;
using System.Text.Json;
using System.Diagnostics;
using System.Runtime.InteropServices;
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
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "list_directory",
                    Description = "List the contents of a directory on the file system",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["path"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The directory path to list (e.g., '/home/user', 'C:\\Users', '.' for current directory)"
                            },
                            ["show_hidden"] = new ParameterProperty
                            {
                                Type = "boolean",
                                Description = "Whether to show hidden files and directories (default: false)"
                            }
                        },
                        Required = new List<string> { "path" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "create_directory",
                    Description = "Create a new directory on the file system",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["path"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The directory path to create (e.g., '/home/user/newfolder', 'C:\\Users\\newfolder')"
                            },
                            ["create_parents"] = new ParameterProperty
                            {
                                Type = "boolean",
                                Description = "Whether to create parent directories if they don't exist (default: true)"
                            }
                        },
                        Required = new List<string> { "path" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "write_file",
                    Description = "Write contents to a file on the file system",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["path"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The file path to write (e.g., '/home/user/file.txt', 'C:\\Users\\document.txt')"
                            },
                            ["content"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The content to write to the file"
                            },
                            ["encoding"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Text encoding to use (default: 'utf-8')",
                                Enum = new List<string> { "utf-8", "ascii", "utf-16", "utf-32" }
                            },
                            ["append"] = new ParameterProperty
                            {
                                Type = "boolean",
                                Description = "Whether to append content instead of overwriting (default: false)"
                            }
                        },
                        Required = new List<string> { "path", "content" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "read_file",
                    Description = "Read and display the contents of a file from the file system",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["path"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The file path to read (e.g., '/home/user/file.txt', 'C:\\Users\\document.txt')"
                            },
                            ["max_size"] = new ParameterProperty
                            {
                                Type = "integer",
                                Description = "Maximum file size to read in bytes (default: 10KB, max: 1MB for safety)"
                            },
                            ["encoding"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Text encoding to use (default: 'utf-8')",
                                Enum = new List<string> { "utf-8", "ascii", "utf-16", "utf-32" }
                            }
                        },
                        Required = new List<string> { "path" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "run_shell_command",
                    Description = "Execute a shell command and return its output. Use with caution - only for safe, non-destructive commands.",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["command"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The shell command to execute (e.g., 'ls -la', 'pwd', 'echo Hello'). Avoid destructive operations."
                            },
                            ["working_directory"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Working directory to execute the command in (default: current directory)"
                            },
                            ["timeout_seconds"] = new ParameterProperty
                            {
                                Type = "integer",
                                Description = "Maximum time to wait for command completion in seconds (default: 30, max: 300)"
                            },
                            ["capture_error"] = new ParameterProperty
                            {
                                Type = "boolean",
                                Description = "Whether to capture error output along with standard output (default: true)"
                            }
                        },
                        Required = new List<string> { "command" }
                    }
                }
            },
            new Tool
            {
                Function = new FunctionDefinition
                {
                    Name = "create_dotnet_project",
                    Description = "Create a new .NET project using dotnet CLI templates (console, web, library, etc.)",
                    Parameters = new FunctionParameters
                    {
                        Properties = new Dictionary<string, ParameterProperty>
                        {
                            ["template"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The project template to use",
                                Enum = new List<string> 
                                { 
                                    "console", "classlib", "web", "webapi", "mvc", "webapp", "blazorserver", 
                                    "blazorwasm", "razor", "worker", "mstest", "nunit", "xunit", "sln", 
                                    "gitignore", "nugetconfig", "tool-manifest", "wpf", "winforms", "maui"
                                }
                            },
                            ["name"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The name of the project/solution (e.g., 'MyApp', 'MyLibrary')"
                            },
                            ["output_path"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "The output directory where to create the project (default: current directory)"
                            },
                            ["framework"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Target framework version (e.g., 'net8.0', 'net9.0', 'netstandard2.1')"
                            },
                            ["language"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Programming language to use",
                                Enum = new List<string> { "C#", "VB", "F#" }
                            },
                            ["use_program_main"] = new ParameterProperty
                            {
                                Type = "boolean",
                                Description = "Use traditional Program.Main instead of top-level statements (default: false)"
                            },
                            ["nullable"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Configure nullable reference types",
                                Enum = new List<string> { "enable", "disable", "warnings", "annotations" }
                            },
                            ["add_packages"] = new ParameterProperty
                            {
                                Type = "string",
                                Description = "Comma-separated list of NuGet packages to add after creation (e.g., 'Newtonsoft.Json,Microsoft.EntityFrameworkCore')"
                            }
                        },
                        Required = new List<string> { "template", "name" }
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
                "list_directory" => await ListDirectoryAsync(args),
                "create_directory" => await CreateDirectoryAsync(args),
                "write_file" => await WriteFileAsync(args),
                "read_file" => await ReadFileAsync(args),
                "run_shell_command" => await RunShellCommandAsync(args),
                "create_dotnet_project" => await CreateDotNetProjectAsync(args),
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

    private async Task<string> ListDirectoryAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(50); // Simulate processing

        var path = args?.TryGetValue("path", out var pathElement) == true ? pathElement.GetString() ?? "." : ".";
        var showHidden = args?.TryGetValue("show_hidden", out var hiddenElement) == true && hiddenElement.GetBoolean();

        try
        {
            // Convert relative path to absolute path
            var fullPath = Path.GetFullPath(path);

            // Security check - prevent access to sensitive system directories
            var restrictedPaths = new[]
            {
                "/etc/passwd", "/etc/shadow", "/root",
                "C:\\Windows\\System32", "C:\\Windows\\SysWOW64"
            };

            if (restrictedPaths.Any(restricted => fullPath.StartsWith(restricted, StringComparison.OrdinalIgnoreCase)))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Access to this directory is restricted",
                    timestamp = DateTime.Now
                });
            }

            // Check if directory exists
            if (!Directory.Exists(fullPath))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Directory does not exist",
                    timestamp = DateTime.Now
                });
            }

            var items = new List<object>();

            // Get directories
            var directories = Directory.GetDirectories(fullPath);
            foreach (var dir in directories)
            {
                var dirInfo = new DirectoryInfo(dir);
                var isHidden = (dirInfo.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden;

                if (!showHidden && isHidden)
                    continue;

                items.Add(new
                {
                    name = dirInfo.Name,
                    type = "directory",
                    full_path = dirInfo.FullName,
                    is_hidden = isHidden,
                    created = dirInfo.CreationTime,
                    modified = dirInfo.LastWriteTime
                });
            }

            // Get files
            var files = Directory.GetFiles(fullPath);
            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                var isHidden = (fileInfo.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden;

                if (!showHidden && isHidden)
                    continue;

                items.Add(new
                {
                    name = fileInfo.Name,
                    type = "file",
                    full_path = fileInfo.FullName,
                    size = fileInfo.Length,
                    size_formatted = FormatFileSize(fileInfo.Length),
                    is_hidden = isHidden,
                    created = fileInfo.CreationTime,
                    modified = fileInfo.LastWriteTime,
                    extension = fileInfo.Extension
                });
            }

            // Sort items: directories first, then files, both alphabetically
            items = items.OrderBy(item => ((dynamic)item).type != "directory")
                         .ThenBy(item => ((dynamic)item).name)
                         .ToList();

            return JsonSerializer.Serialize(new
            {
                path = fullPath,
                item_count = items.Count,
                directories_count = items.Count(item => ((dynamic)item).type == "directory"),
                files_count = items.Count(item => ((dynamic)item).type == "file"),
                show_hidden = showHidden,
                items,
                timestamp = DateTime.Now
            });
        }
        catch (UnauthorizedAccessException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Access denied to directory",
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing directory {Path}", path);
            return JsonSerializer.Serialize(new
            {
                path,
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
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

    private async Task<string> CreateDirectoryAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(50); // Simulate processing

        var path = args?.TryGetValue("path", out var pathElement) == true ? pathElement.GetString() ?? "" : "";
        var createParents = args?.TryGetValue("create_parents", out var parentsElement) != true || parentsElement.GetBoolean();

        if (string.IsNullOrWhiteSpace(path))
        {
            return JsonSerializer.Serialize(new
            {
                error = "Directory path is required",
                timestamp = DateTime.Now
            });
        }

        try
        {
            // Convert to absolute path
            var fullPath = Path.GetFullPath(path);

            // Security check - prevent creation in sensitive system directories
            var restrictedPaths = new[]
            {
                "/etc", "/bin", "/sbin", "/usr/bin", "/usr/sbin", "/root",
                "C:\\Windows", "C:\\Program Files", "C:\\Program Files (x86)"
            };

            if (restrictedPaths.Any(restricted => fullPath.StartsWith(restricted, StringComparison.OrdinalIgnoreCase)))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Cannot create directories in restricted system locations",
                    timestamp = DateTime.Now
                });
            }

            // Check if directory already exists
            if (Directory.Exists(fullPath))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    status = "already_exists",
                    message = "Directory already exists",
                    timestamp = DateTime.Now
                });
            }

            // Create the directory
            if (createParents)
            {
                Directory.CreateDirectory(fullPath);
            }
            else
            {
                var parentDir = Path.GetDirectoryName(fullPath);
                if (parentDir != null && !Directory.Exists(parentDir))
                {
                    return JsonSerializer.Serialize(new
                    {
                        path = fullPath,
                        error = "Parent directory does not exist and create_parents is false",
                        parent_directory = parentDir,
                        timestamp = DateTime.Now
                    });
                }

                Directory.CreateDirectory(fullPath);
            }

            // Verify creation was successful
            if (Directory.Exists(fullPath))
            {
                var dirInfo = new DirectoryInfo(fullPath);
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    status = "created",
                    message = "Directory created successfully",
                    created_time = dirInfo.CreationTime,
                    full_path = dirInfo.FullName,
                    parent_directory = dirInfo.Parent?.FullName,
                    timestamp = DateTime.Now
                });
            }
            else
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Directory creation failed for unknown reason",
                    timestamp = DateTime.Now
                });
            }
        }
        catch (UnauthorizedAccessException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Access denied - insufficient permissions to create directory",
                timestamp = DateTime.Now
            });
        }
        catch (DirectoryNotFoundException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Parent directory path not found",
                suggestion = "Try enabling create_parents option",
                timestamp = DateTime.Now
            });
        }
        catch (PathTooLongException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Directory path is too long",
                timestamp = DateTime.Now
            });
        }
        catch (ArgumentException ex)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = $"Invalid path format: {ex.Message}",
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating directory {Path}", path);
            return JsonSerializer.Serialize(new
            {
                path,
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    private async Task<string> ReadFileAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(50); // Simulate processing

        var path = args?.TryGetValue("path", out var pathElement) == true ? pathElement.GetString() ?? "" : "";
        var maxSize = args?.TryGetValue("max_size", out var sizeElement) == true ? sizeElement.GetInt32() : 10240; // Default 10KB
        var encoding = args?.TryGetValue("encoding", out var encodingElement) == true ? encodingElement.GetString() ?? "utf-8" : "utf-8";

        if (string.IsNullOrWhiteSpace(path))
        {
            return JsonSerializer.Serialize(new
            {
                error = "File path is required",
                timestamp = DateTime.Now
            });
        }

        // Limit maximum file size for safety (1MB max)
        if (maxSize > 1048576)
        {
            maxSize = 1048576;
        }

        try
        {
            // Convert to absolute path
            var fullPath = Path.GetFullPath(path);

            // Security check - prevent access to sensitive system files
            var restrictedPaths = new[]
            {
                "/etc/passwd", "/etc/shadow", "/etc/sudoers", "/root/.ssh",
                "C:\\Windows\\System32\\config", "C:\\Windows\\System32\\drivers\\etc\\hosts"
            };

            var restrictedExtensions = new[]
            {
                ".exe", ".dll", ".sys", ".bin", ".so", ".dylib"
            };

            if (restrictedPaths.Any(restricted => fullPath.StartsWith(restricted, StringComparison.OrdinalIgnoreCase)) ||
                restrictedExtensions.Any(ext => fullPath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Access to this file type or location is restricted for security",
                    timestamp = DateTime.Now
                });
            }

            // Check if file exists
            if (!File.Exists(fullPath))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "File does not exist",
                    timestamp = DateTime.Now
                });
            }

            var fileInfo = new FileInfo(fullPath);

            // Check file size
            if (fileInfo.Length > maxSize)
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = $"File size ({FormatFileSize(fileInfo.Length)}) exceeds maximum allowed size ({FormatFileSize(maxSize)})",
                    file_size = fileInfo.Length,
                    max_size = maxSize,
                    suggestion = "Increase max_size parameter or use a smaller file",
                    timestamp = DateTime.Now
                });
            }

            // Get encoding
            System.Text.Encoding textEncoding;
            try
            {
                textEncoding = encoding.ToLowerInvariant() switch
                {
                    "utf-8" => System.Text.Encoding.UTF8,
                    "ascii" => System.Text.Encoding.ASCII,
                    "utf-16" => System.Text.Encoding.Unicode,
                    "utf-32" => System.Text.Encoding.UTF32,
                    _ => System.Text.Encoding.UTF8
                };
            }
            catch
            {
                textEncoding = System.Text.Encoding.UTF8;
            }

            // Read file content
            string content;
            try
            {
                var bytes = await File.ReadAllBytesAsync(fullPath);
                content = textEncoding.GetString(bytes);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = $"Cannot read file: {ex.Message}",
                    timestamp = DateTime.Now
                });
            }

            // Detect if file might be binary by checking for null bytes
            var isBinary = content.Contains('\0');

            if (isBinary)
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    file_info = new
                    {
                        name = fileInfo.Name,
                        size = fileInfo.Length,
                        size_formatted = FormatFileSize(fileInfo.Length),
                        extension = fileInfo.Extension,
                        created = fileInfo.CreationTime,
                        modified = fileInfo.LastWriteTime
                    },
                    content_type = "binary",
                    warning = "File appears to contain binary data and cannot be displayed as text",
                    encoding_used = encoding,
                    timestamp = DateTime.Now
                });
            }

            // Count lines for text files
            var lines = content.Split('\n').Length;
            var characters = content.Length;

            return JsonSerializer.Serialize(new
            {
                path = fullPath,
                file_info = new
                {
                    name = fileInfo.Name,
                    size = fileInfo.Length,
                    size_formatted = FormatFileSize(fileInfo.Length),
                    extension = fileInfo.Extension,
                    created = fileInfo.CreationTime,
                    modified = fileInfo.LastWriteTime,
                    lines = lines,
                    characters = characters
                },
                content_type = "text",
                encoding_used = encoding,
                content = content,
                timestamp = DateTime.Now
            });
        }
        catch (UnauthorizedAccessException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Access denied - insufficient permissions to read file",
                timestamp = DateTime.Now
            });
        }
        catch (FileNotFoundException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "File not found",
                timestamp = DateTime.Now
            });
        }
        catch (DirectoryNotFoundException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Directory not found",
                timestamp = DateTime.Now
            });
        }
        catch (PathTooLongException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "File path is too long",
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading file {Path}", path);
            return JsonSerializer.Serialize(new
            {
                path,
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    private async Task<string> WriteFileAsync(Dictionary<string, JsonElement> args)
    {
        await Task.Delay(50); // Simulate processing

        var path = args?.TryGetValue("path", out var pathElement) == true ? pathElement.GetString() ?? "" : "";
        var content = args?.TryGetValue("content", out var contentElement) == true ? contentElement.GetString() ?? "" : "";
        var encoding = args?.TryGetValue("encoding", out var encodingElement) == true ? encodingElement.GetString() ?? "utf-8" : "utf-8";
        var append = args?.TryGetValue("append", out var appendElement) != true || appendElement.GetBoolean();

        if (string.IsNullOrWhiteSpace(path))
        {
            return JsonSerializer.Serialize(new
            {
                error = "File path is required",
                timestamp = DateTime.Now
            });
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return JsonSerializer.Serialize(new
            {
                error = "Content is required",
                timestamp = DateTime.Now
            });
        }

        try
        {
            // Convert to absolute path
            var fullPath = Path.GetFullPath(path);

            // Security check - prevent creation in sensitive system directories
            var restrictedPaths = new[]
            {
                "/etc", "/bin", "/sbin", "/usr/bin", "/usr/sbin", "/root",
                "C:\\Windows\\System32\\config", "C:\\Windows\\System32\\drivers\\etc\\hosts"
            };

            if (restrictedPaths.Any(restricted => fullPath.StartsWith(restricted, StringComparison.OrdinalIgnoreCase)))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Access to this file type or location is restricted for security",
                    timestamp = DateTime.Now
                });
            }

            // Check if directory exists
            var directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "Parent directory does not exist",
                    parent_directory = directory,
                    timestamp = DateTime.Now
                });
            }

            // Check for existing file and append option
            var fileInfo = new FileInfo(fullPath);
            if (fileInfo.Exists && !append)
            {
                return JsonSerializer.Serialize(new
                {
                    path = fullPath,
                    error = "File already exists",
                    message = "Use append parameter to update content instead of overwriting",
                    timestamp = DateTime.Now
                });
            }

            // Get encoding
            System.Text.Encoding textEncoding;
            try
            {
                textEncoding = encoding.ToLowerInvariant() switch
                {
                    "utf-8" => System.Text.Encoding.UTF8,
                    "ascii" => System.Text.Encoding.ASCII,
                    "utf-16" => System.Text.Encoding.Unicode,
                    "utf-32" => System.Text.Encoding.UTF32,
                    _ => System.Text.Encoding.UTF8
                };
            }
            catch
            {
                textEncoding = System.Text.Encoding.UTF8;
            }

            // Write file content
            byte[] bytes = textEncoding.GetBytes(content);
            await File.WriteAllBytesAsync(fullPath, bytes);

            return JsonSerializer.Serialize(new
            {
                path = fullPath,
                status = "created",
                message = $"File created successfully with content: {content}",
                created_time = DateTime.Now,
                timestamp = DateTime.Now
            });
        }
        catch (UnauthorizedAccessException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Access denied - insufficient permissions to create file",
                timestamp = DateTime.Now
            });
        }
        catch (DirectoryNotFoundException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "Parent directory not found",
                suggestion = "Check parent directory existence or use create_parents parameter",
                timestamp = DateTime.Now
            });
        }
        catch (PathTooLongException)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = "File path is too long",
                timestamp = DateTime.Now
            });
        }
        catch (ArgumentException ex)
        {
            return JsonSerializer.Serialize(new
            {
                path,
                error = $"Invalid path format: {ex.Message}",
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing file {Path}", path);
            return JsonSerializer.Serialize(new
            {
                path,
                error = ex.Message,
                timestamp = DateTime.Now
            });
        }
    }

    private async Task<string> RunShellCommandAsync(Dictionary<string, JsonElement> args)
    {
        var command = args?.TryGetValue("command", out var commandElement) == true ? commandElement.GetString() ?? "" : "";
        var workingDirectory = args?.TryGetValue("working_directory", out var dirElement) == true ? dirElement.GetString() ?? Environment.CurrentDirectory : Environment.CurrentDirectory;
        var timeoutSeconds = args?.TryGetValue("timeout_seconds", out var timeoutElement) == true ? Math.Min(timeoutElement.GetInt32(), 300) : 30; // Max 5 minutes
        var captureError = args?.TryGetValue("capture_error", out var errorElement) != true || errorElement.GetBoolean();

        if (string.IsNullOrWhiteSpace(command))
        {
            return JsonSerializer.Serialize(new
            {
                error = "Command is required",
                timestamp = DateTime.Now
            });
        }

        // Security checks - block dangerous commands
        var dangerousCommands = new[]
        {
            "rm -rf", "del /f", "format", "fdisk", "mkfs", "dd if=", ":(){ :|:& };:", // Destructive commands
            "sudo rm", "sudo dd", "sudo mkfs", "sudo fdisk", // Destructive sudo commands  
            "chmod 777", "chmod -R 777", "chown -R", // Permission changes
            "curl", "wget", "nc ", "netcat", "telnet", "ssh", "scp", "rsync", // Network commands
            "systemctl", "service ", "killall", "pkill", "kill -9", // System control
            "> /dev/", "| dd", "| sudo", "| rm", // Dangerous pipes/redirects
            "eval", "exec", "source", "bash -c", "sh -c", // Code execution
            "crontab", "at ", "nohup", "screen", "tmux" // Background execution
        };

        var lowerCommand = command.ToLower();
        if (dangerousCommands.Any(dangerous => lowerCommand.Contains(dangerous)))
        {
            return JsonSerializer.Serialize(new
            {
                command,
                error = "Command blocked for security reasons",
                blocked_patterns = dangerousCommands.Where(dangerous => lowerCommand.Contains(dangerous)).ToArray(),
                message = "This command contains potentially dangerous operations and has been blocked",
                timestamp = DateTime.Now
            });
        }

        // Additional check for suspicious patterns
        var suspiciousPatterns = new[] { "--force", "-f", "/dev/", "/etc/passwd", "/etc/shadow", ">;", "||", "&&" };
        var suspiciousFound = suspiciousPatterns.Where(pattern => lowerCommand.Contains(pattern)).ToArray();
        
        if (suspiciousFound.Any())
        {
            _logger.LogWarning("Suspicious command detected: {Command}, patterns: {Patterns}", command, suspiciousFound);
        }

        try
        {
            // Validate working directory
            if (!Directory.Exists(workingDirectory))
            {
                return JsonSerializer.Serialize(new
                {
                    command,
                    working_directory = workingDirectory,
                    error = "Working directory does not exist",
                    timestamp = DateTime.Now
                });
            }

            var startInfo = new ProcessStartInfo();

            // Determine shell based on OS
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = $"/C \"{command}\"";
            }
            else
            {
                startInfo.FileName = "/bin/bash";
                startInfo.Arguments = $"-c \"{command.Replace("\"", "\\\"")}\"";
            }

            startInfo.WorkingDirectory = workingDirectory;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = captureError;
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;

            var process = new Process { StartInfo = startInfo };
            var outputBuilder = new System.Text.StringBuilder();
            var errorBuilder = new System.Text.StringBuilder();

            // Set up async output reading
            process.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    outputBuilder.AppendLine(e.Data);
            };

            if (captureError)
            {
                process.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                        errorBuilder.AppendLine(e.Data);
                };
            }

            var startTime = DateTime.Now;
            process.Start();

            // Begin async reading
            process.BeginOutputReadLine();
            if (captureError)
                process.BeginErrorReadLine();

            // Wait for completion with timeout
            var completed = await Task.Run(() => process.WaitForExit(timeoutSeconds * 1000));
            var endTime = DateTime.Now;
            var executionTime = endTime - startTime;

            if (!completed)
            {
                try
                {
                    process.Kill(true); // Kill entire process tree
                    await Task.Delay(1000); // Give it time to clean up
                }
                catch (Exception killEx)
                {
                    _logger.LogWarning(killEx, "Failed to kill timed-out process for command: {Command}", command);
                }

                return JsonSerializer.Serialize(new
                {
                    command,
                    working_directory = workingDirectory,
                    error = "Command timed out",
                    timeout_seconds = timeoutSeconds,
                    execution_time_seconds = executionTime.TotalSeconds,
                    timestamp = DateTime.Now
                });
            }

            var exitCode = process.ExitCode;
            var standardOutput = outputBuilder.ToString().Trim();
            var standardError = errorBuilder.ToString().Trim();

            _logger.LogInformation("Command executed: {Command}, Exit Code: {ExitCode}, Duration: {Duration}ms", 
                command, exitCode, executionTime.TotalMilliseconds);

            // Prepare result
            var result = new
            {
                command,
                working_directory = workingDirectory,
                exit_code = exitCode,
                success = exitCode == 0,
                execution_time_seconds = Math.Round(executionTime.TotalSeconds, 2),
                output = new
                {
                    stdout = string.IsNullOrEmpty(standardOutput) ? null : standardOutput,
                    stderr = captureError && !string.IsNullOrEmpty(standardError) ? standardError : null,
                    combined = captureError && !string.IsNullOrEmpty(standardError) 
                        ? $"{standardOutput}\n--- STDERR ---\n{standardError}".Trim() 
                        : standardOutput
                },
                metadata = new
                {
                    platform = RuntimeInformation.OSDescription,
                    shell = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "cmd.exe" : "/bin/bash",
                    timeout_seconds = timeoutSeconds,
                    capture_error = captureError
                },
                timestamp = DateTime.Now
            };

            return JsonSerializer.Serialize(result);
        }
        catch (UnauthorizedAccessException)
        {
            return JsonSerializer.Serialize(new
            {
                command,
                working_directory = workingDirectory,
                error = "Access denied - insufficient permissions to execute command",
                timestamp = DateTime.Now
            });
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            return JsonSerializer.Serialize(new
            {
                command,
                working_directory = workingDirectory,
                error = $"Failed to start process: {ex.Message}",
                error_code = ex.NativeErrorCode,
                timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing shell command: {Command}", command);
            return JsonSerializer.Serialize(new
            {
                command,
                working_directory = workingDirectory,
                error = ex.Message,
                exception_type = ex.GetType().Name,
                timestamp = DateTime.Now
            });
        }
    }

    private async Task<string> CreateDotNetProjectAsync(Dictionary<string, JsonElement> args)
    {
        var template = args?.TryGetValue("template", out var templateElement) == true ? templateElement.GetString() ?? "" : "";
        var name = args?.TryGetValue("name", out var nameElement) == true ? nameElement.GetString() ?? "" : "";
        var outputPath = args?.TryGetValue("output_path", out var outputElement) == true ? outputElement.GetString() ?? Environment.CurrentDirectory : Environment.CurrentDirectory;
        var framework = args?.TryGetValue("framework", out var frameworkElement) == true ? frameworkElement.GetString() ?? "" : "";
        var language = args?.TryGetValue("language", out var languageElement) == true ? languageElement.GetString() ?? "" : "";
        var useProgramMain = args?.TryGetValue("use_program_main", out var programMainElement) == true && programMainElement.GetBoolean();
        var nullable = args?.TryGetValue("nullable", out var nullableElement) == true ? nullableElement.GetString() ?? "" : "";
        var addPackages = args?.TryGetValue("add_packages", out var packagesElement) == true ? packagesElement.GetString() ?? "" : "";

        if (string.IsNullOrWhiteSpace(template) || string.IsNullOrWhiteSpace(name))
        {
            return JsonSerializer.Serialize(new
            {
                error = "Template and name are required",
                available_templates = new[]
                {
                    "console - Console application",
                    "classlib - Class library",
                    "web - ASP.NET Core Web App",
                    "webapi - ASP.NET Core Web API",
                    "mvc - ASP.NET Core MVC",
                    "webapp - ASP.NET Core Web App with Razor Pages",
                    "blazorserver - Blazor Server App",
                    "blazorwasm - Blazor WebAssembly App",
                    "worker - Worker Service",
                    "mstest - MSTest Unit Test Project",
                    "nunit - NUnit Test Project",
                    "xunit - xUnit Test Project",
                    "sln - Solution file",
                    "wpf - WPF Application",
                    "winforms - Windows Forms App",
                    "maui - .NET MAUI App"
                },
                timestamp = DateTime.Now
            });
        }

        try
        {
            // Validate template name
            var validTemplates = new[]
            {
                "console", "classlib", "web", "webapi", "mvc", "webapp", "blazorserver",
                "blazorwasm", "razor", "worker", "mstest", "nunit", "xunit", "sln",
                "gitignore", "nugetconfig", "tool-manifest", "wpf", "winforms", "maui"
            };

            if (!validTemplates.Contains(template.ToLowerInvariant()))
            {
                return JsonSerializer.Serialize(new
                {
                    error = $"Unknown template '{template}'",
                    available_templates = validTemplates,
                    timestamp = DateTime.Now
                });
            }

            // Convert output path to absolute path and validate
            outputPath = Path.GetFullPath(outputPath);

            // Security check - prevent creation in sensitive system directories
            var restrictedPaths = new[]
            {
                "/etc", "/bin", "/sbin", "/usr/bin", "/usr/sbin", "/root",
                "C:\\Windows", "C:\\Program Files", "C:\\Program Files (x86)"
            };

            if (restrictedPaths.Any(restricted => outputPath.StartsWith(restricted, StringComparison.OrdinalIgnoreCase)))
            {
                return JsonSerializer.Serialize(new
                {
                    error = "Cannot create projects in restricted system locations",
                    restricted_paths = restrictedPaths,
                    timestamp = DateTime.Now
                });
            }

            // Ensure output directory exists
            if (!Directory.Exists(outputPath))
            {
                try
                {
                    Directory.CreateDirectory(outputPath);
                    _logger.LogInformation("Created output directory: {OutputPath}", outputPath);
                }
                catch (Exception ex)
                {
                    return JsonSerializer.Serialize(new
                    {
                        error = $"Failed to create output directory: {ex.Message}",
                        output_path = outputPath,
                        timestamp = DateTime.Now
                    });
                }
            }

            // Build the dotnet new command
            var commandArgs = new List<string>
            {
                "dotnet",
                "new",
                template,
                "-n", $"\"{name}\""
            };

            // Add output path if different from current directory
            var projectPath = Path.Combine(outputPath, name);
            if (!string.Equals(outputPath, Environment.CurrentDirectory, StringComparison.OrdinalIgnoreCase))
            {
                commandArgs.AddRange(["-o", $"\"{projectPath}\""]);
            }

            // Add framework if specified
            if (!string.IsNullOrWhiteSpace(framework))
            {
                commandArgs.AddRange(["-f", framework]);
            }

            // Add language if specified
            if (!string.IsNullOrWhiteSpace(language))
            {
                commandArgs.AddRange(["--language", language]);
            }

            // Add program main flag if specified
            if (useProgramMain)
            {
                commandArgs.Add("--use-program-main");
            }

            // Add nullable configuration if specified
            if (!string.IsNullOrWhiteSpace(nullable))
            {
                commandArgs.AddRange(["--nullable", nullable]);
            }

            var command = string.Join(" ", commandArgs);

            _logger.LogInformation("Creating .NET project with command: {Command}", command);

            // Execute the dotnet new command
            var createResult = await RunShellCommandAsync(new Dictionary<string, JsonElement>
            {
                ["command"] = JsonSerializer.SerializeToElement(command),
                ["working_directory"] = JsonSerializer.SerializeToElement(outputPath),
                ["timeout_seconds"] = JsonSerializer.SerializeToElement(120),
                ["capture_error"] = JsonSerializer.SerializeToElement(true)
            });

            var createResultObj = JsonSerializer.Deserialize<JsonElement>(createResult);
            
            // Check if project creation was successful
            if (createResultObj.TryGetProperty("success", out var successElement) && !successElement.GetBoolean())
            {
                return JsonSerializer.Serialize(new
                {
                    error = "Failed to create .NET project",
                    command,
                    dotnet_output = createResultObj,
                    timestamp = DateTime.Now
                });
            }

            var createdFiles = new List<string>();
            var projectDirectory = projectPath;

            // Check if project was created and get file list
            if (Directory.Exists(projectDirectory))
            {
                createdFiles.AddRange(Directory.GetFiles(projectDirectory, "*", SearchOption.AllDirectories)
                    .Select(f => Path.GetRelativePath(outputPath, f)));
            }

            var response = new
            {
                status = "success",
                message = $".NET {template} project '{name}' created successfully",
                project_info = new
                {
                    name,
                    template,
                    framework = framework ?? "default",
                    language = language ?? "C#",
                    output_path = outputPath,
                    project_directory = projectDirectory,
                    use_program_main = useProgramMain,
                    nullable_enabled = nullable ?? "default"
                },
                created_files = createdFiles,
                dotnet_command_result = createResultObj,
                timestamp = DateTime.Now
            };

            // Add NuGet packages if specified
            if (!string.IsNullOrWhiteSpace(addPackages))
            {
                var packages = addPackages.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                          .Select(pkg => pkg.Trim())
                                          .Where(pkg => !string.IsNullOrWhiteSpace(pkg))
                                          .ToList();

                var packageResults = new List<object>();

                foreach (var package in packages)
                {
                    var addPackageCommand = $"dotnet add package {package}";
                    
                    _logger.LogInformation("Adding package {Package} to project", package);

                    var packageResult = await RunShellCommandAsync(new Dictionary<string, JsonElement>
                    {
                        ["command"] = JsonSerializer.SerializeToElement(addPackageCommand),
                        ["working_directory"] = JsonSerializer.SerializeToElement(projectDirectory),
                        ["timeout_seconds"] = JsonSerializer.SerializeToElement(60),
                        ["capture_error"] = JsonSerializer.SerializeToElement(true)
                    });

                    var packageResultObj = JsonSerializer.Deserialize<JsonElement>(packageResult);
                    var packageSuccess = packageResultObj.TryGetProperty("success", out var pkgSuccessElement) && pkgSuccessElement.GetBoolean();

                    packageResults.Add(new
                    {
                        package_name = package,
                        success = packageSuccess,
                        command = addPackageCommand,
                        result = packageResultObj
                    });
                }

                return JsonSerializer.Serialize(new
                {
                    response.status,
                    response.message,
                    response.project_info,
                    response.created_files,
                    response.dotnet_command_result,
                    packages_added = packageResults,
                    response.timestamp
                });
            }

            return JsonSerializer.Serialize(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating .NET project {Name} with template {Template}", name, template);
            return JsonSerializer.Serialize(new
            {
                error = ex.Message,
                template,
                name,
                output_path = outputPath,
                timestamp = DateTime.Now
            });
        }
    }
}
