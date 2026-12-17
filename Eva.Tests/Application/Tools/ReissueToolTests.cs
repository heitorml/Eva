using Eva.Application.Tools;
using Eva.Infrastructure.InternalSerices.Reissue;
using Eva.Infrastructure.InternalSerices.Reissue.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Eva.Tests.Application.Tools
{
    public class ReissueToolTests
    {
        private readonly Mock<IReissueService> _service = new();

        [Fact]
        public async Task RequestReissueAsync_QuandoServicoRetornaResposta_RetornaResposta()
        {
            // Arrange
            const string cpf = "12345678901";
            const string? matricula = "M-123";
            const string nome = "Cliente";
            const string dataNascimento = "1990-01-01";
            const string motivo = "Cartão danificado";
            const string expected = "Solicitação recebida";

            _service
                .Setup(service => service.Request(It.Is<RequestReissue>(request =>
                    request.Cpf == cpf &&
                    request.Matricula == matricula &&
                    request.Nome == nome &&
                    request.DataNascimento == dataNascimento &&
                    request.Motivo == motivo)))
                .ReturnsAsync(expected);

            var sut = new ReissueTool(
                _service.Object,
                NullLogger<ReissueTool>.Instance);

            // Act
            var result = await sut.RequestReissueAsync(
                cpf,
                matricula,
                nome,
                dataNascimento,
                motivo);

            // Assert
            Assert.Equal(expected, result);
            _service.Verify(
                service => service.Request(It.IsAny<RequestReissue>()),
                Times.Once);
        }

        [Fact]
        public async Task RequestReissueAsync_QuandoServicoLancaExcecao_PropagaExcecao()
        {
            // Arrange
            _service
                .Setup(service => service.Request(It.IsAny<RequestReissue>()))
                .ThrowsAsync(new HttpRequestException("Serviço indisponível"));

            var sut = new ReissueTool(
                _service.Object,
                NullLogger<ReissueTool>.Instance);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(() =>
                sut.RequestReissueAsync(
                    "12345678901",
                    null,
                    "Cliente",
                    "1990-01-01",
                    "Cartão danificado"));
        }
    }
}
