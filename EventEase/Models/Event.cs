namespace EventEase.Models
{
    /// <summary>
    /// Represents an event with details such as name, date, location, and description.
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Gets or sets the unique identifier for the event.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the event.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time of the event.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the location of the event.
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the event.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the capacity of the event.
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Gets or sets the number of registered attendees.
        /// </summary>
        public int RegisteredAttendees { get; set; }

        /// <summary>
        /// Gets the number of available seats (never negative).
        /// </summary>
        public int AvailableSeats => Math.Max(0, Capacity - RegisteredAttendees);
    }
}
