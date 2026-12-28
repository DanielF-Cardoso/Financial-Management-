using Fiap.FinancialManagement.Application.Interfaces;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public abstract class Repository<T> : IRepository<T> where T : class
{
    protected FinancialDbContext Context { get; }

    protected Repository(FinancialDbContext context)
    {
        Context = context;
    }

    public void Add(T entity)
    {
        Context.Set<T>().Add(entity);
    }

    public void Remove(T entity)
    {
        Context.Set<T>().Remove(entity);
    }
}
