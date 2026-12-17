using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;
using System.Collections.Concurrent;

namespace Eva.Tests.Infrastructure.ExternalServices;

public class EventTelemetryServiceTests
{
    [Fact]
    public void TrackEvent_QuandoPropriedadesEMetricasFornecidas_EnviaTelemetryCompleta()
    {
        // Arrange
        using var channel = new CapturingTelemetryChannel();
        using var configuration = TelemetryConfiguration.CreateDefault();
        configuration.TelemetryChannel = channel;
        var sut = new EventTelemetryService(new TelemetryClient(configuration));
        var properties = new Dictionary<string, string> { ["source"] = "unit-test" };
        var metrics = new Dictionary<string, double> { ["count"] = 3 };

        // Act
        sut.TrackEvent("message.received", properties, metrics);

        // Assert
        var telemetry = Assert.IsType<EventTelemetry>(Assert.Single(channel.Telemetry));
        Assert.Equal("message.received", telemetry.Name);
        Assert.Equal("unit-test", telemetry.Properties["source"]);
        Assert.Equal(3, telemetry.Metrics["count"]);
    }

    [Fact]
    public void TrackException_QuandoExcecaoEPropriedadesFornecidas_EnviaExceptionTelemetry()
    {
        // Arrange
        using var channel = new CapturingTelemetryChannel();
        using var configuration = TelemetryConfiguration.CreateDefault();
        configuration.TelemetryChannel = channel;
        var sut = new EventTelemetryService(new TelemetryClient(configuration));
        var exception = new InvalidOperationException("Falha de teste");
        var properties = new Dictionary<string, string> { ["operation"] = "receive" };

        // Act
        sut.TrackException(exception, properties);

        // Assert
        var telemetry = Assert.IsType<ExceptionTelemetry>(Assert.Single(channel.Telemetry));
        Assert.Equal("Falha de teste", telemetry.Exception.Message);
        Assert.Equal("receive", telemetry.Properties["operation"]);
    }

    private sealed class CapturingTelemetryChannel : ITelemetryChannel
    {
        public ConcurrentBag<Microsoft.ApplicationInsights.Channel.ITelemetry> Telemetry { get; } = new();
        public bool? DeveloperMode { get; set; }
        public string EndpointAddress { get; set; } = string.Empty;

        public void Send(Microsoft.ApplicationInsights.Channel.ITelemetry item)
            => Telemetry.Add(item);

        public void Flush()
        {
        }

        public void Dispose()
        {
        }
    }
}
