namespace Eva.Infrastructure.InternalSerices.HTTP
{
    /// <summary>
    /// Define operações HTTP genéricas usadas pelos serviços internos.
    /// </summary>
    public interface IHttpService
    {
        /// <summary>
        /// Executa uma requisição GET e desserializa a resposta JSON.
        /// </summary>
        /// <typeparam name="T">Tipo do conteúdo JSON esperado.</typeparam>
        /// <param name="baseUrl">Endereço base da requisição.</param>
        /// <param name="queryParams">Parâmetros opcionais da query string.</param>
        /// <param name="headers">Cabeçalhos opcionais.</param>
        /// <returns>Objeto desserializado ou <see langword="null"/> quando a resposta não contém conteúdo compatível.</returns>
        Task<T?> GetAsync<T>(string baseUrl, Dictionary<string, string?>? queryParams = null, Dictionary<string, string>? headers = null);
        /// <summary>
        /// Executa uma requisição POST, exige status HTTP de sucesso e desserializa a resposta JSON.
        /// </summary>
        /// <typeparam name="T">Tipo do conteúdo JSON esperado.</typeparam>
        /// <param name="url">Endereço da requisição.</param>
        /// <param name="data">Conteúdo JSON enviado no corpo.</param>
        /// <param name="headers">Cabeçalhos opcionais.</param>
        /// <param name="queryParams">Parâmetros opcionais da query string.</param>
        /// <returns>Objeto desserializado ou <see langword="null"/> quando não há conteúdo compatível.</returns>
        Task<T?> PostAsync<T>(string url, string data, Dictionary<string, string>? headers = null, Dictionary<string, string?>? queryParams = null);
        /// <summary>
        /// Executa uma requisição POST e devolve a resposta HTTP sem validar o status.
        /// </summary>
        /// <param name="url">Endereço da requisição.</param>
        /// <param name="data">Conteúdo enviado no corpo.</param>
        /// <param name="headers">Cabeçalhos opcionais.</param>
        /// <param name="queryParams">Parâmetros opcionais da query string.</param>
        /// <returns>Resposta HTTP recebida.</returns>
        Task<HttpResponseMessage?> PostAsync(string url, string data, Dictionary<string, string>? headers = null, Dictionary<string, string?>? queryParams = null);
    }
}
