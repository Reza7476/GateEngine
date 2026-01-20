using GateEngine.Share.Interfaces;

namespace GateEngine.Infrastructure.Services;
public class DateTimeAppService : IDateTimeService
{
    public DateTime Now => DateTime.UtcNow;
}
