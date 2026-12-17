
namespace Eva.Application.UseCases.WhatsApp.SendMessage
{
    /// <summary>
    /// Implementa o caso de uso de envio de mensagem, ainda não implementado.
    /// </summary>
    public class SendMessageUseCase : ISendMessageUseCase
    {
        /// <summary>
        /// Método reservado para o envio de mensagens; atualmente lança <see cref="NotImplementedException"/>.
        /// </summary>
        /// <param name="userMessage">Mensagem a ser enviada.</param>
        /// <returns>Uma tarefa com o resultado quando a implementação estiver disponível.</returns>
        public Task<object> SendMessageAsync(string userMessage)
        {
            throw new NotImplementedException();
        }
    }
}
