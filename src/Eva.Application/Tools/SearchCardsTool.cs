using Eva.Infrastructure.InternalSerices.SearchCard;
using Eva.Infrastructure.InternalSerices.SearchCard.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace Eva.Application.Tools
{
    /// <summary>
    /// Expõe ao agente a consulta de dados de cartões, contrato e portador.
    /// </summary>
    public class SearchCardsTool
    {
        private readonly ISearchCardsService _consultaCartaoApi;
        private readonly ILogger<SearchCardsTool> _logger;

        /// <summary>
        /// Inicializa a ferramenta com o serviço de consulta de cartões e o logger.
        /// </summary>
        /// <param name="consultaCartaoApi">Serviço que consulta cartões.</param>
        /// <param name="logger">Logger usado para registrar a consulta.</param>
        public SearchCardsTool(
            ISearchCardsService consultaCartaoApi,
            ILogger<SearchCardsTool> logger)
        {
            _consultaCartaoApi = consultaCartaoApi;
            _logger = logger;
        }

        /// <summary>
        /// Consulta os dados de cartão correspondentes aos critérios informados.
        /// </summary>
        /// <param name="request">Critérios de pesquisa do cartão.</param>
        /// <returns>Dados do cartão, contrato e portador retornados pelo serviço.</returns>
        [Description("Obtém dados do cartão, contrato e usuário. O cartão é um produto.")]
        public async Task<ResponseSearchCard> GetCardAync(RequestSearchCard request)
        {
            _logger.LogInformation("Iniciando consulta de cartão para CPF: {Cpf}", request.cpf);
            var response = await _consultaCartaoApi.SearchCardsAsync(request);
            _logger.LogInformation("Requisição de consulta de cartão: {@Request}", request);
            return response;
        }
    }
}
