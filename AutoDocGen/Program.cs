using System;
using System.CommandLine;
using System.CommandLine.Invocation;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using AutoDocGen.Core;
using AutoDocGen.Interfaces;
using AutoDocGen.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace AutoDocGen
{
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            var rootCommand = new RootCommand("AutoDocGen - Automated Documentation Generator for C# Codebases");

            var assemblyOption = new Option<string>(
                aliases: new[] { "--assembly", "-a" },
                description: "Path to the .dll or .exe assembly to document.")
            { IsRequired = true };

            var outputOption = new Option<string>(
                aliases: new[] { "--output", "-o" },
                description: "Directory path where the generated markdown files will be saved.",
                getDefaultValue: () => "docs/");

            var providerOption = new Option<string>(
                aliases: new[] { "--provider", "-p" },
                description: "AI Provider to use (ollama, openai, huggingface).",
                getDefaultValue: () => "ollama");

            var modelOption = new Option<string>(
                aliases: new[] { "--model", "-m" },
                description: "Model name (e.g., llama3, gpt-4o).",
                getDefaultValue: () => "llama3");

            var apiKeyOption = new Option<string>(
                aliases: new[] { "--api-key", "-k" },
                description: "API Key (Required if provider is openai).",
                getDefaultValue: () => "");
                
            var urlOption = new Option<string>(
                aliases: new[] { "--url", "-u" },
                description: "The base URL for the Provider (e.g. http://localhost:11434 for Ollama). Defaults applied per provider if missing.",
                getDefaultValue: () => "");

            rootCommand.AddOption(assemblyOption);
            rootCommand.AddOption(outputOption);
            rootCommand.AddOption(providerOption);
            rootCommand.AddOption(modelOption);
            rootCommand.AddOption(apiKeyOption);
            rootCommand.AddOption(urlOption);

            rootCommand.SetHandler(async (assembly, output, provider, model, apiKey, url) =>
            {
                await RunGeneratorAsync(assembly, output, provider, model, apiKey, url);
            }, assemblyOption, outputOption, providerOption, modelOption, apiKeyOption, urlOption);

            return await rootCommand.InvokeAsync(args);
        }

        private static async Task RunGeneratorAsync(string assemblyPath, string outputDir, string providerConfig, string model, string apiKey, string url)
        {
            try
            {
                Console.WriteLine("=== AutoDocGen Initializing ===");

                if (!File.Exists(assemblyPath))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: File not found at {assemblyPath}");
                    Console.ResetColor();
                    return;
                }

                var services = new ServiceCollection();
                
                // Add Core Layer
                services.AddSingleton<IAssemblyExtractor, ReflectionAssemblyExtractor>();
                services.AddSingleton<IDocumentFormatter, MarkdownFormatter>();
                services.AddSingleton<DocumentationGeneratorService>();
                
                // Add HTTP Client
                services.AddHttpClient();

                // Add AI Layer dynamically based on provider arguments
                if (providerConfig.Equals("openai", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(apiKey))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: --api-key is required when using the 'openai' provider.");
                        Console.ResetColor();
                        return;
                    }
                    string endpoint = string.IsNullOrWhiteSpace(url) ? "https://api.openai.com/v1/chat/completions" : url;
                    
                    services.AddSingleton<IAiProvider>(sp => 
                        new OpenAiProvider(sp.GetRequiredService<HttpClient>(), apiKey, endpoint, model));
                }
                else if (providerConfig.Equals("huggingface", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(apiKey))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: --api-key is required when using the 'huggingface' provider (Must start with 'hf_').");
                        Console.ResetColor();
                        return;
                    }
                    string endpoint = string.IsNullOrWhiteSpace(url) ? "https://router.huggingface.co/v1/chat/completions" : url;
                    
                    services.AddSingleton<IAiProvider>(sp => 
                        new HuggingFaceProvider(sp.GetRequiredService<HttpClient>(), apiKey, endpoint, model));
                }
                else // Default to ollama
                {
                    string endpoint = string.IsNullOrWhiteSpace(url) ? "http://localhost:11434" : url;
                    
                    services.AddSingleton<IAiProvider>(sp => 
                        new OllamaProvider(sp.GetRequiredService<HttpClient>(), endpoint, model));
                }

                var serviceProvider = services.BuildServiceProvider();
                
                // Resolve and Run
                var generator = serviceProvider.GetRequiredService<DocumentationGeneratorService>();
                await generator.GenerateAsync(assemblyPath, outputDir);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[FATAL ERROR] {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Console.ResetColor();
            }
        }
    }
}
