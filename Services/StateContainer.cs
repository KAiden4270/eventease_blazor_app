using EventEase.Models;

namespace EventEase.Services;

public class StateContainer
{
    private UserSession _currentSession = new();

    public UserSession CurrentSession => _currentSession;

    public bool IsLoggedIn => _currentSession.IsAuthenticated;

    public event Action? OnStateChanged;

    public void SetUser(string name, string email)
    {
        _currentSession.Name = name;
        _currentSession.Email = email;
        _currentSession.IsAuthenticated = true;
        NotifyStateChanged();
    }

    public void Logout()
    {
        _currentSession = new UserSession();
        NotifyStateChanged();
    }

    public void AddRegisteredEvent(int eventId)
    {
        if (!_currentSession.RegisteredEventIds.Contains(eventId))
        {
            _currentSession.RegisteredEventIds.Add(eventId);
            NotifyStateChanged();
        }
    }

    public void RemoveRegisteredEvent(int eventId)
    {
        _currentSession.RegisteredEventIds.Remove(eventId);
        NotifyStateChanged();
    }

    public bool HasRegisteredForEvent(int eventId) =>
        _currentSession.RegisteredEventIds.Contains(eventId);

    public void ToggleDarkMode()
    {
        _currentSession.IsDarkMode = !_currentSession.IsDarkMode;
        NotifyStateChanged();
    }

    public void SetDarkMode(bool isDark)
    {
        _currentSession.IsDarkMode = isDark;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnStateChanged?.Invoke();
}
