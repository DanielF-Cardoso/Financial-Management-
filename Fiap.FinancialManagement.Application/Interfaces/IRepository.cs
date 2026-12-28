namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IRepository<in T> where T : class
{
    void Add(T entity);
    void Remove(T entity);
}
