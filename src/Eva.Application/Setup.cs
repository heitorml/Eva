using Azure;
using Azure.AI.OpenAI;
using Eva.Application.UseCases.WhatsApp.ReceiveMessage;
using Eva.Application.UseCases.WhatsApp.SendMessage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Eva.Application
{
    /// <summary>
    /// Contém extensões para registrar dependências da camada Application.
    /// </summary>
    public static class Setup
    {
        /// <summary>
        /// Registra o cliente Azure OpenAI e os serviços de casos de uso no contêiner de DI.
        /// </summary>
        /// <param name="services">Contêiner de serviços da aplicação.</param>
        /// <param name="configuration">Configuração usada para criar o cliente Azure OpenAI.</param>
        public static void AddApplicationServices(
           this IServiceCollection services,
           IConfiguration configuration)
        {
            var azureOpenAIChatClient = new AzureOpenAIClient(
                 new Uri(configuration["AzureOpenAI:Endpoint"]),
                 new AzureKeyCredential(configuration["AzureOpenAI:ApiKey"]));

            services.AddSingleton(azureOpenAIChatClient);
            services.AddScoped<IReceiveMessageAgent, EvaReceiveMessageAgent>();
            services.AddScoped<IReceiveMessageUseCase, ReceiveMessageUseCase>();
            services.AddScoped<ISendMessageUseCase, SendMessageUseCase>();

        }

    }
}
