using Fiap.FinancialManagement.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.HasKey(message => message.OutboxMessageId);
        builder.Property(message => message.OutboxMessageId).ValueGeneratedNever();
        builder.Property(message => message.EventType).HasMaxLength(200);
        builder.Property(message => message.LastError).HasMaxLength(1000);
        builder.HasIndex(message => new { message.ProcessedAt, message.OccurredAt });
    }
}
