using Eva.Application.Tools;
using Eva.Infrastructure.InternalSerices.Accreditation;
using Eva.Infrastructure.InternalSerices.Accreditation.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Eva.Tests.Application.Tools
{

    public class AccreditationToolTests
    {
        private readonly Mock<IAccreditationService> _service = new();

        [Fact]
        public async Task AccreditationAsync_QuandoServicoRetornaResposta_RetornaMesmaResposta()
        {
            // Arrange
            var request = new RequestAccreditation
            {
                documentNumber = "12345678901",
                uuid = "request-id",
                serparPromotional = false,
                contact = new Contact
                {
                    documentNumber = "12345678901",
                    name = "Cliente",
                    phone = "5511999999999",
                    email = "cliente@example.com"
                },
                bankData = new Bankdata
                {
                    name = "Banco",
                    account = "12345",
                    agency = "0001",
                    code = "001"
                },
                affiliations = Array.Empty<Affiliation>()
            };

            using var expected = new HttpResponseMessage(System.Net.HttpStatusCode.Accepted);
            _service
                .Setup(service => service.Request(request))
                .ReturnsAsync(expected);

            var sut = new AccreditationTool(
                _service.Object,
                NullLogger<AccreditationTool>.Instance);

            // Act
            var result = await sut.AccreditationAsync(request);

            // Assert
            Assert.Same(expected, result);
            Assert.Equal(System.Net.HttpStatusCode.Accepted, result.StatusCode);
        }

        [Fact]
        public async Task AccreditationAsync_QuandoServicoLancaExcecao_PropagaExcecao()
        {
            // Arrange
            var request = new RequestAccreditation();
            _service
                .Setup(service => service.Request(request))
                .ThrowsAsync(new HttpRequestException("Serviço indisponível"));

            var sut = new AccreditationTool(
                _service.Object,
                NullLogger<AccreditationTool>.Instance);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(
                () => sut.AccreditationAsync(request));
        }
    }
}
