# EventEase - Activity 1: Project Setup & Component Creation

## 📌 Scenario Review - Project Objectives ✅

**Company:** EventEase - Corporate and Social Event Management  
**Goal:** Build a modern, responsive web application for event browsing, details viewing, and registration

### Tasks Completed

## ✅ Task 1: Event Card Component

### Component File: `Components/EventCard.razor`

**Features Implemented:**
- ✅ Displays event name with gradient header
- ✅ Shows date in formatted MM DD, YYYY - HH:MM AM/PM format
- ✅ Displays event location with icon
- ✅ Shows event description
- ✅ Capacity management with visual progress bar
- ✅ Availability status badge (Available/Limited Seats/Sold Out)
- ✅ Interactive buttons (View Details, Register)
- ✅ Hover effects and smooth animations

**Data Binding Features:**
- Two-way data binding for event properties
- Calculated properties (AvailableSeats, GetCapacityPercentage)
- Component parameters with callbacks
- Event callbacks for parent communication

**Styling:**
- Beautiful gradient design (Purple → Pink)
- Card layout with shadow effects
- Responsive progress bar
- Button hover effects
- Mobile-friendly design

**Code Structure:**
```csharp
[Parameter]
public Event? Event { get; set; }

[Parameter]
public EventCallback<int> OnViewDetails { get; set; }

[Parameter]
public EventCallback<int> OnRegister { get; set; }
```

---

## ✅ Task 2: Basic Routing Configuration

### Routing Setup: `App.razor`

**Routes Configured:**
```
/ (Home)           → Redirects to /events
/events            → EventList component (Browse all events)
/event-details/{id} → EventDetails component (View specific event)
/register/{id}     → Registration component (Event registration)
```

### Navigation Flow:
```
Home (/)
    ↓
Browse Events (/events)
    ├→ Event Details (/event-details/{id})
    │   └→ Register (/register/{id})
    └→ Register (/register/{id}) directly
```

### Route Constraints:
- Event ID must be an integer: `{EventId:int}`
- Router component handles not-found pages
- Focus management on navigation

---

## 📄 Pages Created

### 1. **EventList.razor** (`/events`)
- Displays all events in a responsive grid
- Grid layout: auto-fill with 350px minimum width
- Uses EventCard component for each event
- Callback handlers for navigation
- Loading and empty state handling

### 2. **EventDetails.razor** (`/event-details/{EventId:int}`)
- Shows comprehensive event information
- Large display with gradient header
- Capacity visualization with progress bar
- Registration box with status handling
- Event statistics sidebar
- Back navigation button
- Sidebar registration widget

### 3. **Registration.razor** (`/register/{EventId:int}`)
- Complete registration form with fields:
  - First Name (required)
  - Email Address (required with validation)
  - Phone Number (optional)
  - Company (optional)
  - Newsletter subscription checkbox
- Form validation
- Success/error messages
- Redirect to events list after registration
- Sold-out handling

---

## 🏗️ Data & Services

### Models: `Models/Event.cs`

```csharp
public class Event
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; }
    public string Description { get; set; }
    public int Capacity { get; set; }
    public int RegisteredAttendees { get; set; }
    public int AvailableSeats { get; } // Calculated property
}
```

### Service: `Services/EventService.cs`

**Methods:**
- `GetAllEvents()` - Returns list of all events
- `GetEventById(int id)` - Returns specific event or null

**Mock Data Included:**
1. Annual Tech Conference 2025 (500 capacity, 350 registered)
2. Web Development Workshop (50 capacity, 45 registered)
3. Networking Brunch (100 capacity, 75 registered)
4. Cloud Computing Masterclass (150 capacity, 120 registered)

---

## 🎨 Layout & Styling

### Layout: `MainLayout.razor`

**Components:**
- Navigation bar with brand and links
- Main content area
- Footer with copyright

**Features:**
- Responsive navigation
- Gradient background
- Consistent branding
- Global styling with CSS reset

### Styles Applied:
- Gradient backgrounds throughout
- Card-based layout design
- Smooth transitions (0.3s ease)
- Box shadows for depth
- Color-coded badges and buttons
- Mobile-responsive grid systems

---

## 📋 Project File Structure

