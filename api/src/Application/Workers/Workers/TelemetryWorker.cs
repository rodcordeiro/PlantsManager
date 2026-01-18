using Application.DTO;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MQTTnet;
using System.Text.Json;


namespace Application.Workers;
public class TelemetryWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TelemetryWorker> _logger;

    private readonly IMqttClient _client;
    private readonly MqttClientOptions _options;
    private readonly IConfiguration _config;

    public TelemetryWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<TelemetryWorker> logger,
        IConfiguration config)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _config = config;

        var factory = new MqttClientFactory();
        _client = factory.CreateMqttClient();
        IMqttOptions options = (IMqttOptions)_config.GetSection("MQTT");



        _options = new MqttClientOptionsBuilder()
        .WithTcpServer(options.HOST, options.PORT)
            .WithCredentials(
               options.USER,
                options.PASS
            )
            .WithCleanSession()
            .Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                string topic = e.ApplicationMessage.Topic;
                string json = e.ApplicationMessage.ConvertPayloadToString();

                _logger.LogInformation($"📡 MQTT Telemetry received. Topic={topic} Payload={json}");

                var telemetry = JsonSerializer.Deserialize<TelemetryDto>(json);

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PlantManagerDbContext>();

                db.Telemetries.Add(new Telemetry
                {
                    device_id = telemetry!.DeviceId,
                    temperature = telemetry.Temperature,
                    humidity = telemetry.Humidity,
                    timestamp = telemetry.Timestamp
                });

                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem MQTT.");
            }
        };

        _client.ConnectedAsync += e =>
        {
            _logger.LogInformation("🌱 API conectada ao broker MQTT!");
            return Task.CompletedTask;
        };

        await _client.ConnectAsync(_options, stoppingToken);

        await _client.SubscribeAsync("plantmanager/devices/+/telemetry");

        _logger.LogInformation("📡 Escutando tópico: plantmanager/devices/+/telemetry");
    }
}


public class IMqttOptions
{
    public string? HOST { get; set; }
    public int? PORT { get; set; }
    public string? USER { get; set; }
    public string? PASS { get; set; }
}