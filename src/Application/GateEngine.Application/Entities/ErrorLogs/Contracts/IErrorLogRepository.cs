using GateEngine.Domain.Entities.ErrorLogs;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.ErrorLogs.Contracts;
public interface IErrorLogRepository : IRepository
{
    Task AddAsync(ErrorLog errorLog);
}
