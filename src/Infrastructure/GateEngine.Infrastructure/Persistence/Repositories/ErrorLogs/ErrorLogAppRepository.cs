using GateEngine.Application.Entities.ErrorLogs.Contracts;
using GateEngine.Domain.Entities.ErrorLogs;
using GateEngine.Infrastructure.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace GateEngine.Infrastructure.Persistence.Repositories.ErrorLogs;
public class ErrorLogAppRepository : IErrorLogRepository
{

    private readonly DbSet<ErrorLog> _errorLogs;

    public ErrorLogAppRepository(AppDbContext context)
    {
        _errorLogs=context.Set<ErrorLog>();
    }

    public async Task AddAsync(ErrorLog errorLog)
    {
        await _errorLogs.AddAsync(errorLog);    
    }
}
