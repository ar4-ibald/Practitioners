
using System.Text.Json;
using Confluent.Kafka;

namespace Practitioners.Api.Kafka;

public class KafkaProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaProducer> _logger;

    public KafkaProducer(IConfiguration cfg, ILogger<KafkaProducer> logger)
    {
        _logger = logger;
        var config = new ProducerConfig
        {
            BootstrapServers = cfg["Kafka:BootstrapServers"] ?? "kafka:9092",
            EnableIdempotence = true,
            Acks = Acks.All
        };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishImportAsync(object payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var result = await _producer.ProduceAsync("practitioners.import",
            new Message<string, string> { Key = Guid.NewGuid().ToString(), Value = json });
        _logger.LogInformation("Published to {Topic} at offset {Offset}", result.Topic, result.Offset);
    }

    public void Dispose() => _producer.Dispose();
}