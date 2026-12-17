# 🛒 EVA - IA - Assitente de atendimento e credenciamento de vendas 

O projeto tem como efetuar atendimento por meio um assistente inteligente orquestrado por um Agente de IA que usa um LLM hospedado no Github model.
Sua função é auxiliar no credenciamento de vendas, respondendo perguntas frequentes e guiando os usuários através do processo de venda.

Não se trata de um chatbot comum, mas sim de um sistema avançado que utiliza técnicas de Processamento de Linguagem Natural (NLP) para entender e responder às necessidades dos usuários de forma eficaz. 

Esta é uma abordagem que conbina a integração com whatsapp business API para comunicação, um modelo de linguagem grande (LLM) para compreensão e geração de respostas, e um agente de IA para gerenciar o fluxo de interação.

Microserviços criados:

- `Eva.WhatsApp` - Serviço responsável pela integração com a API do WhatsApp Business, gerenciando o envio e recebimento de mensagens.
- `Eva.Worker` - Serviço de processamento em segundo plano que lida com tarefas assíncronas, como o processamento de mensagens recebidas e o envio de respostas.


Abaixo segue os detalhes da implementação 


---
### 🔄 EVA Agente de IA

O agente de IA é responsável por gerenciar o fluxo de interação com o usuário. Ele utiliza um modelo de linguagem grande (LLM) hospedado no GitHub Model para compreender as mensagens recebidas e gerar respostas apropriadas.

- Também é responsável por guiar o usuário através do processo de credenciamento de vendas, fazendo perguntas relevantes e fornecendo informações úteis.
- Interage com os outros microserviços para enviar e receber mensagens via WhatsApp Business API.
- Decide quando iniciar, finalizar ou abandonar uma conversa com o usuário, gerenciando o estado da interação de forma eficiente.
- Também pode solicitar o credenciamento de vendas quando apropriado, garantindo que o processo seja conduzido de maneira fluida e eficaz.

### 🔄 Libs Mágicas

- **GitHub Model**: Utilizado para hospedagem do modelo de linguagem grande (LLM) que compreende e gera respostas.
- **OpenAI GPT-4**: Utilizado para complementar o modelo de linguagem, forne
- **Microsoft.Extensions.AI.OpenAI**: Framework para construção de agentes de IA, facilitando a integração com o LLM e a gestão do fluxo de interação.
- **Microsoft.Agents.AI**: 

### 🔄 Eventos

- `AccreditationRequested` 
- `ConversationAbandoned` 
- `ConversationFinalized` 
- `ConversationStarted` 

---

### Sobre a mensageria 

