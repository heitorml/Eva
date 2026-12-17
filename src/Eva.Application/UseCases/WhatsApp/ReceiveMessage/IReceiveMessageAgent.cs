using Microsoft.Extensions.AI;

namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage;

/// <summary>
/// Abstrai a execução do agente conversacional usado pelo caso de uso de recebimento.
/// </summary>
public interface IReceiveMessageAgent
{
    /// <summary>
    /// Executa o agente com a mensagem fornecida.
    /// </summary>
    /// <param name="userMessage">Mensagem original do usuário.</param>
    /// <returns>Mensagens produzidas pelo agente.</returns>
    Task<IEnumerable<ChatMessage>> RunAsync(string userMessage);
}
