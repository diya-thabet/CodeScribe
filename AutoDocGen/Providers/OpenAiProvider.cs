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
    /// AI Provider implementation that communicates with the OpenAI API.
    /// Can also be pointed to Azure OpenAI by overriding the endpoint URL.
    /// </summary>
    public class OpenAiProvider : IAiProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpointUrl;
        private readonly string _modelName;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAiProvider"/> class.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to send requests to OpenAI.</param>
        /// <param name="apiKey">The Bearer Token/API Key for authentication.</param>
        /// <param name="endpointUrl">The OpenAI Chat Completions endpoint.</param>
        /// <param name="modelName">The model id to request (e.g. gpt-4o, gpt-3.5-turbo).</param>
        public OpenAiProvider(HttpClient httpClient, string apiKey, string endpointUrl = "https://api.openai.com/v1/chat/completions", string modelName = "gpt-4o-mini")
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _endpointUrl = endpointUrl;
            _modelName = modelName;

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("API Key is required for OpenAI provider.", nameof(apiKey));

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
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
                temperature = 0.3
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_endpointUrl, jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContext = await response.Content.ReadAsStringAsync();
                throw new Exception($"OpenAI API returned an error: {response.StatusCode} - {errorContext}");
            }

            var responseString = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseString);
            
            // Navigate the expected OpenAI Response JSON layout: choices[0].message.content
            if (document.RootElement.TryGetProperty("choices", out var choices) &&
                choices.GetArrayLength() > 0 &&
                choices[0].TryGetProperty("message", out var message) &&
                message.TryGetProperty("content", out var content))
            {
                return content.GetString() ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
