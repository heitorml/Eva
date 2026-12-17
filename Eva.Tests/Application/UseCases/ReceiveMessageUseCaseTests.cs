using Eva.Application.UseCases.WhatsApp.ReceiveMessage;
using Microsoft.Extensions.AI;
using Moq;

namespace Eva.Tests.Application.UseCases;

public class ReceiveMessageUseCaseTests
{
    private readonly Mock<IReceiveMessageAgent> _agent = new();

    [Fact]
    public async Task ReceiveMessageAsync_QuandoAgenteRetornaMensagens_RetornaSomenteRespostasAssistantComTexto()
    {
        // Arrange
        const string userMessage = "Preciso consultar meu cartão";
        var assistantResponse = new ChatMessage(ChatRole.Assistant, "Olá, posso ajudar.");
        var secondAssistantResponse = new ChatMessage(ChatRole.Assistant, "Informe seu documento.");
        var messages = new[]
        {
            new ChatMessage(ChatRole.User, "Mensagem do usuário"),
            assistantResponse,
            new ChatMessage(ChatRole.Assistant, string.Empty),
            secondAssistantResponse
        };

        _agent
            .Setup(agent => agent.RunAsync(userMessage))
            .ReturnsAsync(messages);

        var sut = new ReceiveMessageUseCase(_agent.Object);

        // Act
        var result = await sut.ReceiveMessageAsync(userMessage);

        // Assert
        var contents = Assert.IsAssignableFrom<IEnumerable<IList<AIContent>>>(result);
        Assert.Equal(
            new[] { assistantResponse.Contents, secondAssistantResponse.Contents },
            contents);
        _agent.Verify(agent => agent.RunAsync(userMessage), Times.Once);
    }

    [Fact]
    public async Task ReceiveMessageAsync_QuandoAgenteLancaExcecao_PropagaExcecao()
    {
        // Arrange
        const string userMessage = "Olá";
        _agent
            .Setup(agent => agent.RunAsync(userMessage))
            .ThrowsAsync(new InvalidOperationException("Falha no agente"));

        var sut = new ReceiveMessageUseCase(_agent.Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.ReceiveMessageAsync(userMessage));
    }
}
