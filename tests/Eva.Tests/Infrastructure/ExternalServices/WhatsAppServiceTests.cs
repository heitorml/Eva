using Eva.Infrastructure.ExternalServices.WhatsApp;
using Eva.Infrastructure.ExternalServices.WhatsApp.WhatsAppApi;
using Microsoft.Extensions.Configuration;
using Moq;
using Refit;
using System.Net;
using System.Text.Json;

namespace Eva.Tests.Infrastructure.ExternalServices;

public class WhatsAppServiceTests
{
    private const string PhoneNumberId = "phone-id";
    private readonly Mock<IWhatsAppApi> _api = new();

    [Fact]
    public async Task SendMessageAsync_QuandoApiRetornaId_RetornaIdEEnviaPayloadEsperado()
    {
        // Arrange
        using var content = JsonDocument.Parse("""{"messages":[{"id":"wamid.123"}]}""");
        var response = CreateApiResponse(HttpStatusCode.OK, content.RootElement);
        object? sentPayload = null;
        string? sentPhoneNumberId = null;
        string? sentAuthorization = null;
        _api.Setup(api => api.SendMessageAsync(
                PhoneNumberId,
                It.IsAny<object>(),
                It.IsAny<string>()))
            .Callback((string phoneNumberId, object payload, string authorization) =>
            {
                sentPhoneNumberId = phoneNumberId;
                sentPayload = payload;
                sentAuthorization = authorization;
            })
            .ReturnsAsync(response);

        var sut = CreateSut();

        // Act
        var result = await sut.SendMessageAsync("5511999999999", "Olá, cliente");

        // Assert
        Assert.Equal("wamid.123", result);
        Assert.Equal(PhoneNumberId, sentPhoneNumberId);
        Assert.Equal("Bearer test-access-token", sentAuthorization);
        Assert.NotNull(sentPayload);
        using var sentJson = JsonDocument.Parse(JsonSerializer.Serialize(sentPayload, sentPayload.GetType()));
        Assert.Equal("5511999999999", sentJson.RootElement.GetProperty("to").GetString());
        Assert.Equal("text", sentJson.RootElement.GetProperty("type").GetString());
        Assert.Equal("Olá, cliente", sentJson.RootElement.GetProperty("text").GetProperty("body").GetString());
    }

    [Fact]
    public async Task SendMessageAsync_QuandoRespostaNaoContemId_RetornaStringVazia()
    {
        // Arrange
        using var content = JsonDocument.Parse("""{"messages":[]}""");
        _api.Setup(api => api.SendMessageAsync(
                PhoneNumberId,
                It.IsAny<object>(),
                It.IsAny<string>()))
            .ReturnsAsync(CreateApiResponse(HttpStatusCode.OK, content.RootElement));
        var sut = CreateSut();

        // Act
        var result = await sut.SendMessageAsync("5511999999999", "Olá");

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SendMessageAsync_QuandoDestinatarioVazio_LancaArgumentException(string? recipient)
    {
        // Arrange
        var sut = CreateSut();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => sut.SendMessageAsync(recipient!, "Olá"));
        _api.Verify(api => api.SendMessageAsync(
            It.IsAny<string>(), It.IsAny<object>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SendMessageAsync_QuandoMensagemNula_LancaArgumentNullException()
    {
        // Arrange
        var sut = CreateSut();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => sut.SendMessageAsync("5511999999999", null!));
    }

    private WhatsAppService CreateSut()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["WhatsApp:AccessToken"] = "test-access-token",
                ["WhatsApp:PhoneNumberId"] = PhoneNumberId
            })
            .Build();

        return new WhatsAppService(_api.Object, configuration);
    }

    private static ApiResponse<JsonElement> CreateApiResponse(HttpStatusCode statusCode, JsonElement content)
        => new(
            new HttpResponseMessage(statusCode),
            content,
            new RefitSettings());
}
