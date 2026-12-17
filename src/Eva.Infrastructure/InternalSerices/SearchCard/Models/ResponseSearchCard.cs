namespace Eva.Infrastructure.InternalSerices.SearchCard.Models
{
    /// <summary>
    /// Representa os dados de cartão, contrato e portador retornados pela pesquisa.
    /// </summary>
    public class ResponseSearchCard
    {
        public string numeroCnpj { get; set; }
        public string numeroContrato { get; set; }
        public string numeroCartao { get; set; }
        public string listagemCartoes { get; set; }
        public string statusConta { get; set; }
        public string codigoProduto { get; set; }
        public string nomePortador { get; set; }
        public string dataNascimentoPortador { get; set; }
        public string embossingContrato { get; set; }
        public string identificacaoPortador { get; set; }
        public string razaoSocialContrato { get; set; }
    }
}
