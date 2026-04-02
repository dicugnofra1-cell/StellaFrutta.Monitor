namespace StellaFrutta.Monitor.Domain.Entities;

public class LogMessage
{
    public int Id { get; set; }

    public string? Caa { get; set; }

    public string? CorrelationId { get; set; }

    public string? TimeStamp { get; set; }

    public int LogLevelId { get; set; }

    public int EventId { get; set; }

    public string? Category { get; set; }

    public string? Message { get; set; }

    public string? StackTrace { get; set; }

    public string? Parameters { get; set; }

    public string? UserName { get; set; }

    public string? MethodName { get; set; }

    public string? HostName { get; set; }

    public string? ServerIpAddress { get; set; }

    public string? Metadata { get; set; }
}
