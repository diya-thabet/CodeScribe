using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoDocGen.Interfaces;

namespace AutoDocGen.Providers
{
    /// <summary>
    /// AI Provider implementation that communicates with the Hugging Face Inference API.
    /// Default Endpoint: https://router.huggingface.co/v1/chat/completions
    /// </summary>
    public class HuggingFaceProvider : IAiProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpointUrl;
        private readonly string _modelName;

        /// <summary>
        /// Initializes a new instance of the <see cref="HuggingFaceProvider"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to send requests to Hugging Face.</param>
        /// <param name="apiKey">The Hugging Face Access Token (starts with 'hf_').</param>
        /// <param name="endpointUrl">The Hugging Face inference base URL.</param>
        /// <param name="modelName">The target model (e.g., mistralai/Mistral-7B-Instruct-v0.2).</param>
        public HuggingFaceProvider(HttpClient httpClient, string apiKey, string endpointUrl = "https://router.huggingface.co/v1/chat/completions", string modelName = "mistralai/Mistral-7B-Instruct-v0.2")
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _modelName = modelName;
            _endpointUrl = endpointUrl;

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("Hugging Face API Key is required.", nameof(apiKey));

            // Store api key to be attached to each request explicitly
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey.Trim()}");
        }

        /// <inheritdoc />
        public async Task<string> GenerateDocumentationAsync(string metadataJson, string promptContext = "")
        {
            var systemMessage = "You are an expert C# Developer. Your task is to generate concise and professional Markdown documentation from the provided reflection metadata JSON. Only output the markdown documentation, no conversational filler.";
            var userMessage = $"Context: {promptContext}\n\nMetadata JSON:\n{metadataJson}";

            var requestBody = new
            {
                model = _modelName,
                messages = new[]
                {
                    new { role = "system", content = systemMessage },
                    new { role = "user", content = userMessage }
                },
                temperature = 0.3,
                max_tokens = 1000
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, _endpointUrl)
            {
                Content = jsonContent
            };

            var response = await _httpClient.SendAsync(requestMessage);

            if (!response.IsSuccessStatusCode)
            {
                var errorContext = await response.Content.ReadAsStringAsync();
                throw new Exception($"Hugging Face API returned an error: {response.StatusCode} - {errorContext}\nMake sure the model is loaded on their free tier or try a smaller model.");
            }

            var responseString = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseString);
            
            // HuggingFace's Chat Completion API returns standard OpenAI layout: choices[0].message.content
            if (document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("error", out var errorProperty))
            {
                throw new Exception($"Hugging Face reported: {errorProperty.GetString()}");
            }

            if (document.RootElement.TryGetProperty("choices", out var choices) &&
                choices.GetArrayLength() > 0 &&
                choices[0].TryGetProperty("message", out var message) &&
                message.TryGetProperty("content", out var content))
            {
                return content.GetString()?.Trim() ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
