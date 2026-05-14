# EventEase - Testing & Execution Guide

## ✅ Pre-Execution Checklist

Before running the application, ensure you have:

- ✅ .NET 8.0 SDK installed
- ✅ VS Code or Visual Studio 2022
- ✅ All project files downloaded/created
- ✅ Internet connection (for loading fonts)

**Verify .NET Installation:**
```bash
dotnet --version
```

Should show version 8.0.0 or higher.

---

## 🚀 Step-by-Step Execution Guide

### Step 1: Open PowerShell/Terminal

Navigate to the project directory:

```powershell
cd d:\Desarrollos\BlazorCourse\EventEase
```

Verify you're in the correct directory:
```powershell
dir
```

You should see:
```
EventEase.csproj
Program.cs
App.razor
MainLayout.razor
... (and other project files)
```

---

### Step 2: Restore Dependencies

Restore all NuGet packages required by the project:

```powershell
dotnet restore
```

**Expected Output:**
```
Determining projects to restore...
Restore completed successfully.
```

---

### Step 3: Build the Project

Compile the application:

```powershell
dotnet build
```

**Expected Output:**
```
Build started...
Build succeeded.
```

⚠️ **If build fails:**
- Verify .NET 8.0 is installed
- Try: `dotnet clean` then `dotnet restore`
- Check for error messages in output

---

### Step 4: Run the Application

Start the development server with hot-reload:

```powershell
dotnet watch run
```

Or simple run without watch:

```powershell
dotnet run
```

**Expected Output:**
```
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/2 GET http://localhost:5000/ ...
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'EventEase.Pages.EventList'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished in 123.45ms 200 text/html; charset=utf-8
```

---

### Step 5: Open in Browser

Once the application starts, open your browser and navigate to:

**Option 1:** `http://localhost:5000`

**Option 2:** `https://localhost:5001`

**Auto-navigation:** Click the URL from the terminal output if provided.

---

## 🎯 Testing the Application

### Test 1: Homepage & Navigation

**Steps:**
1. ✅ Open application → Should see Events List
2. ✅ Click "EventEase" logo → Should stay on page
3. ✅ Click "Home" in navbar → Should reload events
4. ✅ Click "Events" in navbar → Should reload events

**Expected:** Navigation works smoothly without errors

---

### Test 2: Browse Events List

**Steps:**
1. ✅ Navigate to `/events`
2. ✅ See 4 event cards displayed
3. ✅ Each card shows:
   - Event name
   - Date with formatted time
   - Location
   - Attendance bar
   - Availability badge
   - "View Details" and "Register" buttons

**Expected:** All 4 events visible in grid layout

---

### Test 3: View Event Details

**Steps:**
1. ✅ On events list, click "View Details" on any event
2. ✅ URL changes to `/event-details/{id}`
3. ✅ Page shows:
   - Back button
   - Large event title
   - Date & time details
   - Location
   - Full description
   - Capacity information
   - Registration sidebar
4. ✅ Click "Back" button → Returns to events list

**Expected:** Details page loads with complete information

---

### Test 4: Registration Form

**Steps:**
1. ✅ From any page, click "Register" button
2. ✅ URL changes to `/register/{id}`
3. ✅ Page shows:
   - Event summary
   - Registration form
4. ✅ Form has fields:
   - First Name (required)
   - Email (required)
   - Phone (optional)
   - Company (optional)
   - Newsletter checkbox

**Expected:** Form displays correctly

---

### Test 5: Form Validation

**Steps:**
1. ✅ Try submitting empty form → Error message appears
2. ✅ Enter name but no email → Error message
3. ✅ Enter invalid email → Error message
4. ✅ Enter valid email → Allow submission
5. ✅ Fill all required fields correctly

**Expected:** Validation works, prevents submission of invalid data

---

### Test 6: Successful Registration

**Steps:**
1. ✅ Fill registration form completely:
   - First Name: "John"
   - Email: "john@example.com"
   - Phone: "+1-555-0123" (optional)
   - Company: "Tech Corp" (optional)
   - ☑ Subscribe to newsletter (optional)
2. ✅ Click "Complete Registration"
3. ✅ See success message: "Welcome John! You have successfully registered..."
4. ✅ After 2 seconds, redirected to `/events`

**Expected:** Registration succeeds, success message shows, redirect occurs

---

### Test 7: Sold-Out Event Handling

