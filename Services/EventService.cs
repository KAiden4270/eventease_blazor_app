using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<EventModel> _events;

    public EventService()
    {
        _events = SeedEvents();
    }

    public List<EventModel> GetAllEvents() => _events.Where(e => e.IsActive).ToList();

    public EventModel? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public List<EventModel> GetEventsByCategory(string category) =>
        _events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase) && e.IsActive).ToList();

    public List<EventModel> SearchEvents(string query) =>
        _events.Where(e => e.IsActive &&
            (e.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             e.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             e.Location.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();

    public List<string> GetCategories() =>
        _events.Select(e => e.Category).Distinct().OrderBy(c => c).ToList();

    public void IncrementRegistration(int eventId)
    {
        var ev = _events.FirstOrDefault(e => e.Id == eventId);
        if (ev != null && !ev.IsFull)
            ev.RegisteredCount++;
    }

    public void DecrementRegistration(int eventId)
    {
        var ev = _events.FirstOrDefault(e => e.Id == eventId);
        if (ev != null && ev.RegisteredCount > 0)
            ev.RegisteredCount--;
    }

    private static List<EventModel> SeedEvents() => new()
    {
        new EventModel
        {
            Id = 1,
            Title = "Tech Summit 2026",
            Description = "Join industry leaders and innovators for a full day of keynotes, workshops, and networking sessions covering the latest in AI, cloud computing, and software engineering.",
            Date = DateTime.Now.AddDays(14),
            Location = "Istanbul Convention Center, Levent",
            Capacity = 500,
            RegisteredCount = 312,
            Category = "Technology",
            ImageUrl = "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=600&q=80",
            OrganizerName = "TechCommunity TR",
            TicketPrice = 0,
            IsActive = true
        },
        new EventModel
        {
            Id = 2,
            Title = "Blazor & .NET Developer Day",
            Description = "An intensive workshop designed for .NET developers to explore the power of Blazor, Minimal APIs, and modern C# patterns. Hands-on labs included.",
            Date = DateTime.Now.AddDays(7),
            Location = "Ankara Teknokent, Hall B",
            Capacity = 150,
            RegisteredCount = 148,
            Category = "Workshop",
            ImageUrl = "https://images.unsplash.com/photo-1517180102446-f3ece451e9d8?w=600&q=80",
            OrganizerName = "DotNet Türkiye",
            TicketPrice = 49.99m,
            IsActive = true
        },
        new EventModel
        {
            Id = 3,
            Title = "UX Design Conference",
            Description = "Explore the intersection of design and technology. Hear from top designers, participate in live design sprints, and learn the latest UX research methodologies.",
            Date = DateTime.Now.AddDays(21),
            Location = "İzmir Kültür Merkezi",
            Capacity = 300,
            RegisteredCount = 87,
            Category = "Design",
            ImageUrl = "https://images.unsplash.com/photo-1561070791-2526d30994b5?w=600&q=80",
            OrganizerName = "UX Guild",
            TicketPrice = 75m,
            IsActive = true
        },
        new EventModel
        {
            Id = 4,
            Title = "Startup Pitch Night",
            Description = "Twenty promising startups pitch their ideas to a panel of investors and entrepreneurs. Network with founders and discover the next big thing before it launches.",
            Date = DateTime.Now.AddDays(5),
            Location = "Kolektif House, Maslak",
            Capacity = 200,
            RegisteredCount = 165,
            Category = "Business",
            ImageUrl = "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=600&q=80",
            OrganizerName = "StartupIstanbul",
            TicketPrice = 25m,
            IsActive = true
        },
        new EventModel
        {
            Id = 5,
            Title = "AI & Machine Learning Bootcamp",
            Description = "A three-day intensive bootcamp covering machine learning fundamentals, deep learning with PyTorch, and practical AI application development.",
            Date = DateTime.Now.AddDays(30),
            Location = "Online / Zoom",
            Capacity = 1000,
            RegisteredCount = 423,
            Category = "Technology",
            ImageUrl = "https://images.unsplash.com/photo-1677442135703-1787eea5ce01?w=600&q=80",
            OrganizerName = "AI Academy TR",
            TicketPrice = 199m,
            IsActive = true
        },
        new EventModel
        {
            Id = 6,
            Title = "Community Hackathon: Green Future",
            Description = "Build innovative solutions for climate and sustainability challenges in 48 hours. Teams of 2–5 people. Prizes for top 3 teams including mentorship and seed funding.",
            Date = DateTime.Now.AddDays(18),
            Location = "ODTÜ Teknokent, Ankara",
            Capacity = 250,
            RegisteredCount = 210,
            Category = "Hackathon",
            ImageUrl = "https://images.unsplash.com/photo-1552664730-d307ca884978?w=600&q=80",
            OrganizerName = "GreenCode Initiative",
            TicketPrice = 0,
            IsActive = true
        }
    };
}
