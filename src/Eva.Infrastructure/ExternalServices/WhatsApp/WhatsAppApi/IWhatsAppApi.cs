using Refit;
using System.Text.Json;

namespace Eva.Infrastructure.ExternalServices.WhatsApp.WhatsAppApi
{
    /// <summary>
    /// Define chamadas Refit à API de mensagens do WhatsApp.
    /// </summary>
    public interface IWhatsAppApi
    {
        /// <summary>
        /// Envia o payload de uma mensagem para o número de telefone configurado.
        /// </summary>
        /// <param name="phoneNumberId">Identificador do número de telefone da API.</param>
        /// <param name="payload">Conteúdo da mensagem enviado no corpo da requisição.</param>
        /// <param name="authorization">Cabeçalho de autorização da API.</param>
        /// <returns>Resposta da API contendo o JSON recebido.</returns>
        [Post("/{phoneNumberId}/messages")]
        Task<ApiResponse<JsonElement>> SendMessageAsync(
            [AliasAs("phoneNumberId")] string phoneNumberId,
            [Body] object payload,
            [Header("Authorization")] string authorization);
    }
}