namespace GateEngine.Domain.Entities.ErrorLogs;
public class ErrorLog
{
    public string ErrorLog_Id { get; set; } = default!;

    public string? ErrorLog_Message { get; set; }
    public string? ErrorLog_StackTrace { get; set; }
    public string? ErrorLog_Path { get; set; }
    public int ErrorLog_StatusCode { get; set; }
    public DateTime ErrorLog_CreatedAt { get; set; }
}
