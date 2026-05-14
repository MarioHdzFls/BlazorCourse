# EventEase - Event Management Application

## 📋 Project Overview

EventEase is a Blazor WebAssembly application that allows users to browse, view details, and register for corporate and social events. This project serves as a foundation for learning Blazor development with routing, data binding, and component creation.

## 🎯 Features

### ✅ Completed in Activity 1

1. **Event Card Component** (`Components/EventCard.razor`)
   - Displays event information with name, date, location, and description
   - Shows attendance capacity with visual progress bar
   - Includes availability status badge
   - Two-way data binding for dynamic event display
   - Interactive buttons for navigation and registration

2. **Routing & Navigation**
   - Home page redirects to events list (`/` → `/events`)
   - Event Details page (`/event-details/{eventId}`)
   - Registration page (`/register/{eventId}`)
   - Navigation links between all pages

3. **Pages**
   - **EventList.razor** - Displays all available events in a grid layout
   - **EventDetails.razor** - Shows detailed information about a specific event
   - **Registration.razor** - Registration form with validation

4. **Service Layer**
   - **EventService** - Provides mock event data and retrieval methods

5. **Responsive Design**
   - Beautiful gradient-based UI with purple/blue color scheme
   - Hover effects and smooth transitions
   - Mobile-responsive layout

## 📁 Project Structure

```
EventEase/
├── Components/
│   └── EventCard.razor          # Reusable event card component
├── Pages/
│   ├── EventList.razor          # Events listing page
│   ├── EventDetails.razor       # Event details page
│   └── Registration.razor       # Event registration page
├── Models/
│   └── Event.cs                 # Event data model
├── Services/
│   └── EventService.cs          # Event data service
├── wwwroot/
│   ├── index.html               # Main HTML entry point
│   └── css/
│       └── app.css              # Global styles
├── App.razor                    # Router configuration
├── MainLayout.razor             # Main layout template
├── Program.cs                   # Application entry point
└── EventEase.csproj             # Project file
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code with C# Dev Kit
- Node.js (for tooling, optional)

### Installation

1. Navigate to the project directory:
   ```bash
   cd EventEase
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet watch run
   ```

The application will be available at `https://localhost:5001` (HTTPS) or `http://localhost:5000` (HTTP).

## 🔗 Navigation Flow

```
Home (/) 
  ↓
Events List (/events)
  ├→ Event Details (/event-details/{id})
  │   └→ Registration (/register/{id})
  └→ Registration (/register/{id}) directly
```

## 📊 Data Model

The `Event` class includes:
- `Id` - Unique event identifier
- `Name` - Event name
- `Date` - Event date and time
- `Location` - Event location
- `Description` - Event description
- `Capacity` - Total number of available seats
- `RegisteredAttendees` - Number of people registered
- `AvailableSeats` - Calculated remaining seats

## 🎨 Styling

The application uses:
- Gradient backgrounds (purple to pink)
- Card-based layout design
- Smooth transitions and animations
- Responsive grid system
- Color-coded status badges

## 🔄 Component Communication

- **EventCard** → **EventList**: Uses callbacks (`OnViewDetails`, `OnRegister`)
- **Pages** → **NavigationManager**: Handles page routing
- **Components** → **Services**: Retrieve and manage event data

## 📝 Key Code Examples

### Event Card Usage
```html
<EventCard 
    Event="eventItem" 
    OnViewDetails="HandleViewDetails"
    OnRegister="HandleRegister">
</EventCard>
```

### Data Binding
```html
<h2>@Event.Name</h2>
<span>@Event.Date.ToString("MMMM dd, yyyy - h:mm tt")</span>
```

### Navigation
```csharp
NavigationManager.NavigateTo($"/event-details/{eventId}");
```

## 🐛 Activity 2 - Debugging & Optimization

This codebase is prepared for debugging and optimization activities. Future improvements may include:
- Performance optimization
- Error handling enhancement
- Additional validation
- Database integration
- Authentication/Authorization
- Unit testing

## 📚 Learning Outcomes

By completing this activity, you should understand:
- Creating reusable Blazor components
- Two-way data binding in Blazor
- Component parameters and callbacks
- Routing and navigation
- Service layer architecture
- Responsive web design
- Blazor page lifecycle

## 🤝 Support

For questions or issues related to this project, refer to the official Blazor documentation:
- https://learn.microsoft.com/en-us/aspnet/core/blazor/
- https://learn.microsoft.com/en-us/aspnet/core/blazor/components/

## 📄 License

This project is created for educational purposes as part of the Blazor course.

---

**Version:** 1.0.0  
**Last Updated:** May 2025  
**Status:** ✅ Activity 1 Complete
