using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoDocGen.Interfaces;

namespace AutoDocGen.Providers
{
    /// <summary>
    /// AI Provider implementation that communicates with a local Ollama instance.
    /// Default Endpoint: http://localhost:11434/api/generate
    /// </summary>
    public class OllamaProvider : IAiProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpointUrl;
        private readonly string _modelName;

        /// <summary>
        /// Initializes a new instance of the <see cref="OllamaProvider"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to send requests to Ollama.</param>
        /// <param name="endpointUrl">The Ollama API endpoint (e.g., http://localhost:11434).</param>
        /// <param name="modelName">The name of the local model to use (e.g., llama3, mistral).</param>
        public OllamaProvider(HttpClient httpClient, string endpointUrl = "http://localhost:11434", string modelName = "llama3")
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _endpointUrl = endpointUrl.TrimEnd('/') + "/api/generate";
            _modelName = modelName;
        }

        /// <inheritdoc />
        public async Task<string> GenerateDocumentationAsync(string metadataJson, string promptContext = "")
        {
            var prompt = $"Generate concise Markdown documentation for the following C# metadata. {promptContext}\n\nMetadata JSON:\n{metadataJson}";

            var requestBody = new
            {
                model = _modelName,
                prompt = prompt,
                stream = false
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_endpointUrl, jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContext = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ollama API returned an error: {response.StatusCode} - {errorContext}");
            }

            var responseString = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseString);
            
            if (document.RootElement.TryGetProperty("response", out var responseProperty))
            {
                return responseProperty.GetString() ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
