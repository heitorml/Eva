using Eva.Infrastructure.InternalSerices.Eligibility.Models;

namespace Eva.Infrastructure.InternalSerices.Eligibility
{
    /// <summary>
    /// Define a consulta de elegibilidade de um cliente.
    /// </summary>
    public interface IEligibilityService
    {
        /// <summary>
        /// Envia os dados do cliente para consulta de elegibilidade.
        /// </summary>
        /// <param name="request">Critérios da consulta de elegibilidade.</param>
        /// <returns>Resposta HTTP do serviço de elegibilidade.</returns>
        public Task<HttpResponseMessage> GetEligibilityAsync(EligibilityRequest request);
    }
}
