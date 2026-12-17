using Azure.AI.OpenAI;
using Eva.Application.Agents;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage;

public sealed class EvaReceiveMessageAgent(
    AzureOpenAIClient azureOpenAIClient,
    IServiceScopeFactory serviceScopeFactory,
    IConfiguration configuration) : IReceiveMessageAgent
{
    public async Task<IEnumerable<ChatMessage>> RunAsync(string userMessage)
    {
        var agent = EvaAgent.AddAgentEva(azureOpenAIClient, serviceScopeFactory, configuration);
        var response = await agent.RunAsync(userMessage);
        return response.Messages;
    }
}
