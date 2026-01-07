namespace GateEngine.Domain.Entities.AccessLogs;
public class AccessLog
{
    public string AccessLog_Id { get; set; } = default!;
    public string GateId { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public AccessMethod AccessLog_Method { get; set; }
    public DateTime AccessLog_TimeStamp { get; set; }
}

public enum AccessMethod
{
    QR = 1,
    Face = 2,
    MIFARE = 3,
    MagneticCard = 4
}