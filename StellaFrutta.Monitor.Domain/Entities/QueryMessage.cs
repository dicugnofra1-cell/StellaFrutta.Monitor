namespace StellaFrutta.Monitor.Domain.Entities;

public class QueryMessage
{
    public int Id { get; set; }

    public int LogLevelId { get; set; }

    public string? CommandType { get; set; }

    public int? CommandTimeout { get; set; }

    public string? CommandText { get; set; }

    public string? StackTrace { get; set; }

    public string? Caa { get; set; }

    public string? CorrelationId { get; set; }

    public string? TimeStamp { get; set; }

    public int ElapsedMS { get; set; }

    public string? UserName { get; set; }

    public string? Parameters { get; set; }

    public string? Metadata { get; set; }
}
