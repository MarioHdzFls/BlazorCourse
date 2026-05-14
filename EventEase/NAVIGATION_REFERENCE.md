# EventEase - Visual Navigation Reference

## 🗺️ Application Navigation Map

```
┌─────────────────────────────────────────────────────────────┐
│                      EventEase Application                  │
└─────────────────────────────────────────────────────────────┘
                           │
                    ┌──────┴──────┐
                    ▼              ▼
            🏠 Home (/)      🎉 EventEase
                    │              
                    └──────┬───────┘
                           │
                           ▼
                 📋 Events List (/events)
                    │
         ┌──────────┼──────────┐
         │          │          │
         ▼          ▼          ▼
      Event 1    Event 2    Event 3
      Event 4
         │
    ┌────┴────┐
    │          │
    ▼          ▼
📊 Details   📝 Register
 (View)       (Direct)
    │          │
    └────┬─────┘
         │
         ▼
   📝 Registration
   (/register/{id})
         │
         └─→ ✅ Success
         └─→ ❌ Error
         └─→ 🔙 Back to Events
```

---

## 📄 Page Details

### 🏠 Home Page
**Route:** `/` or no route specified  
**Component:** EventList  
**Purpose:** Application entry point  
**Action:** Auto-redirects to `/events`  

---

### 📋 Events List Page
**Route:** `/events`  
**Component:** EventList.razor  
**Key Elements:**
- ✅ Header with title and description
- ✅ Grid of event cards (responsive)
- ✅ Loading state handling
- ✅ Empty state handling

**User Actions:**
1. 👁️ Click "View Details" → Navigate to EventDetails
2. 📝 Click "Register" → Navigate to Registration

**Visual Layout:**
```
┌─────────────────────────────────────┐
│  EventEase - Upcoming Events        │
│  Discover and register for amazing  │
│  corporate and social events.       │
└─────────────────────────────────────┘
┌──────────────┬──────────────┬──────────────┐
│  Event Card  │  Event Card  │  Event Card  │
│              │              │              │
│ Name         │ Name         │ Name         │
│ 📅 Date      │ 📅 Date      │ 📅 Date      │
│ 📍 Location  │ 📍 Location  │ 📍 Location  │
│ 👥 Capacity  │ 👥 Capacity  │ 👥 Capacity  │
│              │              │              │
│ [View] [Reg] │ [View] [Reg] │ [View] [Reg] │
└──────────────┴──────────────┴──────────────┘
```

---

### 📊 Event Details Page
**Route:** `/event-details/{EventId:int}`  
**Component:** EventDetails.razor  
**Parameter:** EventId (integer)  

**Key Elements:**
- ✅ Back button to events list
- ✅ Event title with gradient
- ✅ Date & Time section
- ✅ Location section
- ✅ Description section
- ✅ Attendance capacity with progress bar
- ✅ Registration widget (sidebar)
- ✅ Event statistics

**User Actions:**
1. 🔙 Click "Back" → Navigate to EventList
2. 📝 Click "Register Now" → Navigate to Registration
3. ❌ View "Event Full" if sold out

**Visual Layout:**
```
┌─────────────────────────────────────┐
│ [←Back]      Event Name              │
├─────────────────────────────────────┤
│                                  ┌──────┐
│ Main Content                     │ Reg  │
│                                  │ Box  │
│ 📅 Date & Time                   │      │
│ MMMM dd, yyyy                    │      │
│ h:mm tt                          │ [Reg]│
│                                  │      │
│ 📍 Location                      │      │
│ Address details                  │ Stats│
│                                  │      │
│ 📝 Description                   └──────┘
│ Event description text...
│
│ 👥 Attendance
│ X / Y registered
│ ████████░░ (Progress)
│ Z seats available
└─────────────────────────────────────┘
```

---

### 📝 Registration Page
**Route:** `/register/{EventId:int}`  
**Component:** Registration.razor  
**Parameter:** EventId (integer)  

**Key Elements:**
- ✅ Back button
- ✅ Event summary box
- ✅ Form fields:
  - First Name (required)
  - Email (required, validated)
  - Phone (optional)
  - Company (optional)
  - Newsletter checkbox (optional)
- ✅ Submit & Cancel buttons
- ✅ Success/Error messages

**User Actions:**
1. ✏️ Fill form with attendee information
2. ✅ Click "Complete Registration"
3. 🔙 Click "Cancel" to go back
4. ✔️ See success message & redirect to events

**Visual Layout:**
```
┌──────────────────────────────────┐
│ [←Back]    Register for Event     │
├──────────────────────────────────┤
│                                  │
│ Event Summary Box                │
│ ┌────────────────────────────┐   │
│ │ Event Name                 │   │
│ │ 📅 Date: Mmmm dd, yyyy     │   │
│ │ 📍 Location: Address       │   │
│ │ 👥 Seats: X / Y            │   │
│ └────────────────────────────┘   │
│                                  │
│ Form:                            │
│ ┌────────────────────────────┐   │
│ │ First Name: [_________]    │   │
│ │ Email:      [_________]    │   │
│ │ Phone:      [_________]    │   │
│ │ Company:    [_________]    │   │
│ │ ☐ Subscribe to Newsletter  │   │
│ │                            │   │
│ │ [Complete] [Cancel]        │   │
│ └────────────────────────────┘   │
│                                  │
│ ✓ Success: Registered!           │
│                                  │
└──────────────────────────────────┘
```

