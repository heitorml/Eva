namespace Eva.Application.Events
{
    /// <summary>
    /// Evento publicado quando uma conversa é iniciada com uma mensagem.
    /// </summary>
    /// <param name="ConversationId">Identificador da conversa.</param>
    /// <param name="Message">Mensagem que iniciou a conversa.</param>
    public record ConversationStarted(string ConversationId, string Message);
}
