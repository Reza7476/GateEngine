using GateEngine.Share.Interfaces;

namespace GateEngine.Infrastructure.Persistence.Services;
public class DateTimeAppService : IDateTimeService
{
    public DateTime Now => DateTime.UtcNow;
}
