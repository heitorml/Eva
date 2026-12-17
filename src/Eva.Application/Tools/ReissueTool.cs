using Eva.Infrastructure.InternalSerices.Reissue;
using Eva.Infrastructure.InternalSerices.Reissue.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace Eva.Application.Tools
{
    /// <summary>
    /// Expõe ao agente a solicitação de reemissão de cartão.
    /// </summary>
    public class ReissueTool
    {
        private readonly IReissueService _reemissaoService;
        private readonly ILogger<ReissueTool> _logger;

        /// <summary>
        /// Inicializa a ferramenta com o serviço de reemissão e o logger.
        /// </summary>
        /// <param name="reemissaoService">Serviço que solicita a reemissão.</param>
        /// <param name="logger">Logger usado para registrar a operação.</param>
        public ReissueTool(IReissueService reemissaoService, ILogger<ReissueTool> logger)
        {
            _reemissaoService = reemissaoService;
            _logger = logger;
        }

        /// <summary>
        /// Cria os dados da solicitação e os envia ao serviço de reemissão.
        /// </summary>
        /// <param name="cpf">Documento do titular do cartão.</param>
        /// <param name="matricula">Matrícula do titular, quando disponível.</param>
        /// <param name="nome">Nome do titular.</param>
        /// <param name="dataNascimento">Data de nascimento do titular.</param>
        /// <param name="motivo">Motivo informado para a reemissão.</param>
        /// <returns>Identificador ou mensagem retornada pelo serviço.</returns>
        [Description("Solicita uma reemissão do cartão.")]
        public async Task<string> RequestReissueAsync(
            string cpf,
            string? matricula,
            string nome,
            string dataNascimento,
            string motivo)
        {
            var solicitacao = new RequestReissue
            {
                Cpf = cpf,
                Matricula = matricula,
                Nome = nome,
                DataNascimento = dataNascimento,
                Motivo = motivo
            };
            _logger.LogInformation("Iniciando solicitação de reemissão de cartão para CPF: {Cpf}", cpf);
            var resposta = await _reemissaoService.Request(solicitacao);
            _logger.LogInformation("Solicitação de reemissão de cartão concluída para CPF: {Cpf}", cpf);
            return resposta;
        }
    }
}
