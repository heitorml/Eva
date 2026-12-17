using Microsoft.Extensions.AI;

namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage
{
    public class ReceiveMessageUseCase(IReceiveMessageAgent agent) : IReceiveMessageUseCase
    {
        public async Task<object> ReceiveMessageAsync(string userMessage)
        {
            var messages = await agent.RunAsync(userMessage);

            return messages
                .Where(message => message.Role == ChatRole.Assistant && !string.IsNullOrEmpty(message.Text))
                .Select(message => message.Contents);
        }
    }
}
