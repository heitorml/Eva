using MassTransit;

namespace Eva.Infrastructure.ExternalServices.EventHubs.CardPlatform
{
    /// <summary>
    /// Identifica o barramento MassTransit usado para eventos da plataforma de cartões.
    /// </summary>
    public interface ICardPlatformEventHub : IBus
    {
    }
}
