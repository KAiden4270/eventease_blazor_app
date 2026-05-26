namespace EventEase.Models;

public class UserSession
{
    public string SessionId { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsAuthenticated { get; set; } = false;
    public List<int> RegisteredEventIds { get; set; } = new();
    public DateTime SessionStarted { get; set; } = DateTime.Now;
    public bool IsDarkMode { get; set; } = false;
}
