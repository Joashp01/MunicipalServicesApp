using System;

namespace MunicipalServicesApp.Models
{
    /// <summary>
    /// Represents a local event or announcement in the municipal system
    /// </summary>
    public class Event
    {
        // Unique identifier for each event
        public string EventId { get; set; }

        // Event title/name
        public string Title { get; set; }

        // Detailed description of the event
        public string Description { get; set; }

        // Category (e.g., "Road Closure", "Community Meeting")
        public string Category { get; set; }

        // When the event occurs or is relevant
        public DateTime EventDate { get; set; }

        // Where the event takes place
        public string Location { get; set; }

        // Priority level: High, Medium, Low
        public EventPriority Priority { get; set; }

        // When this event was created/added to system
        public DateTime CreatedDate { get; set; }

        // Optional: organizer or department
        public string Organizer { get; set; }

        // Constructor
        public Event()
        {
            EventId = Guid.NewGuid().ToString();
            CreatedDate = DateTime.Now;
            Priority = EventPriority.Medium;
        }

        // Overloaded constructor with parameters
        public Event(string title, string description, string category,
                     DateTime eventDate, string location, EventPriority priority = EventPriority.Medium)
        {
            EventId = Guid.NewGuid().ToString();
            Title = title;
            Description = description;
            Category = category;
            EventDate = eventDate;
            Location = location;
            Priority = priority;
            CreatedDate = DateTime.Now;
            Organizer = "Municipal Department";
        }

        // Override ToString for easy display
        public override string ToString()
        {
            return $"{Title} - {EventDate:MMM dd, yyyy} ({Category})";
        }
    }

    /// <summary>
    /// Priority levels for events (used in Priority Queue)
    /// </summary>
    public enum EventPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Urgent = 3
    }
}