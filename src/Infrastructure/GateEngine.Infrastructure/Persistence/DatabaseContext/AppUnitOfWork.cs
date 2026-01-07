using GateEngine.Share.Interfaces;

namespace GateEngine.Infrastructure.Persistence.DatabaseContext;
public class AppUnitOfWork : IUnitOfWork
{

    private readonly AppDbContext _context;

    public AppUnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task Begin()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task Commit()
    {
        await _context.Database.CommitTransactionAsync();
        await _context.SaveChangesAsync();
    }

    public async Task Complete()
    {
        await _context.SaveChangesAsync();
    }

    public async Task RoleBack()
    {
        await _context.Database.RollbackTransactionAsync();
    }
}
