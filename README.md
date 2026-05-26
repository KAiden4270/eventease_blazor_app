# EventEase 🎯

A modern, full-featured **event management application** built with **Blazor Server** and **.NET 8**. EventEase allows users to browse events, register for them, and track attendance — all in a responsive, interactive single-page application.

---

## Features

| Feature | Details |
|---|---|
| **Event Listing** | Browse all events with search, category filter, and sort |
| **Event Details** | Rich detail page with capacity bar, organizer info, and share link |
| **Registration Form** | Validated form with EditForm, DataAnnotations, and success confirmation |
| **Attendance Tracker** | Real-time check-in management with stats and progress visualization |
| **State Management** | Per-connection user session via `StateContainer` (Scoped DI) |
| **Reusable EventCard** | Parameterized component with two-way binding and hover animations |
| **Responsive Design** | Mobile-first CSS with Bootstrap grid + custom CSS variables |
| **Dark Mode** | Toggle persisted in session state, applied via CSS class |
| **Navigation** | Fixed top navbar with active route highlighting and auth state |
| **404 / Error Handling** | Custom NotFound in Routes.razor, Error.razor with trace ID |
| **JS Enhancements** | Smooth scroll, scroll-to-top button, toast notifications, modal helpers |

---

## Project Structure

```
EventEase/
├── Components/
│   ├── App.razor                  # Root HTML shell with font + JS imports
│   ├── Routes.razor               # Router with NotFound handler
│   ├── _Imports.razor             # Global using directives
│   ├── Layout/
│   │   ├── MainLayout.razor       # Dark mode wrapper + footer
│   │   └── NavMenu.razor          # Fixed navbar with auth state
│   ├── Pages/
│   │   ├── Home.razor             # Hero, featured events, categories
│   │   ├── Events.razor           # Filterable event listing
│   │   ├── EventDetails.razor     # Single event detail view
│   │   ├── Registration.razor     # EditForm registration with validation
│   │   ├── Attendance.razor       # Check-in management
│   │   └── Error.razor            # Unhandled error page
│   └── Shared/
│       ├── EventCard.razor        # Reusable event card component
│       ├── LoadingSpinner.razor   # Loading overlay
│       └── ToastNotification.razor# In-app toast system
├── Models/
│   ├── EventModel.cs              # Event entity with computed properties
│   ├── RegistrationModel.cs       # Form model with DataAnnotations
│   ├── Attendee.cs                # Check-in entity
│   └── UserSession.cs             # Session state model
├── Services/
│   ├── EventService.cs            # Event catalog with seed data (Singleton)
│   ├── RegistrationService.cs     # Registration + check-in logic (Singleton)
│   └── StateContainer.cs          # User session state (Scoped)
├── wwwroot/
│   ├── app.css                    # All custom styles + responsive design
│   ├── eventease.js               # JS enhancements (toast, scroll, modal)
│   └── bootstrap/                 # Bootstrap 5 CSS
├── Program.cs                     # Service registration + app pipeline
└── EventEase.csproj               # .NET 8 project file
```

---

## Routing

| Route | Component | Description |
|---|---|---|
| `/` | `Home.razor` | Landing page with hero and featured events |
| `/events` | `Events.razor` | Full event list; supports `?category=` query |
| `/events/{id:int}` | `EventDetails.razor` | Event detail; `id` must be a valid integer |
| `/registration` | `Registration.razor` | Register form; supports `?eventId=` pre-fill |
| `/attendance` | `Attendance.razor` | Check-in tracker; supports `?eventId=` pre-select |
| `/Error` | `Error.razor` | Unhandled exception fallback |
| `*` (NotFound) | Routes.razor | Inline 404 with layout |

Route parameters use typed constraints (`{Id:int}`) so non-numeric URLs automatically resolve to 404.

---

## Event Card Component

`EventCard.razor` is a self-contained reusable component:

```razor
<EventCard Event="myEvent"
           ShowRegisterButton="true"
           IsHighlighted="false"
           RegisterClicked="HandleRegister" />
```

**Parameters:**

| Parameter | Type | Default | Description |
|---|---|---|---|
| `Event` | `EventModel` | required | The event to display |
| `ShowRegisterButton` | `bool` | `true` | Show or hide the register button |
| `IsHighlighted` | `bool` | `false` | Adds a primary border highlight |
| `RegisterClicked` | `EventCallback<EventModel>` | — | Two-way callback when register is clicked |

