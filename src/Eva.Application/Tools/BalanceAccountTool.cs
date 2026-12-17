using Eva.Infrastructure.InternalSerices.Balance;
using Eva.Infrastructure.InternalSerices.Balance.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace Eva.Application.Tools
{
    /// <summary>
    /// Expõe ao agente a consulta de saldo de uma conta de cartão.
    /// </summary>
    public class BalanceAccountTool
    {
        private readonly IBalanceAccountService _saldoService;
        private readonly ILogger<SearchCardsTool> _logger;

        /// <summary>
        /// Inicializa a ferramenta com o serviço de saldo e o logger utilizado atualmente.
        /// </summary>
        /// <param name="saldoService">Serviço que consulta o saldo.</param>
        /// <param name="logger">Logger utilizado para registrar a consulta.</param>
        public BalanceAccountTool(IBalanceAccountService saldoService, ILogger<SearchCardsTool> logger)
        {
            _saldoService = saldoService;
            _logger = logger;
        }

        /// <summary>
        /// Consulta e devolve o saldo associado ao documento informado.
        /// </summary>
        /// <param name="cpf">Documento do cliente usado na consulta.</param>
        /// <returns>Dados de saldo retornados pelo serviço.</returns>
        [Description("Faz a consulta de saldo do cartão através do número do documento do cliente.")]
        public async Task<ResponseBalance> GetBalanceAccountAsync(string cpf)
        {
            _logger.LogInformation("Iniciando consulta de saldo : {cpf}", cpf);
            var response = await _saldoService.GetSaldo(cpf);
            _logger.LogInformation("Consulta consulta de saldo concluída : {cardNumber}", cpf);
            return response;
        }
    }
}
