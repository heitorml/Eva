using Eva.Infrastructure.InternalSerices.Balance.Models;

namespace Eva.Infrastructure.InternalSerices.Balance
{
    /// <summary>
    /// Define a consulta de saldo de uma conta de cartão.
    /// </summary>
    public interface IBalanceAccountService
    {
        /// <summary>
        /// Consulta o saldo associado ao número de cartão informado.
        /// </summary>
        /// <param name="cardNumber">Número do cartão consultado.</param>
        /// <returns>Dados de saldo retornados pelo serviço.</returns>
        public Task<ResponseBalance> GetSaldo(string cardNumber);
    }
}