Os eventos são transmitos através do messageBroker RabbitMq, a implementação utiliza o MasstransitV8 (https://masstransit.io/quick-starts).
- **MassTransitV8**: biblioteca de mensageria para comunicação entre microsserviços
- **ServiceBus**: broker de mensagens usado como transporte

---
### Sobre a aborgem arquitetural

Para esta solução foi escolhida a Clean Architecture que traz os benefícios

- Separação de responsabilidades em 4 camadas principais
- Independência da infraestrutura
- Inversão de dependência via interfaces
- Facilidade para testes unitários e mocks

## 📁 Projetos

| Projeto | Caminho | Camada | Descrição |
|---|---|---|---|
| `Eva.WhatsApp` | `src/Presentation/Eva.WhatsApp` | Presentation | API para integração com WhatsApp |
| `Eva.Worker` | `src/Presentation/Eva.Worker` | Presentation | Processamento assíncrono de mensagens |
| `Eva.Application` | `src/Eva.Application` | Application | Casos de uso, agentes e ferramentas |
| `Eva.Domain` | `src/Eva.Domain` | Domain | Entidades e regras de domínio |
| `Eva.Infrastructure` | `src/Eva.Infrastructure` | Infrastructure | Integrações e serviços externos |
| `Eva.Tests` | `tests/Eva.Tests` | Tests | Testes unitários xUnit + Moq |

A solução `Eva.slnx` permanece na raiz. Projetos da aplicação ficam em `src/` e projetos de teste em `tests/`.

---

## 🛠️ Tecnologias e Padrões Utilizados

### 🧼 Clean Architecture
- Separação de responsabilidades em 4 camadas principais
- Independência da infraestrutura
- Inversão de dependência via interfaces
- Facilidade para testes unitários e mocks

### 🟣 .NET 10
- Última versão LTS da plataforma .NET
- Alto desempenho e suporte a APIs modernas


### 🔁 Worker Service
- Utilizado para processamentos em background com o `Eva.Worker`
- Ideal para filas, cron jobs ou mensageria

### 🧼 Resilience 
- Polly - Biblioteca de politicas de resiliencia em chamadas Http
- Politicas de retentativas exponencial
- Circuit Breaker
- Timeout

### 📦 Refit 
- Para comunicação entre a `Eva.Worker` e `WhatsApp.Api`
- Abstrai toda a implementação do HttpClient 

### ✔️ Fail Fast Validation 
- Utiliza a biblioteca FluentValidation para efetuar validações de requisições

### 🗂️ Repositorio NoSQL 
- Utilização do MongoDb para armazenamento não relacional dos documentos  

### 📦 MassTransit + ServiceBus
- **MassTransit**: biblioteca de mensageria para comunicação entre microsserviços
- **ServiceBus**: broker de mensagens usado como transporte

### 🧪 xUnit + Moq
- **xUnit**: framework de testes unitários
- **Moq**: criação de mocks de dependências para testes

### 📈 Monitoramento Jeager
- a definir

### 📊 Coverlet + Cobertura + Azure Pipelines
- **Coverlet**: biblioteca para análise de cobertura de código
- Geração de relatórios no formato `cobertura.xml` (compatível com CI)

### 📈 GitHub Actions (Em desenvolvimento)
- CI/CD automatizado
- Build, testes, publicação e upload de artefatos
- Geração de resultados de testes e cobertura de código


---

## ✅ Pré-requisitos

Certifique-se de que os seguintes softwares estejam instalados em sua máquina:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/) 
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) ou [Visual Studio Code](https://code.visualstudio.com/)
- [Postman]

---

## 🔐 Configuração local de segredos (User Secrets)

Os projetos `Eva.WhatsApp` e `Eva.Worker` já possuem `UserSecretsId`. Os builders padrão do .NET carregam esses valores automaticamente quando o ambiente é `Development`; não coloque chaves, tokens, senhas ou connection strings em `appsettings.json` nem no controle de versão.

User Secrets são locais à máquina e separados por projeto. Configure em cada projeto que for executar (os comandos abaixo usam PowerShell e devem ser executados na raiz do repositório):

```powershell
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<seu-recurso>.openai.azure.com/" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet user-secrets set "AzureOpenAI:ApiKey" "<sua-chave>" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet user-secrets set "ConnectionStrings:ServiceBus" "<connection-string-do-service-bus>" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet user-secrets set "WhatsApp:AccessToken" "<token-de-acesso>" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet user-secrets set "WhatsApp:PhoneNumberId" "<id-do-numero>" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
```

Para executar o Worker, configure também seu armazenamento separado de User Secrets:

```powershell
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<seu-recurso>.openai.azure.com/" --project src\Presentation\Eva.Worker\Eva.Worker.csproj
dotnet user-secrets set "AzureOpenAI:ApiKey" "<sua-chave>" --project src\Presentation\Eva.Worker\Eva.Worker.csproj
dotnet user-secrets set "ConnectionStrings:ServiceBus" "<connection-string-do-service-bus>" --project src\Presentation\Eva.Worker\Eva.Worker.csproj
```

Adicione somente as integrações utilizadas pelo processo que será executado. As chaves de configuração aceitas pelos serviços são:

| Chave | Valores | Usada por |
|---|---|---|
| `EligibilityService:FullUrl` | URL | API e Worker |
| `EligibilityService:User` / `EligibilityService:Password` | usuário e senha | API e Worker |
| `AccreditationService:FullUrl` | URL | API e Worker |
| `AccreditationService:User` / `AccreditationService:Password` | usuário e senha | API e Worker |
| `SearchCardsService:FullUrl` | URL | API e Worker |
| `BalanceAccountService:FullUrl` / `BalanceAccountService:Token` | URL e token | API e Worker |
| `ReissueService:FullUrl` / `ReissueService:Token` | URL e token | API e Worker |
| `ReemissaoService:FullUrl` / `ReemissaoService:Token` | URL e token | API e Worker |

Exemplo de cadastro de uma credencial adicional (repita para o projeto que será executado):

```powershell
dotnet user-secrets set "EligibilityService:User" "<usuario>" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet user-secrets set "EligibilityService:Password" "<senha>" --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
```

Para listar configurações cadastradas, observe que o comando também exibe os valores secretos no terminal:

```powershell
dotnet user-secrets list --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet user-secrets list --project src\Presentation\Eva.Worker\Eva.Worker.csproj
```

Os perfis de execução em `Properties\launchSettings.json` definem o ambiente `Development` para a API e o Worker. No Visual Studio, selecione o projeto como perfil de inicialização. Pelo terminal, execute sem `--no-launch-profile` para que o `dotnet run` aplique o perfil e carregue User Secrets:

```powershell
dotnet run --project src\Presentation\Eva.WhatsApp\Eva.WhatsApp.csproj
dotnet run --project src\Presentation\Eva.Worker\Eva.Worker.csproj
```

Se iniciar o assembly diretamente ou usar `--no-launch-profile`, defina o ambiente manualmente antes de executar: `ASPNETCORE_ENVIRONMENT=Development` para a API e `DOTNET_ENVIRONMENT=Development` para o Worker.

Para remover um valor, use `dotnet user-secrets remove "<chave>" --project <arquivo.csproj>`; para apagar todo o armazenamento local do projeto, use `dotnet user-secrets clear --project <arquivo.csproj>`. User Secrets não são criptografados e servem apenas para desenvolvimento local; em produção, use um cofre de segredos ou identidade gerenciada.

## 👨‍💻 Autor

Desenvolvido com 💻 por **Heitor Machado**

- 📧 Email: machado.loureiro@gmail.com  
- 💼 LinkedIn: [linkedin.com/in/heitormachadoloureiro/](https://www.linkedin.com/in/heitormachadoloureiro/)  
- 🐙 GitHub: [github.com/heitorml](https://github.com/heitorml)  

Sinta-se à vontade para contribuir, abrir issues ou dar uma ⭐ no repositório!




