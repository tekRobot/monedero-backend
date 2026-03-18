using TarjetCashBack.Domain.Interfaces;
using TarjetCashBack.Infrastructure.Persistence;

namespace TarjetCashBack.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public void Dispose() =>
        _context.Dispose();
}
