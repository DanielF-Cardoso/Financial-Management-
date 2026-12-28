using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Outbox;

public class OutboxProcessor : BackgroundService
{
    private const int BatchSize = 20;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ProcessBatchAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Outbox processor stopped");
        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        try
        {
            foreach (var messageId in await ListPendingAsync(cancellationToken))
            {
                await ProcessMessageAsync(messageId, cancellationToken);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogError(exception, "Outbox batch failed");
        }
    }

    private async Task<List<Guid>> ListPendingAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FinancialDbContext>();

        return await context.OutboxMessages
            .Where(message => message.ProcessedAt == null && message.Attempts < OutboxMessage.MaxAttempts)
            .OrderBy(message => message.OccurredAt)
            .Select(message => message.OutboxMessageId)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);
    }

    private async Task ProcessMessageAsync(Guid messageId, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<FinancialDbContext>();
            var message = await context.OutboxMessages.SingleAsync(
                item => item.OutboxMessageId == messageId, cancellationToken);

            await DispatchAsync(scope.ServiceProvider, message.ToDomainEvent(), cancellationToken);

            message.MarkAsProcessed();
            await context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Event {EventType} processed from message {MessageId}", message.EventType, messageId);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogError(exception, "Outbox message {MessageId} failed", messageId);
            await RegisterFailureAsync(messageId, exception.Message, cancellationToken);
        }
    }

    private async Task RegisterFailureAsync(Guid messageId, string error, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FinancialDbContext>();
        var message = await context.OutboxMessages.SingleAsync(
            item => item.OutboxMessageId == messageId, cancellationToken);

        message.MarkAsFailed(error);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static Task DispatchAsync(
        IServiceProvider serviceProvider,
        IDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return DispatchTypedAsync(serviceProvider, (dynamic)domainEvent, cancellationToken);
    }

    private static async Task DispatchTypedAsync<T>(
        IServiceProvider serviceProvider,
        T domainEvent,
        CancellationToken cancellationToken) where T : IDomainEvent
    {
        foreach (var handler in serviceProvider.GetServices<IDomainEventHandler<T>>())
        {
            await handler.HandleAsync(domainEvent, cancellationToken);
        }
    }
}