**Web Development Workshop** (Event #2) has only 5 seats available.

**Steps:**
1. ✅ Click "View Details" on Workshop
2. ✅ See availability information
3. ✅ Badge shows "Limited Seats"
4. ✅ Click "Register" → Go to registration page
5. ✅ Register successfully (shows success message)
6. ✅ Go back to Workshop details
7. ✅ Remaining availability decreased by 1

**Expected:** Limited seat display and registration works

---

### Test 8: Responsive Design

**Steps:**
1. ✅ Open DevTools (F12)
2. ✅ Switch to mobile view (375px width)
3. ✅ Elements reflow correctly
4. ✅ Navigation remains functional
5. ✅ Forms remain usable
6. ✅ Switch to tablet view (768px)
7. ✅ Switch back to desktop (1920px)

**Expected:** Layout adapts to all screen sizes

---

### Test 9: Styling & Visual Quality

**Steps:**
1. ✅ Check gradient backgrounds load correctly
2. ✅ Verify color consistency:
   - Purple main theme
   - White backgrounds
   - Dark text
3. ✅ Verify animations/transitions work:
   - Hover effects on cards
   - Button transitions
   - Smooth navigation
4. ✅ Check fonts load properly
5. ✅ Verify shadows render correctly

**Expected:** Professional appearance with smooth interactions

---

### Test 10: Error Scenarios

**Steps:**

**Test 10a: Invalid Route**
1. ✅ Navigate to `/invalid-route`
2. ✅ Should see "Not found" message
3. ✅ Can navigate back using navbar

**Test 10b: Invalid Event ID**
1. ✅ Navigate to `/event-details/9999` (non-existent)
2. ✅ Should show loading or empty state

**Test 10c: Browser Console**
1. ✅ Open DevTools (F12)
2. ✅ Check Console tab
3. ✅ Should show no critical errors (warnings OK)

**Expected:** Graceful error handling

---

## 🔍 Debugging Tips

### Enable Debug Logging
Add to `Program.cs` if needed:
```csharp
builder.Services.AddLogging(
    builder => builder.SetMinimumLevel(LogLevel.Debug)
);
```

### Check Browser Console
- Press **F12** to open Developer Tools
- Click **Console** tab
- Look for JavaScript errors or warnings

### View Network Traffic
- Press **F12** → **Network** tab
- Reload page
- Watch HTTP requests/responses

### Inspect Element
- Right-click any element
- Select "Inspect"
- View HTML structure and applied styles

---

## 🧪 Performance Testing

### Page Load Time

**Steps:**
1. ✅ Open DevTools (F12)
2. ✅ Go to **Network** tab
3. ✅ Reload page (Ctrl+R)
4. ✅ Check load time at bottom

**Expected:** Initial load < 3 seconds

### Performance Profile

**Steps:**
1. ✅ Open DevTools (F12)
2. ✅ Go to **Performance** tab
3. ✅ Click red circle to record
4. ✅ Interact with page (clicks, navigation)
5. ✅ Stop recording

**Expected:** No significant frame drops or jank

---

## 📊 Sample Test Results

### Expected Event Data

**Event 1: Annual Tech Conference 2025**
```
ID: 1
Date: June 15, 2025 - 9:00 AM
Location: Convention Center, New York
Capacity: 500 / 350 registered / 150 available
Badge: Available
```

**Event 2: Web Development Workshop**
```
ID: 2
Date: May 20, 2025 - 2:00 PM
Location: Tech Hub, San Francisco
Capacity: 50 / 45 registered / 5 available
Badge: Limited Seats
```

**Event 3: Networking Brunch**
```
ID: 3
Date: May 25, 2025 - 11:00 AM
Location: Downtown Restaurant, Boston
Capacity: 100 / 75 registered / 25 available
Badge: Available
```

**Event 4: Cloud Computing Masterclass**
```
ID: 4
Date: July 10, 2025 - 10:00 AM
Location: Innovation Hub, Austin
Capacity: 150 / 120 registered / 30 available
Badge: Available
```

---

## ✅ Sign-Off Testing

After completing all tests, verify:

- ✅ Application builds without errors
- ✅ Application runs without crashes
- ✅ All pages accessible and load correctly
- ✅ Navigation works as expected
- ✅ Forms validate and submit properly
- ✅ Styling appears professional
- ✅ Responsive design works
- ✅ No console errors
- ✅ Performance acceptable

---

## 🚨 Troubleshooting

### Problem: Port Already in Use
**Solution:**
```powershell
netstat -ano | findstr :5000
taskkill /PID <PID> /F
```

### Problem: Application Won't Start
**Solution:**
```powershell
dotnet clean
dotnet restore
dotnet build
dotnet run
```

### Problem: Styles Not Loading
**Solution:**
- Hard refresh browser: **Ctrl+Shift+R**
- Clear browser cache
- Rebuild project: **dotnet clean && dotnet build**

### Problem: Components Not Rendering
**Solution:**
- Check browser console (F12) for errors
- Verify component names match exactly
- Check route syntax in URL
- Verify Program.cs has services registered

### Problem: Navigation Not Working
**Solution:**
- Check URL format: `/page-name` not `/page name`
- Verify route parameters are integers
- Check App.razor routing configuration
- Test direct URL navigation

---

## 🎉 Success Criteria

You have successfully completed this activity when:

✅ Application builds and runs without errors  
✅ All 4 sample events display correctly  
✅ Navigation between pages works smoothly  
✅ Event details page shows complete information  
✅ Registration form works and validates  
✅ UI looks professional and responsive  
✅ Code is well-organized and documented  
✅ No critical errors in browser console  

---

## 📝 Testing Checklist

Print or save this checklist and mark off each test:

- [ ] Test 1: Homepage & Navigation
- [ ] Test 2: Browse Events List
- [ ] Test 3: View Event Details
- [ ] Test 4: Registration Form
- [ ] Test 5: Form Validation
- [ ] Test 6: Successful Registration
- [ ] Test 7: Sold-Out Event Handling
- [ ] Test 8: Responsive Design
- [ ] Test 9: Styling & Visual Quality
- [ ] Test 10: Error Scenarios
- [ ] Performance Testing
- [ ] Troubleshooting (if needed)

---

**Testing Date:** _____________  
**Tester Name:** _____________  
**Status:** ☐ Passed ☐ Failed  
**Notes:** _________________________

---

**Last Updated:** May 2025  
**Version:** 1.0.0
