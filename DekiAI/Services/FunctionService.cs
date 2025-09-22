using System.Linq;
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
}
