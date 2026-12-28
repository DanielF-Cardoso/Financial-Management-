using Fiap.FinancialManagement.Domain.Common;
using Fiap.FinancialManagement.Domain.Enums;

namespace Fiap.FinancialManagement.Domain.Entities;

public class User : AggregateRoot
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 200;

    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected User()
    {
    }

    public User(string name, string email, UserRole role = UserRole.User)
    {
        UserId = Guid.NewGuid();
        Name = Guard.Required(name, nameof(Name), NameMaxLength);
        Email = NormalizeEmail(Guard.Required(email, nameof(Email), EmailMaxLength));
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = Guard.Required(passwordHash, nameof(PasswordHash), 500);
    }

    public static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
