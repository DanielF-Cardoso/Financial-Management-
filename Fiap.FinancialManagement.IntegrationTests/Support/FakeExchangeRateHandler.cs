using System.Net;
using System.Net.Http.Json;

namespace Fiap.FinancialManagement.IntegrationTests.Support;

public class FakeExchangeRateHandler : HttpMessageHandler
{
    private readonly int _failures;

    public int Calls { get; private set; }

    public FakeExchangeRateHandler(int failures)
    {
        _failures = failures;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Calls++;

        var response = Calls <= _failures
            ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { rates = new Dictionary<string, decimal> { ["USD"] = 0.2m } })
            };

        return Task.FromResult(response);
    }
}
