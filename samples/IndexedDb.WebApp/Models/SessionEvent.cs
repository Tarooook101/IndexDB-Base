namespace IndexedDb.WebApp.Models;

public sealed class SessionEvent
{
    public int? Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
