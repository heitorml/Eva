using MassTransit;

namespace Eva.Infrastructure.ExternalServices.EventHubs.CustomerPlaform
{
    /// <summary>
    /// Identifica o barramento MassTransit usado para eventos da plataforma de clientes.
    /// </summary>
    public interface ICustomerPlatformEventHub : IBus
    {
    }
}
