namespace Eva.Application.UseCases.WhatsApp.SendMessage
{
    /// <summary>
    /// Define o contrato do caso de uso de envio de mensagem.
    /// </summary>
    public interface ISendMessageUseCase
    {
        /// <summary>
        /// Envia ou processa a mensagem fornecida.
        /// </summary>
        /// <param name="userMessage">Mensagem a ser enviada.</param>
        /// <returns>Resultado do envio.</returns>
        Task<object> SendMessageAsync(string userMessage);
    }
}
