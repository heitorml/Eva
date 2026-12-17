namespace Eva.Infrastructure.ExternalServices.WhatsApp
{
    /// <summary>
    /// Define o envio de mensagens de texto pelo WhatsApp.
    /// </summary>
    public interface IWhatsAppService
    {
        /// <summary>
        /// Envia uma mensagem ao destinatário e retorna o identificador recebido do provedor.
        /// </summary>
        /// <param name="to">Número do destinatário no formato internacional.</param>
        /// <param name="message">Texto da mensagem.</param>
        /// <returns>Identificador da mensagem, ou texto vazio se a resposta não contiver um identificador.</returns>
        Task<string> SendMessageAsync(string to, string message);
    }
}
