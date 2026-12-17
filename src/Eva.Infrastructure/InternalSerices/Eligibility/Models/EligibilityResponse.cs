namespace Eva.Infrastructure.InternalSerices.Eligibility.Models
{
    /// <summary>
    /// Representa a resposta de elegibilidade, incluindo produtos e status do cliente.
    /// </summary>
    public class EligibilityResponse
    {
        public string id { get; set; }
        public string documentNumber { get; set; }
        public Status[] status { get; set; }
        public Eligibleproduct[] eligibleProducts { get; set; }
        public Registeredproduct[] registeredProducts { get; set; }
        public string companyName { get; set; }
    }

    /// <summary>
    /// Representa um status registrado para a consulta de elegibilidade.
    /// </summary>
    public class Status
    {
        public DateTime dateRegister { get; set; }
        public int status { get; set; }
        public string description { get; set; }
        public string message { get; set; }
        public bool current { get; set; }
    }

    /// <summary>
    /// Representa um produto para o qual o cliente é elegível.
    /// </summary>
    public class Eligibleproduct
    {
        public string acronyms { get; set; }
        public string code { get; set; }
        public Businesscondition businessCondition { get; set; }
    }

    /// <summary>
    /// Representa um produto já registrado para o cliente.
    /// </summary>
    public class Registeredproduct
    {
        public string acronyms { get; set; }
        public string code { get; set; }
        public Businesscondition businessCondition { get; set; }
    }

    /// <summary>
    /// Contém as condições comerciais associadas a um produto.
    /// </summary>
    public class Businesscondition
    {
        public float administrationFee { get; set; }
        public float paymentManagementFee { get; set; }
        public float transactionFee { get; set; }
        public int joinFee { get; set; }
        public bool annualFee { get; set; }
        public int closeDay { get; set; }
        public int refundPeriod { get; set; }
    }

    /// <summary>
    /// Representa os erros retornados pela consulta de elegibilidade.
    /// </summary>
    public class Errors
    {
        public string application { get; set; }
        public string[] messages { get; set; }
    }
}
