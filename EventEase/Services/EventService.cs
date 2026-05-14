using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// Service for managing events in the EventEase application.
    /// </summary>
    public class EventService
    {
        /// <summary>
        /// Default small sample set of events (keeps previous behavior).
        /// </summary>
        public List<Event> GetAllEvents()
        {
            return GetAllEvents(count: 0);
        }

        /// <summary>
        /// Returns either the default sample list (when count <= 0) or a generated list of 'count' events for load testing.
        /// Use GetAllEvents(int count) to request a large dataset for benchmarking/visualization.
        /// </summary>
        public List<Event> GetAllEvents(int count)
        {
            if (count <= 0)
            {
                return new List<Event>
                {
                    new Event
                    {
                        Id = 1,
                        Name = "Annual Tech Conference 2025",
                        Date = new DateTime(2025, 6, 15, 9, 0, 0),
                        Location = "Convention Center, New York",
                        Description = "Join us for the biggest tech conference of the year featuring industry leaders and innovative presentations.",
                        Capacity = 500,
                        RegisteredAttendees = 350
                    },
                    new Event
                    {
                        Id = 2,
                        Name = "Web Development Workshop",
                        Date = new DateTime(2025, 5, 20, 14, 0, 0),
                        Location = "Tech Hub, San Francisco",
                        Description = "Learn the latest web development technologies and best practices from expert developers.",
                        Capacity = 50,
                        RegisteredAttendees = 45
                    },
                    new Event
                    {
                        Id = 3,
                        Name = "Networking Brunch",
                        Date = new DateTime(2025, 5, 25, 11, 0, 0),
                        Location = "Downtown Restaurant, Boston",
                        Description = "Connect with professionals in your field over a delicious brunch and coffee.",
                        Capacity = 100,
                        RegisteredAttendees = 75
                    },
                    new Event
                    {
                        Id = 4,
                        Name = "Cloud Computing Masterclass",
                        Date = new DateTime(2025, 7, 10, 10, 0, 0),
                        Location = "Innovation Hub, Austin",
                        Description = "Deep dive into cloud technologies and infrastructure management with hands-on exercises.",
                        Capacity = 150,
                        RegisteredAttendees = 120
                    }
                };
            }

            var list = new List<Event>(capacity: count);
            var baseDate = DateTime.Now.Date;
            for (int i = 1; i <= count; i++)
            {
                var capacity = 50 + (i % 150);
                var registered = (i * 7) % (capacity + 1);

                list.Add(new Event
                {
                    Id = i,
                    Name = $"Event {i}",
                    Date = baseDate.AddDays(i % 365).AddHours(i % 24),
                    Location = (i % 5 == 0) ? "Virtual" : $"Venue {i % 100}",
                    Description = $"Automatically generated event #{i} for load testing.",
                    Capacity = capacity,
                    RegisteredAttendees = registered
                });
            }

            return list;
        }

        /// <summary>
        /// Gets a specific event by its ID.
        /// </summary>
        /// <param name="id">The ID of the event to retrieve.</param>
        /// <returns>The Event object, or null if not found.</returns>
        public Event? GetEventById(int id)
        {
            // First check default events
            var defaultEvents = GetAllEvents(0);
            var found = defaultEvents.FirstOrDefault(e => e.Id == id);
            if (found != null) return found;

            // If not found and ID is positive, it might be a synthetic event
            if (id > 0)
            {
                // For demonstration, we could regenerate the specific event or search in a cached list.
                // Since this is a stateless service for the exercise, we'll generate the specific event if ID is likely synthetic.
                // We use a reasonably high limit or just generate it based on the ID.
                return CreateSyntheticEvent(id);
            }

            return null;
        }

        private Event CreateSyntheticEvent(int id)
        {
            var baseDate = DateTime.Now.Date;
            var capacity = 50 + (id % 150);
            var registered = (id * 7) % (capacity + 1);

            return new Event
            {
                Id = id,
                Name = $"Event {id}",
                Date = baseDate.AddDays(id % 365).AddHours(id % 24),
                Location = (id % 5 == 0) ? "Virtual" : $"Venue {id % 100}",
                Description = $"Automatically generated event #{id} for load testing.",
                Capacity = capacity,
                RegisteredAttendees = registered
            };
        }
    }
}
