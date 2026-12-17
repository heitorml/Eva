namespace Eva.Infrastructure.InternalSerices.Reissue.Models
{
    /// <summary>
    /// Representa um link disponibilizado na resposta de reemissão.
    /// </summary>
    public class Link
    {
        public string rel { get; set; }
        public string href { get; set; }
        public string method { get; set; }
    }

    /// <summary>
    /// Contém os links retornados pelo serviço de reemissão.
    /// </summary>
    public class ResponseReissue
    {
        public List<Link> Links { get; set; }
    }

}
