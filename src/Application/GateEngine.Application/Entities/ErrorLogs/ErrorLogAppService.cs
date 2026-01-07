using GateEngine.Application.Entities.ErrorLogs.Contracts;
using GateEngine.Application.Entities.ErrorLogs.Contracts.Dtos;
using GateEngine.Domain.Entities.ErrorLogs;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.Entities.ErrorLogs;
public class ErrorLogAppService : IErrorLogService
{

    private readonly IErrorLogRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public ErrorLogAppService(
        IErrorLogRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Add(AddErrorLogDto dto)
    {
        var errorLog = new ErrorLog()
        {
            ErrorLog_Id = Guid.NewGuid().ToString(),
            ErrorLog_CreatedAt = DateTime.UtcNow,
            ErrorLog_Message = dto.ErrorLog_Message,
            ErrorLog_Path = dto.ErrorLog_Path,
            ErrorLog_StackTrace = dto.ErrorLog_StackTrace,
            ErrorLog_StatusCode = dto.ErrorLog_StatusCode,
        };
        try
        {

            await _repository.AddAsync(errorLog);
            await _unitOfWork.Complete();
        }
        catch (Exception ex)
        {

            throw;
        }
    }
}
