using EventEase.Models;

namespace EventEase.Services
{
    public class AttendanceService
    {
        private readonly List<Attendee> _attendees = new();

        public event Action? OnAttendanceChanged;

        public void RegisterAttendee(int eventId, string name, string email)
        {
            _attendees.Add(new Attendee
            {
                EventId = eventId,
                Name = name,
                Email = email,
                RegistrationDate = DateTime.Now
            });
            
            NotifyStateChanged();
        }

        public IEnumerable<Attendee> GetAttendeesForEvent(int eventId)
        {
            return _attendees.Where(a => a.EventId == eventId);
        }

        public int GetAttendanceCount(int eventId)
        {
            return _attendees.Count(a => a.EventId == eventId);
        }

        private void NotifyStateChanged() => OnAttendanceChanged?.Invoke();
    }
}
