using Eva.Infrastructure.InternalSerices.Eligibility.Models;
using Eva.Infrastructure.InternalSerices.HTTP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace Eva.Infrastructure.InternalSerices.Eligibility
{
    /// <summary>
    /// Envia consultas ao serviço externo de elegibilidade.
    /// </summary>
    public class EligibilityService : IEligibilityService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EligibilityService> _logger;

        /// <summary>
        /// Inicializa o serviço com cliente HTTP, configuração e logging.
        /// </summary>
        /// <param name="httpService">Cliente HTTP da aplicação.</param>
        /// <param name="configuration">Configuração do endpoint e das credenciais.</param>
        /// <param name="logger">Logger do serviço.</param>
        public EligibilityService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<EligibilityService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Serializa a consulta e a envia ao endpoint com autenticação Basic.
        /// </summary>
        /// <param name="request">Dados usados para consultar a elegibilidade.</param>
        /// <returns>Resposta HTTP recebida do serviço.</returns>
        public async Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request)
        {
            var URL_API = _configuration["EligibilityService:FullUrl"];
            var username = _configuration["EligibilityService:User"];
            var password = _configuration["EligibilityService:Password"];
            var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
            var basicAuth = Convert.ToBase64String(byteArray);
            var json = JsonSerializer.Serialize(request);


            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "Authorization",  $"Basic {basicAuth}" }
            };

            _logger.LogInformation(@$"Eligibility - EligibilityService ROTA: {URL_API}");
            _logger.LogInformation(@$"Eligibility - EligibilityService REQUEST PAYLOAD: {json}");

            var response = await _httpService.PostAsync(URL_API, json, headers);


            _logger.LogInformation(@$"EligibilityService:  {URL_API}  REQUEST: {json}  RESPONSE: {response}");

            return response;
        }
    }
}
