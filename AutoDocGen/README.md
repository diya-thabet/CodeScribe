# AutoDocGen

A local-first, scalable C# documentation generator that utilizes `System.Reflection` to extract metadata from compiled assemblies and passes the structural data to AI Language Models (LLMs) to generate human-readable Markdown documentation.

## Table of Contents
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Building the Project](#building-the-project)
- [Usage Configuration](#usage-configuration)
- [Architecture & SOLID Principles](#architecture--solid-principles)
- [Testing](#testing)

---

## Features
- **Privacy First**: Operates seamlessly with local LLM engines (like Ollama) to guarantee your proprietary C# code never leaves your server.
- **Automated Summarization**: AI processes standard reflection metadata (classes, methods, parameters) to write contextual overviews.
- **Provider Agnostic**: Easily switch from Local AI to Cloud AI (such as Azure OpenAI, Hugging Face, or standard OpenAI).
- **Extensible Format**: Out of the box Markdown formatting, with interfaces built to easily swap to XML or HTML generation.

## Prerequisites
- [.NET 8 SDK or newer](https://dotnet.microsoft.com/download)
- Optional: [Ollama](https://ollama.ai/) installed locally if you wish to run entirely offline without API costs.
- Optional: A free [Hugging Face Access Token](https://huggingface.co/settings/tokens) starting with `hf_` to use their free inference tier.

## Building the Project
Clone the repository and compile using the .NET CLI:
```bash
git clone <repository_url>
cd AutoDocGen
dotnet build -c Release
```

## Usage Configuration
The application is executed from the command line, pointing it at a target assembly (`.dll` or `.exe`).

### Command-Line Arguments:
- `-a, --assembly` (**Required**): Absolute or relative path to the compiled assembly you wish to document.
- `-o, --output`: Directory where the Markdown files will be generated. Default is `./docs/`.
- `-p, --provider`: Selects the AI backend to use. Valid options: `ollama`, `openai`, `huggingface`. Default is `ollama`.
- `-m, --model`: The specialized model string to request from the AI. Default is `llama3`.
- `-k, --api-key`: Bearer token required when the provider is set to `openai` or `huggingface`.
- `-u, --url`: Overrides the host endpoint. Useful for corporate proxies or Azure OpenAI deployments.

### Examples

**Running Locally via Ollama (Secure System)**:
Ensure Ollama is running (`ollama serve`) then execute:
```bash
dotnet run -- --assembly ./bin/Release/net10.0/MyTargetApp.dll --output ./docs --provider ollama --model llama3
```

**Running via OpenAI Cloud API**:
```bash
dotnet run -- --assembly ./bin/Release/net10.0/MyTargetApp.dll --output ./docs --provider openai --model gpt-4o-mini --api-key "sk-YourOpenAiKey"
```

**Running via Hugging Face (Free Open Source Models)**:
```bash
dotnet run -- --assembly ./bin/Release/net10.0/MyTargetApp.dll --output ./docs --provider huggingface --model "Qwen/Qwen2.5-Coder-32B-Instruct" --api-key "hf_YourHuggingFaceKey"
```
> **Note:** The model `mistralai/Mistral-7B-Instruct-v0.2` may not be available on the free tier. Use `Qwen/Qwen2.5-Coder-32B-Instruct` which is confirmed to work for free.

## Architecture & SOLID Principles
The project architecture strictly adheres to SOLID principles and Clean Architecture paradigms:

1. **Extractor Layer (`Core/ReflectionAssemblyExtractor`)**: Adheres to the *Single Responsibility Principle*. It only uses `System.Reflection` to extract standard properties, methods, and types. It knows nothing about AI or Markdown.
2. **AI Layer (`Providers/*`)**: Implements *Dependency Inversion Parameterization*. Everything interacts rigidly through the `IAiProvider` interface. Adding a new cloud service like Anthropic only requires creating an `AnthropicProvider` class and wiring it up in `Program.cs`.
3. **Formatter Layer (`Core/MarkdownFormatter`)**: Transforms the logic output into human representation. The Orchestrator passes the text generation sequence down to the active `IDocumentFormatter`.

## Testing
The application employs a robust `xUnit` testing suite that leverages `Moq` and `FluentAssertions`. It covers Reflection parsing, internal HTTP request schemas, and Markdown rendering.

To run the verification suite:
```bash
cd AutoDocGen.Tests
dotnet test
```
