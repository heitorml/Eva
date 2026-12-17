using Eva.Infrastructure.InternalSerices.Balance.Models;
using Eva.Infrastructure.InternalSerices.HTTP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Eva.Infrastructure.InternalSerices.Balance
{
    /// <summary>
    /// Consulta saldo no serviço externo configurado.
    /// </summary>
    public class BalanceAccountService : IBalanceAccountService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BalanceAccountService> _logger;

        /// <summary>
        /// Inicializa o serviço de saldo com cliente HTTP, configuração e logging.
        /// </summary>
        /// <param name="httpService">Cliente HTTP da aplicação.</param>
        /// <param name="configuration">Configuração do endpoint e token de acesso.</param>
        /// <param name="logger">Logger do serviço.</param>
        public BalanceAccountService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<BalanceAccountService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Envia o número do cartão e o token configurado ao endpoint de saldo.
        /// </summary>
        /// <param name="cardNumber">Número do cartão a consultar.</param>
        /// <returns>Saldo retornado pelo serviço externo.</returns>
        public async Task<ResponseBalance> GetSaldo(string cardNumber)
        {
            string URL_API = _configuration["BalanceAccountService:FullUrl"] ?? "";
            string TOKEN = _configuration["BalanceAccountService:Token"] ?? "";
            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "card_number", cardNumber },
                { "token", TOKEN }
            };

            var retorno = await _httpService.PostAsync<ResponseBalance>(URL_API, string.Empty, headers);

            _logger.LogInformation("SaldoService: {Headers} {URL} {Request}",
                JsonSerializer.Serialize(headers),
                URL_API,
                cardNumber);

            return retorno;
        }
    }
}
