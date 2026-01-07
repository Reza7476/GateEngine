using GateEngine.Application.Entities.ErrorLogs.Contracts.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.ErrorLogs.Contracts;
public interface IErrorLogService : IService
{
    Task Add(AddErrorLogDto Dto);
}
