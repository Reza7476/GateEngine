namespace GateEngine.Application.Entities.ErrorLogs.Contracts.Dtos;
public class AddErrorLogDto
{
    public string? ErrorLog_Message { get; set; }
    public string? ErrorLog_StackTrace { get; set; }
    public string? ErrorLog_Path { get; set; }
    public int ErrorLog_StatusCode { get; set; }
    public DateTime ErrorLog_CreatedAt { get; set; }
}
