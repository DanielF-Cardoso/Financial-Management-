namespace Fiap.FinancialManagement.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public const int SecretKeyMinLength = 32;

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;
    public int ExpirationMinutes { get; init; } = 60;
}
