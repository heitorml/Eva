using Microsoft.Extensions.AI;

namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage;

public interface IReceiveMessageAgent
{
    Task<IEnumerable<ChatMessage>> RunAsync(string userMessage);
}
