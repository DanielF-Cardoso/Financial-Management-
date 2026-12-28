using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(FinancialDbContext context) : base(context)
    {
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return Context.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    public async Task<IReadOnlyCollection<User>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Users.AsNoTracking().OrderBy(user => user.Name).ToListAsync(cancellationToken);
    }
}
