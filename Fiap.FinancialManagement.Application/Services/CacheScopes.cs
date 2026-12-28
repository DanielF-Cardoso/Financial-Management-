namespace Fiap.FinancialManagement.Application.Services;

public static class CacheScopes
{
    public const string SharedCategories = "categories:shared";
    public const string ExchangeRates = "exchangerates";

    public static string Categories(Guid userId)
    {
        return $"categories:{userId}";
    }

    public static string Reports(Guid userId)
    {
        return $"reports:{userId}";
    }
}
