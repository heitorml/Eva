using Eva.Infrastructure.InternalSerices.Accreditation.Models;

namespace Eva.Infrastructure.InternalSerices.Accreditation
{
    /// <summary>
    /// Define a operação de solicitação de credenciamento.
    /// </summary>
    public interface IAccreditationService
    {
        /// <summary>
        /// Envia os dados de credenciamento ao serviço externo.
        /// </summary>
        /// <param name="request">Dados usados na solicitação.</param>
        /// <returns>Resposta HTTP do serviço externo.</returns>
        public Task<HttpResponseMessage> Request(RequestAccreditation request);
    }
}
