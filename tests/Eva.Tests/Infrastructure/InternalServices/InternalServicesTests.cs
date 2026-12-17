using Eva.Infrastructure.InternalSerices.Accreditation;
using Eva.Infrastructure.InternalSerices.Accreditation.Models;
using Eva.Infrastructure.InternalSerices.Balance;
using Eva.Infrastructure.InternalSerices.Balance.Models;
using Eva.Infrastructure.InternalSerices.Eligibility;
using Eva.Infrastructure.InternalSerices.Eligibility.Models;
using Eva.Infrastructure.InternalSerices.HTTP;
using Eva.Infrastructure.InternalSerices.Reissue;
using Eva.Infrastructure.InternalSerices.Reissue.Models;
using Eva.Infrastructure.InternalSerices.SearchCard;
using Eva.Infrastructure.InternalSerices.SearchCard.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Net;

namespace Eva.Tests.Infrastructure.InternalServices;

public class AccreditationServiceTests
{
    private readonly Mock<IHttpService> _http = new();

    [Fact]
    public async Task Request_QuandoHttpRetornaResposta_RetornaRespostaEEnviaPayloadAutenticado()
    {
        // Arrange
        var configuration = InfrastructureTestConfiguration.CreateConfiguration(new Dictionary<string, string?>
        {
            ["AccreditationService:FullUrl"] = "https://service.test/accreditation",
            ["AccreditationService:User"] = "user",
            ["AccreditationService:Password"] = "password"
        });
        using var expected = new HttpResponseMessage(HttpStatusCode.Accepted);
        _http.Setup(http => http.PostAsync(
                "https://service.test/accreditation",
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, string>>(),
                null))
            .ReturnsAsync(expected);
        var sut = new AccreditationService(
            _http.Object,
            configuration,
            NullLogger<AccreditationService>.Instance);
        var request = new RequestAccreditation { documentNumber = "12345678901" };

        // Act
        var result = await sut.Request(request);

        // Assert
        Assert.Same(expected, result);
        _http.Verify(http => http.PostAsync(
            "https://service.test/accreditation",
            It.Is<string>(body => body.Contains("12345678901")),
            It.Is<Dictionary<string, string>>(headers =>
                headers["Authorization"] == "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes("user:password"))),
            null), Times.Once);
    }
}

public class BalanceAccountServiceTests
{
    private readonly Mock<IHttpService> _http = new();

    [Fact]
    public async Task GetSaldo_QuandoHttpRetornaSaldo_RetornaSaldoEEnviaHeaders()
    {
        // Arrange
        const string cardNumber = "4111111111111111";
        var expected = new ResponseBalance { cardbalance = "87.65" };
        var configuration = InfrastructureTestConfiguration.CreateConfiguration(new Dictionary<string, string?>
        {
            ["BalanceAccountService:FullUrl"] = "https://service.test/balance",
            ["BalanceAccountService:Token"] = "token-value"
        });
        _http.Setup(http => http.PostAsync<ResponseBalance>(
                "https://service.test/balance",
                string.Empty,
                It.IsAny<Dictionary<string, string>>(),
                null))
            .ReturnsAsync(expected);
        var sut = new BalanceAccountService(
            _http.Object,
            configuration,
            NullLogger<BalanceAccountService>.Instance);

        // Act
        var result = await sut.GetSaldo(cardNumber);

        // Assert
        Assert.Same(expected, result);
        _http.Verify(http => http.PostAsync<ResponseBalance>(
            "https://service.test/balance",
            string.Empty,
            It.Is<Dictionary<string, string>>(headers =>
                headers["card_number"] == cardNumber && headers["token"] == "token-value"),
            null), Times.Once);
    }
}

public class EligibilityServiceTests
{
    private readonly Mock<IHttpService> _http = new();

    [Fact]
    public async Task GetEligibilityAsync_QuandoHttpRetornaResposta_RetornaRespostaEEnviaAutenticacao()
    {
        // Arrange
        var configuration = InfrastructureTestConfiguration.CreateConfiguration(new Dictionary<string, string?>
        {
            ["EligibilityService:FullUrl"] = "https://service.test/eligibility",
            ["EligibilityService:User"] = "eligibility-user",
            ["EligibilityService:Password"] = "eligibility-password"
        });
        using var expected = new HttpResponseMessage(HttpStatusCode.OK);
        _http.Setup(http => http.PostAsync(
                "https://service.test/eligibility",
                It.IsAny<string>(),
                It.IsAny<Dictionary<string, string>>(),
                null))
            .ReturnsAsync(expected);
        var sut = new EligibilityService(
            _http.Object,
            configuration,
            NullLogger<EligibilityService>.Instance);
        var request = new EligibilityRequest { DocumentNumber = "12345678901" };

        // Act
        var result = await sut.GetEligibilityAsync(request);

        // Assert
        Assert.Same(expected, result);
        _http.Verify(http => http.PostAsync(
            "https://service.test/eligibility",
            It.Is<string>(body => body.Contains("12345678901")),
            It.Is<Dictionary<string, string>>(headers =>
                headers["Authorization"] == "Basic " + Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes("eligibility-user:eligibility-password"))),
            null), Times.Once);
    }
}

