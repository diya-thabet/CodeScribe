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
    public class HuggingFaceProviderTests
    {
        [Fact]
        public async Task HuggingFaceProvider_WhenCalled_ReturnsGeneratedText()
        {
            // Arrange — HuggingFace's router API returns OpenAI-compatible chat completion format
            var mockMessageHandler = new Mock<HttpMessageHandler>();
            mockMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"choices\":[{\"message\":{\"content\":\"# Mocked Hugging Face Markdown\"}}]}")
                });

            var httpClient = new HttpClient(mockMessageHandler.Object);
            var provider = new HuggingFaceProvider(httpClient, "hf_fakekey", "https://router.huggingface.co/v1/chat/completions", "mistralai/Mistral-7B-Instruct-v0.2");

            // Act
            var result = await provider.GenerateDocumentationAsync("{\"type\":\"test\"}", "Test Context");

            // Assert
            result.Should().Be("# Mocked Hugging Face Markdown");
        }
    }
}
