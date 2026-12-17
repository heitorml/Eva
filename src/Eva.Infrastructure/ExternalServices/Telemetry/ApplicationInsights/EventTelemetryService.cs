using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

/// <summary>
/// Define operações para registrar eventos e exceções na telemetria.
/// </summary>
public interface IEventTelemetryService
{
    /// <summary>
    /// Registra um evento com propriedades e métricas opcionais.
    /// </summary>
    /// <param name="name">Nome do evento.</param>
    /// <param name="props">Propriedades associadas ao evento.</param>
    /// <param name="metrics">Métricas numéricas associadas ao evento.</param>
    void TrackEvent(string name, IDictionary<string,string>? props = null, IDictionary<string,double>? metrics = null);
    /// <summary>
    /// Registra uma exceção com propriedades opcionais.
    /// </summary>
    /// <param name="ex">Exceção registrada.</param>
    /// <param name="props">Propriedades associadas à exceção.</param>
    void TrackException(Exception ex, IDictionary<string,string>? props = null);
}

/// <summary>
/// Implementa o registro de eventos e exceções usando Application Insights.
/// </summary>
public class EventTelemetryService : IEventTelemetryService
{
    private readonly TelemetryClient _telemetryClient;

    /// <summary>
    /// Inicializa o serviço com o cliente de telemetria.
    /// </summary>
    /// <param name="telemetryClient">Cliente Application Insights usado para enviar os dados.</param>
    public EventTelemetryService(TelemetryClient telemetryClient) => _telemetryClient = telemetryClient;

    /// <summary>
    /// Cria e envia um evento, copiando propriedades e métricas fornecidas.
    /// </summary>
    /// <param name="name">Nome do evento.</param>
    /// <param name="props">Propriedades opcionais associadas ao evento.</param>
    /// <param name="metrics">Métricas opcionais associadas ao evento.</param>
    public void TrackEvent(string name, IDictionary<string,string>? props = null, IDictionary<string,double>? metrics = null)
    {
        var et = new EventTelemetry(name);
        if (props != null) foreach (var kv in props) et.Properties[kv.Key] = kv.Value;
        if (metrics != null) foreach (var kv in metrics) et.Metrics[kv.Key] = kv.Value;
        _telemetryClient.TrackEvent(et);
    }

    /// <summary>
    /// Cria e envia telemetria para uma exceção, incluindo suas propriedades opcionais.
    /// </summary>
    /// <param name="ex">Exceção registrada.</param>
    /// <param name="props">Propriedades opcionais associadas à exceção.</param>
    public void TrackException(Exception ex, IDictionary<string,string>? props = null)
    {
        var et = new ExceptionTelemetry(ex);
        if (props != null) foreach (var kv in props) et.Properties[kv.Key] = kv.Value;
        _telemetryClient.TrackException(et);
    }
}   