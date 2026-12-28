namespace Fiap.FinancialManagement.Application.Interfaces;

public interface ICacheService
{
    Task<T> GetOrCreateAsync<T>(string scope, string key, Func<Task<T>> factory);
    void Invalidate(string scope);
}
