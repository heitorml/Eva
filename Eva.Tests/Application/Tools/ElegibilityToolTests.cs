using Eva.Application.Tools;
using Eva.Infrastructure.InternalSerices.Eligibility;
using Eva.Infrastructure.InternalSerices.Eligibility.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Net;

namespace Eva.Tests.Application.Tools
{
    public class ElegibilityToolTests
    {
        private readonly Mock<IEligibilityService> _eligibilityService = new();

        private ElegibilityTool CreateSut()
            => new(
                _eligibilityService.Object,
                NullLogger<ElegibilityTool>.Instance);

        [Fact]
        public async Task GetEligibilityAsync_QuandoServicoRetornaConteudo_RetornaMesmaResposta()
        {
            // Arrange
            var request = new EligibilityRequest { DocumentNumber = "12345678901" };
            using var expected = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"eligible\":true}")
            };

            _eligibilityService
                .Setup(service => service.GetEligibilityAsync(request))
                .ReturnsAsync(expected);

            var sut = CreateSut();

            // Act
            var result = await sut.GetEligibilityAsync(request);

            // Assert
            Assert.Same(expected, result);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.Equal(
                "{\"eligible\":true}",
                await result.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task GetEligibilityAsync_QuandoServicoRetornaConteudoAusente_PreservaStatusERetornaCorpoVazio()
        {
            // Arrange
            var request = new EligibilityRequest { DocumentNumber = "12345678901" };
            using var expected = new HttpResponseMessage(HttpStatusCode.NoContent);

            _eligibilityService
                .Setup(service => service.GetEligibilityAsync(request))
                .ReturnsAsync(expected);

            var sut = CreateSut();

            // Act
            var result = await sut.GetEligibilityAsync(request);

            // Assert
            Assert.Same(expected, result);
            Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);
            Assert.Equal(string.Empty, await result.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task GetEligibilityAsync_QuandoServicoRetornaConteudoVazio_PreservaStatusECorpoVazio()
        {
            // Arrange
            var request = new EligibilityRequest { DocumentNumber = "12345678901" };
            using var expected = new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent(string.Empty)
            };

            _eligibilityService
                .Setup(service => service.GetEligibilityAsync(request))
                .ReturnsAsync(expected);

            var sut = CreateSut();

            // Act
            var result = await sut.GetEligibilityAsync(request);

            // Assert
            Assert.Same(expected, result);
            Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            Assert.Equal(string.Empty, await result.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task GetEligibilityAsync_QuandoServicoLancaExcecao_PropagaExcecao()
        {
            // Arrange
            var request = new EligibilityRequest { DocumentNumber = "12345678901" };

            _eligibilityService
                .Setup(service => service.GetEligibilityAsync(request))
                .ThrowsAsync(new HttpRequestException("Serviço indisponível"));

            var sut = CreateSut();

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(
                () => sut.GetEligibilityAsync(request));
        }
    }
}
