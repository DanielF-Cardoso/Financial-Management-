using Fiap.FinancialManagement.Domain.Common;

namespace Fiap.FinancialManagement.Domain.Entities;

public class Category : AggregateRoot
{
    public const int NameMaxLength = 60;

    public Guid CategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid? UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool IsShared => UserId is null;

    protected Category()
    {
    }

    public Category(string name, Guid? userId = null)
    {
        CategoryId = Guid.NewGuid();
        Name = Guard.Required(name, nameof(Name), NameMaxLength);
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }

    public void Rename(string name)
    {
        Name = Guard.Required(name, nameof(Name), NameMaxLength);
    }
}
