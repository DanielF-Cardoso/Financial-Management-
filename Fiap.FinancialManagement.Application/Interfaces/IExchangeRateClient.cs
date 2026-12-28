namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IExchangeRateClient
{
    Task<decimal> GetRateAsync(string fromCurrency, string toCurrency, CancellationToken cancellationToken = default);
}
