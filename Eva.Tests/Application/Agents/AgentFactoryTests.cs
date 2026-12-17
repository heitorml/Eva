using Azure;
using Azure.AI.OpenAI;
using Eva.Application.Agents;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Eva.Tests.Application.Agents;

public class AgentFactoryTests
{
    private static AzureOpenAIClient CreateAzureClient()
        => new(
            new Uri("https://localhost:8080"),
            new AzureKeyCredential("test-key-not-used"));

    [Fact]
    public void AddAgentEva_QuandoConfigurado_ComSucessoCriaChatClientAgent()
    {
        // Arrange
        var azureClient = CreateAzureClient();
        var services = new ServiceCollection();
        var serviceProvider = services.BuildServiceProvider();
        var configuration = new ConfigurationBuilder().Build();

        // Act
        var agent = EvaAgent.AddAgentEva(
            azureClient,
            serviceProvider.GetRequiredService<IServiceScopeFactory>(),
            configuration);

        // Assert
        Assert.NotNull(agent);
        Assert.IsType<ChatClientAgent>(agent);
    }

    [Fact]
    public void AddWhatsAppAgent_QuandoConfigurado_ComSucessoCriaChatClientAgent()
    {
        // Arrange
        var azureClient = CreateAzureClient();
        var services = new ServiceCollection();
        var serviceProvider = services.BuildServiceProvider();
        var configuration = new ConfigurationBuilder().Build();

        // Act
        var agent = WhatsAppAgent.AddWhatsAppAgent(
            azureClient,
            serviceProvider.GetRequiredService<IServiceScopeFactory>(),
            configuration);

        // Assert
        Assert.NotNull(agent);
        Assert.IsType<ChatClientAgent>(agent);
    }
}
