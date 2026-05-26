namespace EventEase.Models;

public class EventModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int RegisteredCount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string OrganizerName { get; set; } = string.Empty;
    public decimal TicketPrice { get; set; }

    public int AvailableSpots => Capacity - RegisteredCount;
    public bool IsFull => RegisteredCount >= Capacity;
    public double OccupancyPercentage => Capacity > 0 ? (double)RegisteredCount / Capacity * 100 : 0;
}
