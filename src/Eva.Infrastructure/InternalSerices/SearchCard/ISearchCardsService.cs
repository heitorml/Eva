using Eva.Infrastructure.InternalSerices.SearchCard.Models;

namespace Eva.Infrastructure.InternalSerices.SearchCard
{
    /// <summary>
    /// Define a consulta de cartões por critérios de pesquisa.
    /// </summary>
    public interface ISearchCardsService
    {
        /// <summary>
        /// Consulta cartões usando os dados da solicitação fornecida.
        /// </summary>
        /// <param name="request">Critérios da consulta.</param>
        /// <returns>Dados do cartão encontrados pelo serviço.</returns>
        Task<ResponseSearchCard> SearchCardsAsync(RequestSearchCard request);
    }
}
