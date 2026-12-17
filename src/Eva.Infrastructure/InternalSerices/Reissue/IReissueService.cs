using Eva.Infrastructure.InternalSerices.Reissue.Models;

namespace Eva.Infrastructure.InternalSerices.Reissue
{
    /// <summary>
    /// Define operações para solicitar e confirmar a reemissão de cartões.
    /// </summary>
    public interface IReissueService
    {
        /// <summary>
        /// Confirma a solicitação de reemissão identificada pelo valor informado.
        /// </summary>
        /// <param name="id">Identificador da solicitação.</param>
        /// <returns>Conteúdo retornado pelo serviço de confirmação.</returns>
        Task<string> Confirm(string id);
        /// <summary>
        /// Solicita a reemissão e retorna o identificador extraído do primeiro link da resposta.
        /// </summary>
        /// <param name="solicitacao">Dados da solicitação de reemissão.</param>
        /// <returns>Identificador extraído da URL do primeiro link.</returns>
         Task<string> Request(RequestReissue solicitacao);
    }
}
