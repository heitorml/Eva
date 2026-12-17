namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage
{
    /// <summary>
    /// Define o caso de uso para processar uma mensagem recebida.
    /// </summary>
    public interface IReceiveMessageUseCase
    {
        /// <summary>
        /// Processa a mensagem recebida e retorna o resultado produzido pelo agente.
        /// </summary>
        /// <param name="userMessage">Mensagem original recebida do usuário.</param>
        /// <returns>Resultado do processamento da mensagem.</returns>
        Task<object> ReceiveMessageAsync(string userMessage);
    }
}
