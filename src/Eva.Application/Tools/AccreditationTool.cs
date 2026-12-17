using Eva.Infrastructure.InternalSerices.Accreditation;
using Eva.Infrastructure.InternalSerices.Accreditation.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace Eva.Application.Tools
{
    /// <summary>
    /// Expõe ao agente a operação de credenciamento de clientes.
    /// </summary>
    public class AccreditationTool
    {
        private readonly IAccreditationService _service;
        private readonly ILogger<AccreditationTool> _logger;

        /// <summary>
        /// Inicializa a ferramenta com o serviço de credenciamento e o logger.
        /// </summary>
        /// <param name="service">Serviço que executa o credenciamento.</param>
        /// <param name="logger">Logger usado para registrar o início e a conclusão da operação.</param>
        public AccreditationTool(IAccreditationService service, ILogger<AccreditationTool> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Envia ao serviço os dados de credenciamento recebidos.
        /// </summary>
        /// <param name="request">Dados do cliente, da conta bancária e das afiliações.</param>
        /// <returns>Resposta HTTP devolvida pelo serviço de credenciamento.</returns>
        [Description("Faz o credenciamento do cliente.")]
        public async Task<HttpResponseMessage> AccreditationAsync(RequestAccreditation request)
        {
            _logger.LogInformation("Iniciando requisição de habilitação para credenciamento.");
            var response = await _service.Request(request);
            _logger.LogInformation("Requisição de habilitação para credenciamento concluída.");
            return response;
        }
    }
}

