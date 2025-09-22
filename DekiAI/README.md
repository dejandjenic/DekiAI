# DekiAI - Ollama Function Calling Demo

A .NET 9 console application demonstrating AI agent capabilities with function calling using Ollama and the Mistral-Nemo model.

## Features

- 🤖 AI Agent with function calling capabilities
- 🌤️ Weather information retrieval (simulated)
- 🧮 Mathematical calculations
- 💻 System information queries
- 📁 Directory and file system browsing
- 📂 Directory creation and management
- 📄 File content reading, writing, and viewing
- 📝 Conversation history management
- 🔗 Ollama API integration

## Prerequisites

- .NET 9 SDK
- Ollama server running at `http://192.168.2.123:11434`
- Mistral-Nemo 12B model installed on Ollama server

## Setup

1. **Install Ollama and the model:**
   ```bash
   # On your Ollama server (192.168.2.123)
   ollama pull mistral-nemo:12b
   ```

2. **Clone and run the project:**
   ```bash
   git clone <your-repo>
   cd DekiAI
   dotnet restore
   dotnet run
   ```

## Configuration

The application is configured to connect to:
- **Ollama Server:** `http://192.168.2.123:11434`
- **Model:** `mistral-nemo:12b`
- **Timeout:** 60 seconds

To modify these settings, update the `OllamaConfiguration` in `Program.cs`.

## How Tool Invocation Works

DekiAI uses **natural language processing** to automatically detect when you need specific functionality and calls the appropriate tools. You don't need to use special commands or syntax - just ask naturally!

### The Process

1. **You ask a question** in natural language
2. **AI analyzes your request** and determines which tools are needed
3. **Tools are executed automatically** with the appropriate parameters
4. **Results are processed** and returned in a conversational format

### Tool Detection Keywords

The AI recognizes these types of requests and maps them to tools:

| **Request Type** | **Keywords/Phrases** | **Tool Called** |
|------------------|---------------------|-----------------|
| Weather queries | "weather", "temperature", "forecast", location names | `get_weather` |
| Math problems | "calculate", "compute", "solve", numbers with operators | `calculate` |
| Time requests | "time", "date", "when", "current time" | `get_system_info` |
| System info | "memory", "CPU", "platform", "system", "processors" | `get_system_info` |
| Directory listing | "list", "files", "directory", "folder", "contents" | `list_directory` |
| Directory creation | "create", "make", "new folder", "mkdir", "directory" | `create_directory` |
| File reading | "read", "show", "display", "content", "open file" | `read_file` |

## Available Functions

The AI agent has access to the following functions that can be invoked through natural language:

### 1. Weather Information (`get_weather`)

**Purpose:** Get simulated weather data for any location

**How to Invoke:**
- Mention weather-related terms: "weather", "temperature", "forecast"
- Include a location: city, country, or region
- Optionally specify temperature unit

**Natural Language Examples:**
