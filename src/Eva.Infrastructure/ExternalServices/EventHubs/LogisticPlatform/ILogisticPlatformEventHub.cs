using MassTransit;

namespace Eva.Infrastructure.ExternalServices.EventHubs.LogisticPlatform
{
    /// <summary>
    /// Identifica o barramento MassTransit usado para eventos da plataforma logística.
    /// </summary>
    public interface ILogisticPlatformEventHub : IBus
    {
    }
}
