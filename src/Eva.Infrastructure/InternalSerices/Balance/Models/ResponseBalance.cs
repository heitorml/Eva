using System.Text.Json.Serialization;

namespace Eva.Infrastructure.InternalSerices.Balance.Models
{
    /// <summary>
    /// Representa o saldo retornado pelo serviço de consulta de cartão.
    /// </summary>
    public class ResponseBalance
    {
        [JsonPropertyName("card-balance")]
        public string? cardbalance { get; set; }
    }

}
