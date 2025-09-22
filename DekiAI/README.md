# DekiAI - Ollama Function Calling Demo

A .NET 9 console application demonstrating AI agent capabilities with function calling using Ollama and the Mistral-Nemo model.

## Features

- 🤖 AI Agent with function calling capabilities
- 🌤️ Weather information retrieval (simulated)
- 🧮 Mathematical calculations
- 💻 System information queries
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

## Available Functions

The AI agent has access to the following functions:

### 1. Weather Information
