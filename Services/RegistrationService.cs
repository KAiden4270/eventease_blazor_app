using EventEase.Models;

namespace EventEase.Services;

public class RegistrationService
{
    private readonly List<RegistrationModel> _registrations = new();
    private readonly List<Attendee> _attendees = new();
    private int _nextRegId = 1;
    private int _nextAttendeeId = 1;

    public event Action? OnChange;

    public IReadOnlyList<RegistrationModel> GetAllRegistrations() => _registrations.AsReadOnly();

    public IReadOnlyList<RegistrationModel> GetRegistrationsByEvent(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).ToList().AsReadOnly();

    public RegistrationModel? GetRegistrationByEmail(int eventId, string email) =>
        _registrations.FirstOrDefault(r => r.EventId == eventId &&
            r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public bool IsAlreadyRegistered(int eventId, string email) =>
        _registrations.Any(r => r.EventId == eventId &&
            r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public (bool Success, string Message, RegistrationModel? Registration) Register(RegistrationModel registration)
    {
        if (IsAlreadyRegistered(registration.SelectedEventId, registration.Email))
            return (false, "This email is already registered for this event.", null);

        registration.Id = _nextRegId++;
        registration.EventId = registration.SelectedEventId;
        registration.RegisteredAt = DateTime.Now;
        registration.ConfirmationCode = GenerateConfirmationCode();
        registration.IsConfirmed = true;

        _registrations.Add(registration);

        var attendee = new Attendee
        {
            Id = _nextAttendeeId++,
            EventId = registration.SelectedEventId,
            RegistrationId = registration.Id,
            FullName = registration.FullName,
            Email = registration.Email,
            CheckedIn = false,
            RegisteredAt = registration.RegisteredAt,
            ConfirmationCode = registration.ConfirmationCode
        };
        _attendees.Add(attendee);

        OnChange?.Invoke();
        return (true, $"Registration successful! Your confirmation code is {registration.ConfirmationCode}.", registration);
    }

    public IReadOnlyList<Attendee> GetAttendeesByEvent(int eventId) =>
        _attendees.Where(a => a.EventId == eventId).ToList().AsReadOnly();

    public bool CheckIn(int attendeeId)
    {
        var attendee = _attendees.FirstOrDefault(a => a.Id == attendeeId);
        if (attendee == null || attendee.CheckedIn) return false;

        attendee.CheckedIn = true;
        attendee.CheckInTime = DateTime.Now;
        OnChange?.Invoke();
        return true;
    }

    public bool UndoCheckIn(int attendeeId)
    {
        var attendee = _attendees.FirstOrDefault(a => a.Id == attendeeId);
        if (attendee == null || !attendee.CheckedIn) return false;

        attendee.CheckedIn = false;
        attendee.CheckInTime = null;
        OnChange?.Invoke();
        return true;
    }

    public AttendanceStats GetAttendanceStats(int eventId)
    {
        var attendees = _attendees.Where(a => a.EventId == eventId).ToList();
        return new AttendanceStats
        {
            TotalRegistered = attendees.Count,
            CheckedIn = attendees.Count(a => a.CheckedIn),
            NotYetArrived = attendees.Count(a => !a.CheckedIn)
        };
    }

    private static string GenerateConfirmationCode() =>
        $"EE-{DateTime.Now:yyMMdd}-{Random.Shared.Next(1000, 9999)}";
}

public record AttendanceStats(int TotalRegistered = 0, int CheckedIn = 0, int NotYetArrived = 0)
{
    public AttendanceStats() : this(0, 0, 0) { }

    public double CheckInRate => TotalRegistered > 0 ? (double)CheckedIn / TotalRegistered * 100 : 0;
}
