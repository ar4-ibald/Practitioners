// Practitioner.Consumer/PractitionerImportConsumer.cs
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Practitioners.Api.Models;
using Practitioners.Api.Data;
using System.Text.Json;
using Practitioners.Data;

public class PractitionerImportConsumer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PractitionerImportConsumer> _logger;
    private readonly IConfiguration _cfg;

    public PractitionerImportConsumer(IServiceScopeFactory sf,
        ILogger<PractitionerImportConsumer> log, IConfiguration cfg)
    { _scopeFactory = sf; _logger = log; _cfg = cfg; }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _cfg["Kafka:BootstrapServers"] ?? "kafka:9092",
            GroupId = "practitioner-import",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe("practitioners.import");
        _logger.LogInformation("Consumer started");

        while (!ct.IsCancellationRequested)
        {
            try
            {
                var cr = consumer.Consume(ct);
                await ProcessAsync(cr.Message.Value, ct);
                consumer.Commit(cr);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import error");
                await Task.Delay(1000, ct);
            }
        }
        consumer.Close();
    }

    private async Task ProcessAsync(string json, CancellationToken ct)
    {
        var batch = JsonSerializer.Deserialize<ImportBatchDto>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (batch is null) return;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        foreach (var dto in batch.Items)
        {
            // Идемпотентность: пропускаем уже обработанные события
            var exists = await db.Practitioners
                .AnyAsync(x => x.SourceEventId == dto.SourceEventId, ct);
            if (exists) { _logger.LogInformation("Skip duplicate {Id}", dto.SourceEventId); continue; }

            db.Practitioners.Add(new Practitioner
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Phone = dto.Phone,
                Speciality = dto.Speciality,
                PlaceOfWork = dto.PlaceOfWork,
                Email = dto.Email,
                IsActive = dto.IsActive ?? true,
                SourceEventId = dto.SourceEventId
            });
        }
        await db.SaveChangesAsync(ct);
    }
}

public record ImportBatchDto(List<ImportItemDto> Items);
public record ImportItemDto(
    string SourceEventId, string FirstName, string LastName,
    string? Phone, string? Speciality, string? PlaceOfWork,
    string? Email, bool? IsActive);