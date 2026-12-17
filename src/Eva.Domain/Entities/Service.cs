namespace Eva.Domain.Entities
{
    /// <summary>
    /// Representa um serviço disponível no domínio.
    /// </summary>
    public class Service
    {
        /// <summary>Obtém ou define o identificador do serviço.</summary>
        public Guid Id { get; set; }
        /// <summary>Obtém ou define o nome do serviço.</summary>
        public string Name { get; set; }
        /// <summary>Obtém ou define a descrição do serviço.</summary>
        public string Description { get; set; }

    }
}