The card reads `StateContainer` to show a "✓ Registered" state when the current user has already registered for the event.

---

## Registration & Validation

The registration form uses Blazor's `EditForm` with `DataAnnotationsValidator`:

```csharp
[Required] public string FullName { get; set; }
[Required, EmailAddress] public string Email { get; set; }
[Required, Phone, RegularExpression(...)] public string Phone { get; set; }
[Range(1, int.MaxValue)] public int SelectedEventId { get; set; }
```

Validation is enforced client-side on submit and displays field-level `ValidationMessage` plus a `ValidationSummary`. On success, a confirmation card shows the generated confirmation code.

---

## Attendance Tracking

The `Attendance.razor` page provides:

- **Event selector** dropdown to choose which event to manage
- **Stats dashboard** with total registered, checked-in count, pending arrivals, and check-in rate percentage
- **Animated progress bar** showing real-time check-in progress
- **Attendee list** with Check In / Undo per attendee and a bulk "Check In All" action
- **Filter tabs** to view All / Checked In / Pending attendees
- **Search** by name, email, or confirmation code

The page subscribes to `RegistrationService.OnChange` and uses `InvokeAsync(StateHasChanged)` for thread-safe real-time updates.

---

## State Management

`StateContainer` is registered as **Scoped** (per Blazor Server circuit/connection):

```csharp
builder.Services.AddScoped<StateContainer>();
```

It stores:
- Current user name and email
- List of registered event IDs
- Dark mode preference
- Session start time

Components subscribe with `State.OnStateChanged += OnStateChanged` and implement `IDisposable` to unsubscribe cleanly.

---

## Responsive Design

The UI uses a custom CSS design system with CSS variables for theming:

- **Breakpoints:** 480px, 768px, 1024px
- **Grid:** CSS Grid with `auto-fill, minmax(320px, 1fr)` for event cards
- **Dark Mode:** CSS class `.dark-mode` on `.page-wrapper` overrides all variables
- **Typography:** Inter font (Google Fonts) across all weights
- **Animations:** Card hover lift, floating hero cards, spinner, toast slide-in

---

## Performance Optimizations

| Technique | Implementation |
|---|---|
| Scoped vs. Singleton services | `EventService`/`RegistrationService` are Singletons; `StateContainer` is Scoped |
| Property-based reactive search | `_searchQuery` setter calls `ApplyFilters()` directly — no double-render |
| `@key` directive | Used on all list items for efficient DOM diffing |
| Lazy image loading | `loading="lazy"` on all `<img>` tags |
| `IDisposable` pattern | All event subscriptions properly unsubscribed on component dispose |
| `InvokeAsync(StateHasChanged)` | Marshals cross-thread state updates safely on Blazor Server |

---

## How to Run

**Prerequisites:** .NET 8 SDK ([download](https://dotnet.microsoft.com/download/dotnet/8.0))

```bash
git clone https://github.com/your-username/eventease-blazor-app.git
cd eventease-blazor-app

dotnet restore
dotnet run
```

Then open [https://localhost:5001](https://localhost:5001) in your browser.

**Hot Reload (development):**
```bash
dotnet watch
```

---

## GitHub Copilot Usage

GitHub Copilot was used throughout development to:

- Generate Blazor component templates and parameter declarations
- Suggest `DataAnnotationsValidator` usage and field-level `ValidationMessage`
- Recommend the `IDisposable` + `InvokeAsync` pattern for Blazor Server state subscriptions
- Identify the `Registration` model/page naming conflict and suggest `RegistrationModel` rename
- Fix Razor compile errors (duplicate `oninput`, complex attribute expressions)
- Design the `StateContainer` service with proper scoped DI lifetime
- Generate the `AttendanceStats` record with computed `CheckInRate`
- Suggest `@key` directives and property-based search for render optimization

See [COPILOT_DEVELOPMENT_SUMMARY.md](./COPILOT_DEVELOPMENT_SUMMARY.md) for a detailed breakdown.

---

## Tech Stack

- **.NET 8** — Runtime and SDK
- **Blazor Server** — Interactive UI with server-side rendering
- **Bootstrap 5** — Layout grid and utility classes
- **Inter** — Typography (Google Fonts)
- **C# 12** — Models, services, and component code-behind
- **DataAnnotations** — Declarative form validation

---

## License

MIT License — free for personal and educational use.
