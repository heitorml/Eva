using Eva.Application.Tools;
using Eva.Infrastructure.InternalSerices.SearchCard;
using Eva.Infrastructure.InternalSerices.SearchCard.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Eva.Tests.Application.Tools
{
    public class SearchCardsToolTests
    {
        private readonly Mock<ISearchCardsService> _service = new();

        [Fact]
        public async Task GetCardAync_QuandoServicoRetornaCartao_RetornaMesmoResultado()
        {
            // Arrange
            var request = new RequestSearchCard
            {
                cpf = "12345678901",
                dataNascimento = "1990-01-01",
                produto = "Produto",
                origemSolicitacao = "WhatsApp",
                idUnicoSolicitacao = "request-id"
            };

            var expected = new ResponseSearchCard
            {
                numeroCnpj = "12345678000199",
                numeroContrato = "contrato-1",
                numeroCartao = "4111111111111111",
                listagemCartoes = "cartões",
                statusConta = "ATIVA",
                codigoProduto = "produto-1",
                nomePortador = "Cliente",
                dataNascimentoPortador = "1990-01-01",
                embossingContrato = "embossing",
                identificacaoPortador = "identificação",
                razaoSocialContrato = "Empresa"
            };

            _service
                .Setup(service => service.SearchCardsAsync(request))
                .ReturnsAsync(expected);

            var sut = new SearchCardsTool(
                _service.Object,
                NullLogger<SearchCardsTool>.Instance);

            // Act
            var result = await sut.GetCardAync(request);

            // Assert
            Assert.Same(expected, result);
            _service.Verify(
                service => service.SearchCardsAsync(request),
                Times.Once);
        }

        [Fact]
        public async Task GetCardAync_QuandoServicoLancaExcecao_PropagaExcecao()
        {
            // Arrange
            var request = new RequestSearchCard { cpf = "12345678901" };
            _service
                .Setup(service => service.SearchCardsAsync(request))
                .ThrowsAsync(new HttpRequestException("Serviço indisponível"));

            var sut = new SearchCardsTool(
                _service.Object,
                NullLogger<SearchCardsTool>.Instance);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(
                () => sut.GetCardAync(request));
        }
    }
}
