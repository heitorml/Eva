using Microsoft.Extensions.AI;

namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage
{
    /// <summary>
    /// Processa uma mensagem recebida e seleciona as respostas textuais do agente.
    /// </summary>
    public class ReceiveMessageUseCase(IReceiveMessageAgent agent) : IReceiveMessageUseCase
    {
        /// <summary>
        /// Executa o agente e devolve os conteúdos de mensagens Assistant não vazias.
        /// </summary>
        /// <param name="userMessage">Mensagem original recebida do usuário.</param>
        /// <returns>Conteúdos das mensagens de resposta do agente.</returns>
        public async Task<object> ReceiveMessageAsync(string userMessage)
        {
            var messages = await agent.RunAsync(userMessage);

            return messages
                .Where(message => message.Role == ChatRole.Assistant && !string.IsNullOrEmpty(message.Text))
                .Select(message => message.Contents);
        }
    }
}
