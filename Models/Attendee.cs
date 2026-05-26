namespace EventEase.Models;

public class Attendee
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int RegistrationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool CheckedIn { get; set; } = false;
    public DateTime? CheckInTime { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
    public string ConfirmationCode { get; set; } = string.Empty;
}
