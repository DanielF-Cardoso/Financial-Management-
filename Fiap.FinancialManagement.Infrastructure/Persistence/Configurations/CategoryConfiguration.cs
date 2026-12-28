using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(category => category.CategoryId);
        builder.Property(category => category.CategoryId).ValueGeneratedNever();
        builder.Property(category => category.Name).HasMaxLength(Category.NameMaxLength);
        builder.HasIndex(category => new { category.UserId, category.Name }).IsUnique().HasFilter(null);
        builder.HasOne<User>().WithMany().HasForeignKey(category => category.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(category => category.DomainEvents);
        builder.Ignore(category => category.IsShared);

        var createdAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        string[] names = ["Education", "Entertainment", "Food", "Health", "Housing", "Other", "Transport"];

        builder.HasData(names.Select((name, index) => new
        {
            CategoryId = new Guid($"a0000000-0000-0000-0000-{index + 1:D12}"),
            Name = name,
            CreatedAt = createdAt
        }));
    }
}
