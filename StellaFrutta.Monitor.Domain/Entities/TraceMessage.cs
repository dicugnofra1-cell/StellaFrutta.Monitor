namespace StellaFrutta.Monitor.Domain.Entities;

public class TraceMessage
{
    public int Id { get; set; }

    public int LogLevelId { get; set; }

    public string? RequestHeaders { get; set; }

    public string? RequestQueryString { get; set; }

    public string? RequestBody { get; set; }

    public string? Method { get; set; }

    public string? Host { get; set; }

    public string? Path { get; set; }

    public string? Scheme { get; set; }

    public string? ResponseStatusCode { get; set; }

    public string? ResponseHeaders { get; set; }

    public string? ResponseBody { get; set; }

    public string? Caa { get; set; }

    public string? CorrelationId { get; set; }

    public string? TimeStamp { get; set; }

    public int? ElapsedMS { get; set; }

    public string? Metadata { get; set; }
}
