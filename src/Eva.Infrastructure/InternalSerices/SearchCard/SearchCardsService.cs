using Eva.Infrastructure.InternalSerices.HTTP;
using Eva.Infrastructure.InternalSerices.SearchCard.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Eva.Infrastructure.InternalSerices.SearchCard
{
    /// <summary>
    /// Envia solicitações de pesquisa de cartão ao serviço interno configurado.
    /// </summary>
    public class SearchCardsService : ISearchCardsService
    {
        private readonly IHttpService _httpService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SearchCardsService> _logger;

        /// <summary>
        /// Inicializa o serviço de pesquisa com cliente HTTP, configuração e logging.
        /// </summary>
        /// <param name="httpService">Cliente HTTP da aplicação.</param>
        /// <param name="configuration">Configuração do endpoint.</param>
        /// <param name="logger">Logger do serviço.</param>
        public SearchCardsService(
            IHttpService httpService,
            IConfiguration configuration,
            ILogger<SearchCardsService> logger)
        {
            _httpService = httpService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Serializa os critérios e envia uma requisição POST ao serviço de pesquisa.
        /// </summary>
        /// <param name="request">Critérios da pesquisa de cartão.</param>
        /// <returns>Resposta desserializada do serviço.</returns>
        public Task<ResponseSearchCard> SearchCardsAsync(RequestSearchCard request)
        {
            var URL_API = _configuration["SearchCardsService:FullUrl"] ?? "";
            var retorno = _httpService.PostAsync<ResponseSearchCard>(URL_API, JsonSerializer.Serialize(request));

            _logger.LogInformation("SearchCardsService: {URL} {Request}",
                URL_API,
                JsonSerializer.Serialize(request));

            return retorno;
        }
    }
}
