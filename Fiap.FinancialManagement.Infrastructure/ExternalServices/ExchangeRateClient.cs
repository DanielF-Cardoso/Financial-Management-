using System.Net;
using System.Net.Http.Json;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Polly;

namespace Fiap.FinancialManagement.Infrastructure.ExternalServices;

public class ExchangeRateClient : IExchangeRateClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExchangeRateClient> _logger;

    public ExchangeRateClient(HttpClient httpClient, ILogger<ExchangeRateClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<decimal> GetRateAsync(string fromCurrency, string toCurrency, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(
                $"latest?base={fromCurrency}&symbols={toCurrency}", cancellationToken);

            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity)
            {
                throw new NotFoundException($"Exchange rate for {toCurrency} not found.");
            }

            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<ExchangeRateResponse>(cancellationToken);

            if (body?.Rates is null || !body.Rates.TryGetValue(toCurrency, out var rate))
            {
                throw new NotFoundException($"Exchange rate for {toCurrency} not found.");
            }

            return rate;
        }
        catch (Exception exception) when (exception is HttpRequestException or ExecutionRejectedException)
        {
            _logger.LogError(exception, "Exchange rate service failed");
            throw new ExternalServiceException("Exchange rate service is unavailable.");
        }
    }

    private record ExchangeRateResponse(Dictionary<string, decimal> Rates);
}