```
EventEase/
├── Components/
│   └── EventCard.razor              ← Main reusable component
├── Pages/
│   ├── EventList.razor              ← Browse events
│   ├── EventDetails.razor           ← View event details
│   └── Registration.razor           ← Register for events
├── Models/
│   └── Event.cs                     ← Data model
├── Services/
│   └── EventService.cs              ← Business logic
├── wwwroot/
│   ├── index.html                   ← Entry point
│   └── css/
│       └── app.css                  ← Global styles
├── App.razor                        ← Router configuration
├── MainLayout.razor                 ← Layout template
├── _Imports.razor                   ← Common imports
├── Program.cs                       ← Application entry
├── EventEase.csproj                 ← Project file
├── appsettings.json                 ← Configuration
├── README.md                        ← Documentation
└── .gitignore                       ← Git ignore rules
```

---

## 🔧 Configuration Files

### `Program.cs`
```csharp
// Configures:
// - RootComponents (App and HeadOutlet)
// - HttpClient service
// - EventService dependency injection
```

### `_Imports.razor`
```razor
// Imports all namespaces globally:
// - Microsoft.AspNetCore.Components.*
// - EventEase.* (Models, Services, Components)
```

### `EventEase.csproj`
```xml
<!-- Project configuration:
     - Target: .NET 8.0
     - Nullable: enabled
     - SDK: Blazor WebAssembly
     - Dependencies: ASP.NET Core Components
-->
```

---

## 🎯 Key Learning Outcomes

### Component Development
✅ Created reusable EventCard component  
✅ Implemented component parameters  
✅ Used EventCallback for parent-child communication  
✅ Applied scoped styling with `<style>` blocks  

### Data Binding
✅ Two-way data binding (@bind)  
✅ One-way data binding with parameters  
✅ Calculated properties  
✅ Dynamic HTML rendering (@foreach, @if)  

### Routing
✅ Configured Router component  
✅ Multiple page routes  
✅ Route parameters with constraints  
✅ NavigationManager for programmatic navigation  

### Service Architecture
✅ Created service layer for data access  
✅ Dependency injection in Program.cs  
✅ Mock data simulation  
✅ Separation of concerns  

### UI/UX Design
✅ Responsive grid layout  
✅ Gradient-based theme  
✅ Interactive animations  
✅ Status badges and indicators  
✅ Form validation  
✅ Error/success messaging  

---

## 🚀 How to Run

1. **Build the project:**
   ```bash
   dotnet build
   ```

2. **Run with watch mode:**
   ```bash
   dotnet watch run
   ```

3. **Access the application:**
   - Open browser to: `http://localhost:5000` or `https://localhost:5001`
   - Navigate through Events → Details → Registration

4. **Explore features:**
   - Click "View Details" to see event details
   - Click "Register" to open registration form
   - Use back buttons to navigate
   - Try resizing window to see responsive design

---

## 💾 Saving Your Work

✅ **All code saved to:** `d:\Desarrollos\BlazorCourse\EventEase`

**Files included:**
- ✅ Component code (Razor files)
- ✅ Service and model classes
- ✅ Configuration files
- ✅ HTML and CSS
- ✅ Project file with dependencies
- ✅ Documentation (README.md)

---

## 📝 Next Steps: Activity 2 Preparation

Your codebase is ready for Activity 2 where you will:
- ✏️ Debug the application
- 🔍 Identify and fix issues
- 🎯 Optimize performance
- 📊 Add data persistence
- 🔐 Enhance validation

---

## 📚 Code Examples Reference

### Using EventCard
```html
<EventCard 
    Event="@eventItem" 
    OnViewDetails="@HandleViewDetails"
    OnRegister="@HandleRegister" />
```

### Event Binding
```html
<h2>@CurrentEvent.Name</h2>
<p>@CurrentEvent.Date.ToString("MMMM dd, yyyy")</p>
<p>Capacity: @CurrentEvent.RegisteredAttendees/@CurrentEvent.Capacity</p>
```

### Navigation
```csharp
NavigationManager.NavigateTo($"/event-details/{eventId}");
NavigationManager.NavigateTo($"/register/{eventId}");
```

---

**Project Status:** ✅ COMPLETE  
**Activity:** 1 - Foundation & Components  
**Date:** May 2025  
**Version:** 1.0.0
