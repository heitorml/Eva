using Eva.Application.UseCases.WhatsApp.SendMessage;

namespace Eva.Tests.Application.UseCases;

public class SendMessageUseCaseTests
{
    [Fact]
    public async Task SendMessageAsync_QuandoImplementacaoAindaNaoExiste_LancaNotImplementedException()
    {
        // Arrange
        var sut = new SendMessageUseCase();

        // Act & Assert
        await Assert.ThrowsAsync<NotImplementedException>(
            () => sut.SendMessageAsync("Mensagem para enviar"));
    }
}
