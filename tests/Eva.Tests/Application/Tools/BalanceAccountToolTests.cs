using Eva.Application.Tools;
using Eva.Infrastructure.InternalSerices.Balance;
using Eva.Infrastructure.InternalSerices.Balance.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Eva.Tests.Application.Tools
{

    public class BalanceAccountToolTests
    {
        private readonly Mock<IBalanceAccountService> _service = new();

        [Fact]
        public async Task GetBalanceAccountAsync_QuandoServicoRetornaSaldo_RetornaMesmoSaldo()
        {
            // Arrange
            const string cpf = "12345678901";
            var expected = new ResponseBalance { cardbalance = "125.50" };

            _service
                .Setup(service => service.GetSaldo(cpf))
                .ReturnsAsync(expected);

            var sut = new BalanceAccountTool(
                _service.Object,
                NullLogger<SearchCardsTool>.Instance);

            // Act
            var result = await sut.GetBalanceAccountAsync(cpf);

            // Assert
            Assert.Same(expected, result);
            Assert.Equal("125.50", result.cardbalance);
        }

        [Fact]
        public async Task GetBalanceAccountAsync_QuandoServicoLancaExcecao_PropagaExcecao()
        {
            // Arrange
            const string cpf = "12345678901";
            _service
                .Setup(service => service.GetSaldo(cpf))
                .ThrowsAsync(new HttpRequestException("Serviço indisponível"));

            var sut = new BalanceAccountTool(
                _service.Object,
                NullLogger<SearchCardsTool>.Instance);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(
                () => sut.GetBalanceAccountAsync(cpf));
        }
    }
}
