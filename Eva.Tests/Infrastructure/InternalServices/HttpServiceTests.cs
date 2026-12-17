using Eva.Infrastructure.InternalSerices.HTTP;
using Microsoft.Extensions.Http;
using Moq;
using System.Net;
using System.Net.Http.Json;

namespace Eva.Tests.Infrastructure.InternalServices;

public class HttpServiceTests
{
    [Fact]
    public async Task GetAsync_QuandoRespostaBemSucedida_ComQueryCodificadaDesserializaJson()
    {
        // Arrange
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new HttpResult { Value = "ready" })
        });
        var sut = CreateSut(handler);
        var query = new Dictionary<string, string?> { ["customer name"] = "Ana Silva" };

        // Act
        var result = await sut.GetAsync<HttpResult>("https://service.test/status", query);

        // Assert
        Assert.Equal("ready", result?.Value);
        Assert.Equal("https://service.test/status?customer%20name=Ana%20Silva", handler.RequestUri);
        Assert.Equal(HttpMethod.Get, handler.Method);
    }

    [Fact]
    public async Task GetAsync_QuandoRespostaNaoBemSucedida_LancaHttpRequestException()
    {
        // Arrange
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway)
        {
            Content = new StringContent("gateway unavailable")
        });
        var sut = CreateSut(handler);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(
            () => sut.GetAsync<HttpResult>("https://service.test/status"));
    }

    [Fact]
    public async Task PostAsyncGenerico_QuandoRespostaBemSucedidaEnviaJsonEDesserializaResposta()
    {
        // Arrange
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new HttpResult { Value = "accepted" })
        });
        var sut = CreateSut(handler);

        // Act
        var result = await sut.PostAsync<HttpResult>(
            "https://service.test/items",
            "{\"name\":\"item\"}");

        // Assert
        Assert.Equal("accepted", result?.Value);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("https://service.test/items", handler.RequestUri);
        Assert.Equal("{\"name\":\"item\"}", handler.Body);
    }

    [Fact]
    public async Task PostAsyncRaw_QuandoServidorRetornaErro_DevolveRespostaSemLancar()
    {
        // Arrange
        var handler = new RecordingHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("invalid")
        });
        var sut = CreateSut(handler);

        // Act
        using var result = await sut.PostAsync(
            "https://service.test/items",
            "{}");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Equal("invalid", await result.Content.ReadAsStringAsync());
    }

    private static HttpService CreateSut(RecordingHttpMessageHandler handler)
    {
        var client = new HttpClient(handler);
        var handlerFactory = new Mock<IHttpMessageHandlerFactory>();
        handlerFactory
            .Setup(factory => factory.CreateHandler(It.IsAny<string>()))
            .Returns(new HttpClientHandler());

        return new HttpService(client, handlerFactory.Object);
    }

    private sealed class HttpResult
    {
        public string? Value { get; set; }
    }

    private sealed class RecordingHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public string? RequestUri { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestUri = request.RequestUri?.OriginalString;
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return responseFactory(request);
        }
    }
}
