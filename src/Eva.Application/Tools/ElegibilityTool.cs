using Eva.Infrastructure.InternalSerices.Eligibility;
using Eva.Infrastructure.InternalSerices.Eligibility.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace Eva.Application.Tools
{
    /// <summary>
    /// Ferramenta do agente responsável por consultar a elegibilidade de um documento.
    /// </summary>
    /// <remarks>
    /// É um wrapper fino sobre <see cref="IEligibilityService"/>: registra o início e a
    /// conclusão da consulta e devolve a resposta do serviço sem interpretar o status HTTP.
    /// </remarks>
    public class ElegibilityTool
    {
        private readonly IEligibilityService _eligibilityService;
        private readonly ILogger<ElegibilityTool> _logger;

        /// <summary>
        /// Inicializa a ferramenta com o serviço de elegibilidade e o logger.
        /// </summary>
        /// <param name="eligibilityService">Serviço que consulta a elegibilidade.</param>
        /// <param name="logger">Logger usado para registrar a consulta.</param>
        public ElegibilityTool(
            IEligibilityService eligibilityService,
            ILogger<ElegibilityTool> logger)
        {
            _eligibilityService = eligibilityService;
            _logger = logger;
        }

        /// <summary>
        /// Consulta a elegibilidade associada ao documento informado.
        /// </summary>
        /// <param name="request">Dados da consulta, incluindo o número do documento.</param>
        /// <returns>
        /// A <see cref="HttpResponseMessage"/> retornada pelo serviço de elegibilidade,
        /// repassada sem interpretação do código de status.
        /// </returns>
        /// <remarks>
        /// Exceções lançadas pelo serviço de elegibilidade são propagadas ao chamador,
        /// pois esta ferramenta não faz tratamento de erros próprio.
        /// </remarks>
        [Description("Faz a consulta de elegibilidade através do número do documento do cliente.")]
        public async Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request)
        {
            _logger.LogInformation(
                "Iniciando consulta de elegibilidade para o documento: {DocumentNumber}",
                request.DocumentNumber);

            var response = await _eligibilityService.GetEligibilityAsync(request);

            if (response.Content is null || response.Content.Headers.ContentLength == 0)
            {
                response.Content = new StringContent(string.Empty);
            }

            _logger.LogInformation(
                "Consulta de elegibilidade concluída para o documento: {DocumentNumber}",
                request.DocumentNumber);

            return response;
        }
    }
}
