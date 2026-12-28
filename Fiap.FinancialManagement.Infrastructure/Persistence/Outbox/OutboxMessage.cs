using System.Text.Json;
using Fiap.FinancialManagement.Domain.Common;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Outbox;

public class OutboxMessage
{
    public const int MaxAttempts = 5;

    private static readonly Dictionary<string, Type> EventTypes = typeof(IDomainEvent).Assembly
        .GetTypes()
        .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(IDomainEvent)))
        .ToDictionary(type => type.Name);

    public Guid OutboxMessageId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime OccurredAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public int Attempts { get; private set; }
    public string? LastError { get; private set; }

    protected OutboxMessage()
    {
    }

    public OutboxMessage(IDomainEvent domainEvent)
    {
        var type = domainEvent.GetType();

        OutboxMessageId = Guid.NewGuid();
        EventType = type.Name;
        Payload = JsonSerializer.Serialize(domainEvent, type);
        OccurredAt = domainEvent.OccurredAt;
    }

    public IDomainEvent ToDomainEvent()
    {
        return (IDomainEvent)JsonSerializer.Deserialize(Payload, EventTypes[EventType])!;
    }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTime.UtcNow;
        LastError = null;
    }

    public void MarkAsFailed(string error)
    {
        Attempts++;
        LastError = error.Length > 1000 ? error[..1000] : error;
    }
}
