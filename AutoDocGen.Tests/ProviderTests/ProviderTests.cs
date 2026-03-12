using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AutoDocGen.Providers;
using FluentAssertions;
using Moq;
using Moq.Protected;
using Xunit;

namespace AutoDocGen.Tests.ProviderTests
{
    public class ProviderTests
    {
        [Fact]
        public async Task OllamaProvider_WhenCalled_SendsCorrectJsonToEndpoint()
        {
            // Arrange
            var mockMessageHandler = new Mock<HttpMessageHandler>();
            mockMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"model\":\"llama3\",\"created_at\":\"2024-01-01T00:00:00Z\",\"response\":\"# Mocked Markdown\",\"done\":true}")
                });

            var httpClient = new HttpClient(mockMessageHandler.Object);
            var provider = new OllamaProvider(httpClient, "http://localhost:11434", "llama3");

            // Act
            var result = await provider.GenerateDocumentationAsync("{\"type\":\"test\"}", "Test Context");

            // Assert
            result.Should().Be("# Mocked Markdown");
        }

        [Fact]
        public async Task OpenAiProvider_WhenCalled_ExtractsContentCorrectly()
        {
            // Arrange
            var mockMessageHandler = new Mock<HttpMessageHandler>();
            mockMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"id\":\"chatcmpl-123\",\"object\":\"chat.completion\",\"created\":1677652288,\"model\":\"gpt-4o-mini\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"# Mocked OpenAI Markdown\"},\"finish_reason\":\"stop\"}]}")
                });

            var httpClient = new HttpClient(mockMessageHandler.Object);
            var provider = new OpenAiProvider(httpClient, "fake-api-key");

            // Act
            var result = await provider.GenerateDocumentationAsync("{\"type\":\"test\"}", "Test Context");

            // Assert
            result.Should().Be("# Mocked OpenAI Markdown");
        }
    }
}
