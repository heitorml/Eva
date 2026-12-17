using Azure.AI.OpenAI;
using Eva.Application.Agents;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Eva.Application.UseCases.WhatsApp.ReceiveMessage;

/// <summary>
/// Implementa a execução do agente Eva usando Azure OpenAI.
/// </summary>
public sealed class EvaReceiveMessageAgent(
    AzureOpenAIClient azureOpenAIClient,
    IServiceScopeFactory serviceScopeFactory,
    IConfiguration configuration) : IReceiveMessageAgent
{
    /// <summary>
    /// Cria o agente Eva, executa a mensagem e retorna as mensagens produzidas.
    /// </summary>
    /// <param name="userMessage">Mensagem original do usuário.</param>
    /// <returns>Mensagens produzidas durante a execução do agente.</returns>
    public async Task<IEnumerable<ChatMessage>> RunAsync(string userMessage)
    {
        var agent = EvaAgent.AddAgentEva(azureOpenAIClient, serviceScopeFactory, configuration);
        var response = await agent.RunAsync(userMessage);
        return response.Messages;
    }
}