---

## 🎛️ Component Hierarchy

```
App.razor (Router)
    │
    ├── MainLayout.razor (Layout)
    │   ├── Navigation Bar
    │   │   ├── Brand (EventEase)
    │   │   └── Links (Home, Events)
    │   │
    │   ├── Main Content Area
    │   │   │
    │   │   ├── EventList.razor
    │   │   │   └── EventCard.razor (x multiple)
    │   │   │
    │   │   ├── EventDetails.razor
    │   │   │   └── Detail Sections
    │   │   │
    │   │   └── Registration.razor
    │   │       └── Registration Form
    │   │
    │   └── Footer
    │       └── Copyright Info
    │
    └── (Not Found page)
```

---

## 🔄 Data Flow

```
┌─────────────────────────────────────┐
│      EventService.cs                │
│  (GetAllEvents, GetEventById)        │
└──────────────┬──────────────────────┘
               │
       ┌───────┴───────┐
       │               │
       ▼               ▼
   EventList       EventDetails
   (shows 4        (shows 1
    events)        event)
       │
   ┌───┴───┐
   ▼       ▼
EventCard  User
          clicks
           │
           ▼
      Registration
      (form shows
       event info)
           │
      ┌────┴────┐
      ▼         ▼
   Submit    Cancel
      │
      ▼
 Success/Error
      │
      ▼
 Redirect to
  EventList
```

---

## 📍 Route Map

| HTTP Method | Route | Page | Purpose |
|---|---|---|---|
| GET | `/` | EventList | Home (redirect) |
| GET | `/events` | EventList | Browse events |
| GET | `/event-details/1` | EventDetails | Event #1 details |
| GET | `/event-details/2` | EventDetails | Event #2 details |
| GET | `/event-details/{n}` | EventDetails | Event #{n} details |
| GET | `/register/1` | Registration | Register for Event #1 |
| GET | `/register/{n}` | Registration | Register for Event #{n} |

---

## 🎨 Color Scheme

**Primary Gradient:**
- From: `#667eea` (Purple)
- To: `#764ba2` (Magenta)

**Text Colors:**
- Primary: `#333333` (Dark Gray)
- Secondary: `#666666` (Medium Gray)
- Tertiary: `#999999` (Light Gray)

**Background Colors:**
- Page: `#f5f5f5` (Light Gray)
- Card: `#ffffff` (White)
- Hover: `rgba(255,255,255,0.2)` (Transparent White)

**Status Colors:**
- Success: `#27ae60` (Green)
- Warning: `#f39c12` (Orange)
- Error: `#e74c3c` (Red)
- Available: `#667eea` (Purple)

---

## 🎬 User Journey Examples

### Journey 1: View Event and Register
```
1. User visits application
   └─→ Redirected to /events
2. User sees list of 4 events
3. User clicks "Register" on Event #2
   └─→ Navigated to /register/2
4. User fills registration form
5. User clicks "Complete Registration"
   └─→ Success message shown
   └─→ Redirected to /events after 2 seconds
6. User back at events list
```

### Journey 2: Get Event Details First
```
1. User visits application
   └─→ Redirected to /events
2. User clicks "View Details" on Event #3
   └─→ Navigated to /event-details/3
3. User reads full event description
4. User clicks "Register Now"
   └─→ Navigated to /register/3
5. User fills registration form
6. User submits registration
   └─→ Redirected back to events list
```

### Journey 3: Sold-Out Event
```
1. User at events list
2. User clicks "View Details" on sold-out event
3. Event shows "Event Full" badge
4. Registration button disabled
5. "Event has reached max capacity" message shown
6. User can click "Back" or go to home
```

---

## 🔗 Hyperlink References

### Navigation Links in App
- **"Home"** → `/` (redirects to `/events`)
- **"Events"** → `/events`
- **"View Details"** → `/event-details/{eventId}`
- **"Register"** → `/register/{eventId}`
- **"Back"** → Previous page (using NavigationManager)

### Internal Component Communication
- **EventList** → **EventCard**: Parameters & Callbacks
- **EventCard** → **EventList**: OnViewDetails, OnRegister callbacks
- **All Pages** → **NavigationManager**: Route navigation

---

## 📊 Event States

### Event State Display

**Available Events:**
```
Badge: "Available"
Color: Purple
Button: "Register" (Enabled)
```

**Limited Seats:**
```
Badge: "Limited Seats"
Color: Warning
Button: "Register" (Enabled)
Available: < 10 seats
```

**Sold Out:**
```
Badge: "Sold Out"
Color: Red
Button: "Register" (Disabled)
Available: 0 seats
Message: "Event full"
```

---

**Last Updated:** May 2025  
**Version:** 1.0.0  
**Status:** ✅ Complete Navigation Reference