public class SearchCardsServiceTests
{
    private readonly Mock<IHttpService> _http = new();

    [Fact]
    public async Task SearchCardsAsync_QuandoHttpRetornaCartao_RetornaCartaoEEnviaRequestSerializado()
    {
        // Arrange
        var expected = new ResponseSearchCard { numeroCartao = "4111111111111111" };
        var configuration = InfrastructureTestConfiguration.CreateConfiguration(new Dictionary<string, string?>
        {
            ["SearchCardsService:FullUrl"] = "https://service.test/cards"
        });
        _http.Setup(http => http.PostAsync<ResponseSearchCard>(
                "https://service.test/cards",
                It.IsAny<string>(),
                null,
                null))
            .ReturnsAsync(expected);
        var sut = new SearchCardsService(
            _http.Object,
            configuration,
            NullLogger<SearchCardsService>.Instance);
        var request = new RequestSearchCard { cpf = "12345678901" };

        // Act
        var result = await sut.SearchCardsAsync(request);

        // Assert
        Assert.Same(expected, result);
        _http.Verify(http => http.PostAsync<ResponseSearchCard>(
            "https://service.test/cards",
            It.Is<string>(body => body.Contains("12345678901")),
            null,
            null), Times.Once);
    }
}

public class ReissueServiceTests
{
    private readonly Mock<IHttpService> _http = new();

    [Fact]
    public async Task Confirm_QuandoHttpRetornaIdentificador_RetornaIdentificadorEUsaToken()
    {
        // Arrange
        var configuration = InfrastructureTestConfiguration.CreateConfiguration(new Dictionary<string, string?>
        {
            ["ReissueService:FullUrl"] = "https://service.test/reissue",
            ["ReissueService:Token"] = "confirm-token"
        });
        _http.Setup(http => http.PostAsync<string>(
                "https://service.test/reissue/operation-123",
                null!,
                It.IsAny<Dictionary<string, string>>(),
                null))
            .ReturnsAsync("confirmed");
        var sut = new ReissueService(
            _http.Object,
            configuration,
            NullLogger<ReissueService>.Instance);

        // Act
        var result = await sut.Confirm("operation-123");

        // Assert
        Assert.Equal("confirmed", result);
        _http.Verify(http => http.PostAsync<string>(
            "https://service.test/reissue/operation-123",
            null!,
            It.Is<Dictionary<string, string>>(headers => headers["token"] == "confirm-token"),
            null), Times.Once);
    }

    [Fact]
    public async Task Request_QuandoHttpRetornaLink_RetornaUltimoSegmentoDoLink()
    {
        // Arrange
        var configuration = InfrastructureTestConfiguration.CreateConfiguration(new Dictionary<string, string?>
        {
            ["ReemissaoService:FullUrl"] = "https://service.test/reissue",
            ["ReemissaoService:Token"] = "request-token"
        });
        var response = new ResponseReissue
        {
            Links = [new Link { href = "https://service.test/reissue/operation-456" }]
        };
        _http.Setup(http => http.GetAsync<ResponseReissue>(
                "https://service.test/reissue",
                It.IsAny<Dictionary<string, string?>>(),
                It.IsAny<Dictionary<string, string>>()))
            .ReturnsAsync(response);
        var sut = new ReissueService(
            _http.Object,
            configuration,
            NullLogger<ReissueService>.Instance);
        var request = new RequestReissue
        {
            Cpf = "12345678901",
            Matricula = null,
            Nome = "Cliente",
            DataNascimento = "1990-01-01",
            Motivo = "Cartão danificado",
            Produto = "produto",
            NumeroCartao = "4111111111111111"
        };

        // Act
        var result = await sut.Request(request);

        // Assert
        Assert.Equal("operation-456", result);
        _http.Verify(http => http.GetAsync<ResponseReissue>(
            "https://service.test/reissue",
            It.Is<Dictionary<string, string?>>(query =>
                query["cpf"] == request.Cpf &&
                query["matricula"] == string.Empty &&
                query["nome"] == request.Nome &&
                query["dt_nascimento"] == request.DataNascimento &&
                query["motivo"] == request.Motivo),
            It.Is<Dictionary<string, string>>(headers =>
                headers["token"] == "request-token" &&
                headers["card_number"] == request.NumeroCartao)), Times.Once);
    }
}

internal static class InfrastructureTestConfiguration
{
    public static IConfiguration CreateConfiguration(IDictionary<string, string?> settings)
        => new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
}
