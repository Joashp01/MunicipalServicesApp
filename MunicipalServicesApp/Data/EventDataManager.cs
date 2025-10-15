using System;
using System.Collections.Generic;
using System.Linq;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Data
{
    public class EventDataManager
    {
        private static EventDataManager _instance;
        public static EventDataManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new EventDataManager();
                }
                return _instance;
            }
        }

        // DATA STRUCTURES
        private SortedDictionary<DateTime, List<Event>> eventsByDate;
        private Dictionary<string, List<Event>> eventsByCategory;
        private Queue<Event> upcomingEventsQueue;
        private Stack<SearchQuery> searchHistory;
        private SortedSet<Event> priorityQueue;
        private HashSet<string> uniqueCategories;
        private HashSet<DateTime> uniqueDates;
        private List<Event> allEvents;

        private EventDataManager()
        {
            eventsByDate = new SortedDictionary<DateTime, List<Event>>();
            eventsByCategory = new Dictionary<string, List<Event>>();
            upcomingEventsQueue = new Queue<Event>();
            searchHistory = new Stack<SearchQuery>();
            priorityQueue = new SortedSet<Event>(new EventPriorityComparer());
            uniqueCategories = new HashSet<string>();
            uniqueDates = new HashSet<DateTime>();
            allEvents = new List<Event>();

            LoadSampleEvents();
        }

        public void AddEvent(Event newEvent)
        {
            allEvents.Add(newEvent);

            DateTime dateKey = newEvent.EventDate.Date;
            if (!eventsByDate.ContainsKey(dateKey))
            {
                eventsByDate[dateKey] = new List<Event>();
            }
            eventsByDate[dateKey].Add(newEvent);

            if (!eventsByCategory.ContainsKey(newEvent.Category))
            {
                eventsByCategory[newEvent.Category] = new List<Event>();
            }
            eventsByCategory[newEvent.Category].Add(newEvent);

            if (newEvent.EventDate >= DateTime.Now)
            {
                RebuildUpcomingQueue();
            }

            if (newEvent.Priority >= EventPriority.High)
            {
                priorityQueue.Add(newEvent);
            }

            uniqueCategories.Add(newEvent.Category);
            uniqueDates.Add(dateKey);
        }

        private void RebuildUpcomingQueue()
        {
            upcomingEventsQueue.Clear();

            var upcomingEvents = allEvents
                .Where(e => e.EventDate >= DateTime.Now)
                .OrderBy(e => e.EventDate)
                .ToList();

            foreach (var evt in upcomingEvents)
            {
                upcomingEventsQueue.Enqueue(evt);
            }
        }

        public List<Event> SearchByCategory(string category)
        {
            RecordSearch(new SearchQuery { Category = category, SearchDate = DateTime.Now });

            if (eventsByCategory.ContainsKey(category))
            {
                return new List<Event>(eventsByCategory[category]);
            }
            return new List<Event>();
        }

        public List<Event> SearchByDate(DateTime date)
        {
            RecordSearch(new SearchQuery { Date = date.Date, SearchDate = DateTime.Now });

            DateTime dateKey = date.Date;
            if (eventsByDate.ContainsKey(dateKey))
            {
                return new List<Event>(eventsByDate[dateKey]);
            }
            return new List<Event>();
        }

        public List<Event> SearchByDateRange(DateTime startDate, DateTime endDate)
        {
            RecordSearch(new SearchQuery { Date = startDate, SearchDate = DateTime.Now });

            var results = new List<Event>();

            foreach (var kvp in eventsByDate)
            {
                if (kvp.Key >= startDate.Date && kvp.Key <= endDate.Date)
                {
                    results.AddRange(kvp.Value);
                }
            }

            return results.OrderBy(e => e.EventDate).ToList();
        }

        public List<Event> SearchByKeyword(string keyword)
        {
            RecordSearch(new SearchQuery { Keyword = keyword, SearchDate = DateTime.Now });

            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Event>(allEvents);

            keyword = keyword.ToLower();
            return allEvents.Where(e =>
                e.Title.ToLower().Contains(keyword) ||
                e.Description.ToLower().Contains(keyword) ||
                e.Location.ToLower().Contains(keyword)
            ).ToList();
        }

        public List<Event> Search(string category = null, DateTime? date = null, string keyword = null)
        {
            var results = new List<Event>(allEvents);

            if (!string.IsNullOrEmpty(category) && category != "All Categories")
            {
                results = SearchByCategory(category);
            }

            if (date.HasValue)
            {
                if (!string.IsNullOrEmpty(category) && category != "All Categories")
                {
                    results = results.Where(e => e.EventDate.Date == date.Value.Date).ToList();
                }
                else
                {
                    results = SearchByDate(date.Value);
                }
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.ToLower();
                results = results.Where(e =>
                    e.Title.ToLower().Contains(keyword) ||
                    e.Description.ToLower().Contains(keyword) ||
                    e.Location.ToLower().Contains(keyword)
                ).ToList();
            }

            return results.OrderBy(e => e.EventDate).ToList();
        }

        private void RecordSearch(SearchQuery query)
        {
            searchHistory.Push(query);

            if (searchHistory.Count > 50)
            {
                var tempList = searchHistory.ToList();
                tempList.RemoveAt(tempList.Count - 1);
                searchHistory = new Stack<SearchQuery>(tempList.AsEnumerable().Reverse());
            }
        }

        public List<Event> GetRecommendedEvents(int count = 5)
        {
            if (searchHistory.Count == 0)
            {
                return GetUpcomingEvents(count);
            }

            var recentSearches = searchHistory.Take(10).ToList();

            var categoryFrequency = new Dictionary<string, int>();
            foreach (var search in recentSearches)
            {
                if (!string.IsNullOrEmpty(search.Category))
                {
                    if (!categoryFrequency.ContainsKey(search.Category))
                        categoryFrequency[search.Category] = 0;
                    categoryFrequency[search.Category]++;
                }
            }

            var topCategories = categoryFrequency
                .OrderByDescending(kvp => kvp.Value)
                .Take(3)
                .Select(kvp => kvp.Key)
                .ToList();

            var recommendations = new List<Event>();

            foreach (var category in topCategories)
            {
                var categoryEvents = SearchByCategory(category)
                    .Where(e => e.EventDate >= DateTime.Now)
                    .OrderBy(e => e.EventDate)
                    .Take(2);

                recommendations.AddRange(categoryEvents);
            }

            recommendations.AddRange(GetHighPriorityEvents(2));

            return recommendations
                .Distinct()
                .OrderBy(e => e.EventDate)
                .Take(count)
                .ToList();
        }

        public List<Event> GetAllEvents()
        {
            return new List<Event>(allEvents.OrderBy(e => e.EventDate));
        }

        public List<Event> GetUpcomingEvents(int count = 10)
        {
            return upcomingEventsQueue.Take(count).ToList();
        }

        public List<Event> GetHighPriorityEvents(int count = 5)
        {
            return priorityQueue.Take(count).ToList();
        }

        public List<string> GetAllCategories()
        {
            return uniqueCategories.OrderBy(c => c).ToList();
        }

        public List<DateTime> GetAllEventDates()
        {
            return uniqueDates.OrderBy(d => d).ToList();
        }

        public int GetEventCount()
        {
            return allEvents.Count;
        }

        public int GetSearchHistoryCount()
        {
            return searchHistory.Count;
        }

        private void LoadSampleEvents()
        {
            var sampleEvents = new List<Event>
            {
                // OCTOBER-NOVEMBER 2025
                new Event(
                    "Main Street Closure",
                    "Main Street will be closed for road repairs from 6 AM to 6 PM. Please use alternate routes.",
                    "Road Closure",
                    DateTime.Now.AddDays(2),
                    "Main Street, Downtown",
                    EventPriority.High
                ),
                new Event(
                    "Highway 101 Maintenance",
                    "Scheduled maintenance on Highway 101. Expect delays during peak hours.",
                    "Road Closure",
                    DateTime.Now.AddDays(5),
                    "Highway 101, North Sector",
                    EventPriority.Medium
                ),
                new Event(
                    "Bridge Repair Work",
                    "Oak Street Bridge will be closed for structural repairs. Detour signs posted.",
                    "Road Closure",
                    DateTime.Now.AddDays(15),
                    "Oak Street Bridge",
                    EventPriority.High
                ),
                new Event(
                    "Downtown Street Resurfacing",
                    "Multiple downtown streets will undergo resurfacing. Expect traffic delays.",
                    "Road Closure",
                    DateTime.Now.AddDays(25),
                    "Downtown District",
                    EventPriority.Medium
                ),
                new Event(
                    "Town Hall Meeting",
                    "Monthly town hall meeting to discuss community concerns and upcoming projects.",
                    "Community Meeting",
                    DateTime.Now.AddDays(7),
                    "City Hall, Main Auditorium",
                    EventPriority.Medium
                ),
                new Event(
                    "Budget Planning Session",
                    "Public invited to attend the annual budget planning session. Your input matters!",
                    "Community Meeting",
                    DateTime.Now.AddDays(14),
                    "City Hall, Conference Room A",
                    EventPriority.High
                ),
                new Event(
                    "Neighborhood Watch Meeting",
                    "Join your neighbors for our monthly safety and security discussion.",
                    "Community Meeting",
                    DateTime.Now.AddDays(10),
                    "Community Center, Oak District",
                    EventPriority.Low
                ),
                new Event(
                    "School Board Public Forum",
                    "Discuss proposed changes to school district boundaries and budgets.",
                    "Community Meeting",
                    DateTime.Now.AddDays(20),
                    "Central High School",
                    EventPriority.Medium
                ),
                new Event(
                    "Scheduled Water Outage",
                    "Water service interruption for pipe replacement. Affected areas: Oak District.",
                    "Water & Utilities",
                    DateTime.Now.AddDays(3),
                    "Oak District",
                    EventPriority.Urgent
                ),
                new Event(
                    "Water Quality Testing",
                    "Annual water quality testing program. View results at city website.",
                    "Water & Utilities",
                    DateTime.Now.AddDays(20),
                    "All Districts",
                    EventPriority.Low
                ),
                new Event(
                    "Power Grid Maintenance",
                    "Scheduled electrical maintenance. Brief power interruptions expected.",
                    "Water & Utilities",
                    DateTime.Now.AddDays(12),
                    "Westside Neighborhoods",
                    EventPriority.High
                ),
                new Event(
                    "Bulk Waste Collection Day",
                    "Free bulk waste collection for residents. Please place items curbside by 7 AM.",
                    "Waste Management",
                    DateTime.Now.AddDays(6),
                    "All Residential Areas",
                    EventPriority.Medium
                ),
                new Event(
                    "Recycling Drive",
                    "Community recycling event. Bring electronics, batteries, and hazardous materials.",
                    "Waste Management",
                    DateTime.Now.AddDays(12),
                    "Municipal Parking Lot",
                    EventPriority.Medium
                ),
                new Event(
                    "Composting Workshop",
                    "Learn how to start composting at home. Free compost bins for attendees!",
                    "Waste Management",
                    DateTime.Now.AddDays(18),
                    "Environmental Center",
                    EventPriority.Low
                ),
                new Event(
                    "Summer Concert Series",
                    "Free outdoor concert featuring local bands. Bring your family and lawn chairs!",
                    "Recreation & Parks",
                    DateTime.Now.AddDays(15),
                    "Central Park Amphitheater",
                    EventPriority.Low
                ),
                new Event(
                    "Park Renovation Project",
                    "Riverside Park will be closed for renovations. Expected completion: 3 months.",
                    "Recreation & Parks",
                    DateTime.Now.AddDays(1),
                    "Riverside Park",
                    EventPriority.Medium
                ),
                new Event(
                    "Community Garden Workshop",
                    "Learn about sustainable gardening practices. Free seeds for participants!",
                    "Recreation & Parks",
                    DateTime.Now.AddDays(18),
                    "Community Garden, Green Street",
                    EventPriority.Low
                ),
                new Event(
                    "Halloween Festival",
                    "Family-friendly Halloween celebration with games, treats, and costume contest!",
                    "Recreation & Parks",
                    DateTime.Now.AddDays(16),
                    "City Park",
                    EventPriority.Low
                ),
                new Event(
                    "Property Tax Due Date",
                    "Reminder: Property taxes are due by the end of this month. Pay online or in person.",
                    "Public Notice",
                    DateTime.Now.AddDays(25),
                    "City Hall / Online",
                    EventPriority.High
                ),
                new Event(
                    "New Parking Regulations",
                    "Updated parking regulations effective next month. See website for details.",
                    "Public Notice",
                    DateTime.Now.AddDays(8),
                    "Downtown Area",
                    EventPriority.Medium
                ),
                new Event(
                    "Emergency Preparedness Drill",
                    "Citywide emergency preparedness drill. Test your emergency kit and communication plan.",
                    "Safety Alert",
                    DateTime.Now.AddDays(21),
                    "Citywide",
                    EventPriority.High
                ),
                new Event(
                    "Fire Safety Inspection",
                    "Free home fire safety inspections available. Schedule your appointment today.",
                    "Safety Alert",
                    DateTime.Now.AddDays(30),
                    "Fire Station #3",
                    EventPriority.Medium
                ),

                // DECEMBER 2025
                new Event(
                    "Holiday Tree Lighting Ceremony",
                    "Join us for the annual holiday tree lighting with caroling and hot cocoa!",
                    "Recreation & Parks",
                    new DateTime(2025, 12, 5),
                    "City Hall Plaza",
                    EventPriority.Low
                ),
                new Event(
                    "Winter Weather Preparedness Seminar",
                    "Learn how to prepare your home and family for winter storms.",
                    "Safety Alert",
                    new DateTime(2025, 12, 8),
                    "Community Center",
                    EventPriority.Medium
                ),
                new Event(
                    "Year-End Budget Review Meeting",
                    "Public meeting to review municipal budget performance and 2026 planning.",
                    "Community Meeting",
                    new DateTime(2025, 12, 12),
                    "City Hall",
                    EventPriority.Medium
                ),
                new Event(
                    "Holiday Waste Collection Schedule",
                    "Modified waste collection schedule during holiday season. Check website for details.",
                    "Waste Management",
                    new DateTime(2025, 12, 15),
                    "All Districts",
                    EventPriority.High
                ),
                new Event(
                    "New Year's Eve Street Closures",
                    "Downtown streets will be closed for New Year's Eve celebration from 6 PM to 2 AM.",
                    "Road Closure",
                    new DateTime(2025, 12, 31),
                    "Downtown Area",
                    EventPriority.High
                ),

                // JANUARY 2026
                new Event(
                    "Winter Farmers Market",
                    "Monthly indoor farmers market featuring local vendors and artisans.",
                    "Recreation & Parks",
                    new DateTime(2026, 1, 10),
                    "Municipal Building",
                    EventPriority.Low
                ),
                new Event(
                    "Snow Removal Operations Notice",
                    "City snow removal operations in effect. Please move vehicles from snow routes.",
                    "Public Notice",
                    new DateTime(2026, 1, 15),
                    "All Snow Routes",
                    EventPriority.Urgent
                ),
                new Event(
                    "Community Health Fair",
                    "Free health screenings, flu shots, and wellness information.",
                    "Community Meeting",
                    new DateTime(2026, 1, 18),
                    "Recreation Center",
                    EventPriority.Medium
                ),
                new Event(
                    "Water Main Replacement Project",
                    "Major water main replacement on Elm Street. Expect service interruptions.",
                    "Water & Utilities",
                    new DateTime(2026, 1, 22),
                    "Elm Street Corridor",
                    EventPriority.High
                ),
                new Event(
                    "City Council Meeting - January",
                    "Regular monthly city council meeting. Public comment period included.",
                    "Community Meeting",
                    new DateTime(2026, 1, 25),
                    "City Hall",
                    EventPriority.Medium
                ),

                // FEBRUARY 2026
                new Event(
                    "Valentine's Community Dance",
                    "Family-friendly community dance with refreshments and activities.",
                    "Recreation & Parks",
                    new DateTime(2026, 2, 14),
                    "Community Center",
                    EventPriority.Low
                ),
                new Event(
                    "Black History Month Exhibition",
                    "Cultural exhibition celebrating Black History Month. All welcome!",
                    "Recreation & Parks",
                    new DateTime(2026, 2, 1),
                    "City Museum",
                    EventPriority.Low
                ),
                new Event(
                    "Spring Road Repair Planning Meeting",
                    "Public input session for prioritizing spring road repairs.",
                    "Community Meeting",
                    new DateTime(2026, 2, 8),
                    "Public Works Building",
                    EventPriority.Medium
                ),
                new Event(
                    "Home Energy Efficiency Workshop",
                    "Learn how to reduce energy costs and improve home efficiency.",
                    "Community Meeting",
                    new DateTime(2026, 2, 15),
                    "Library - Main Branch",
                    EventPriority.Low
                ),
                new Event(
                    "Sewer Line Maintenance",
                    "Scheduled sewer line maintenance. Some areas may experience service disruption.",
                    "Water & Utilities",
                    new DateTime(2026, 2, 20),
                    "South District",
                    EventPriority.Medium
                ),

                // MARCH 2026
                new Event(
                    "Spring Cleanup Day",
                    "Community-wide spring cleanup event. Gloves and bags provided!",
                    "Waste Management",
                    new DateTime(2026, 3, 7),
                    "Various Locations",
                    EventPriority.Medium
                ),
                new Event(
                    "Pothole Repair Initiative Launch",
                    "City begins annual pothole repair program. Report potholes via app or phone.",
                    "Road Closure",
                    new DateTime(2026, 3, 1),
                    "Citywide",
                    EventPriority.High
                ),
                new Event(
                    "Women's History Month Celebration",
                    "Celebrating women's contributions to our community. Guest speakers and exhibits.",
                    "Recreation & Parks",
                    new DateTime(2026, 3, 8),
                    "City Hall Auditorium",
                    EventPriority.Low
                ),
                new Event(
                    "Daylight Saving Time Reminder",
                    "Remember to set clocks forward one hour on March 8th!",
                    "Public Notice",
                    new DateTime(2026, 3, 6),
                    "N/A",
                    EventPriority.Low
                ),
                new Event(
                    "Spring Tree Planting Program",
                    "Volunteer to plant trees in city parks. Free training provided!",
                    "Recreation & Parks",
                    new DateTime(2026, 3, 21),
                    "Various Parks",
                    EventPriority.Low
                ),
                new Event(
                    "Emergency Siren Testing",
                    "Monthly test of emergency warning sirens. No action required.",
                    "Safety Alert",
                    new DateTime(2026, 3, 15),
                    "Citywide",
                    EventPriority.Medium
                ),

                // APRIL 2026
                new Event(
                    "Earth Day Celebration",
                    "Celebrate Earth Day with environmental activities, tree planting, and educational booths.",
                    "Recreation & Parks",
                    new DateTime(2026, 4, 22),
                    "Eco Park",
                    EventPriority.Medium
                ),
                new Event(
                    "Spring Sports League Registration",
                    "Registration opens for youth and adult spring sports leagues.",
                    "Recreation & Parks",
                    new DateTime(2026, 4, 1),
                    "Recreation Office",
                    EventPriority.Low
                ),
                new Event(
                    "Storm Drain Cleaning Program",
                    "Annual storm drain cleaning and maintenance throughout the city.",
                    "Water & Utilities",
                    new DateTime(2026, 4, 10),
                    "All Districts",
                    EventPriority.Medium
                ),
                new Event(
                    "Community Garage Sale Day",
                    "Citywide community garage sale day. Register your address online!",
                    "Community Meeting",
                    new DateTime(2026, 4, 18),
                    "Residential Areas",
                    EventPriority.Low
                ),
                new Event(
                    "Tax Filing Deadline Reminder",
                    "Federal and state tax filing deadline approaching. Free assistance available.",
                    "Public Notice",
                    new DateTime(2026, 4, 13),
                    "Library",
                    EventPriority.High
                ),

                // MAY 2026
                new Event(
                    "Memorial Day Parade",
                    "Annual Memorial Day parade honoring veterans. Route through downtown.",
                    "Recreation & Parks",
                    new DateTime(2026, 5, 25),
                    "Downtown Main Street",
                    EventPriority.Medium
                ),
                new Event(
                    "Memorial Day - City Offices Closed",
                    "City offices and facilities closed for Memorial Day holiday.",
                    "Public Notice",
                    new DateTime(2026, 5, 25),
                    "All City Buildings",
                    EventPriority.High
                ),
                new Event(
                    "Spring Flower Festival",
                    "Annual flower festival with garden tours, plant sales, and workshops.",
                    "Recreation & Parks",
                    new DateTime(2026, 5, 9),
                    "Botanical Gardens",
                    EventPriority.Low
                ),
                new Event(
                    "Bike to Work Day",
                    "Celebrate Bike to Work Day! Free breakfast stations for cyclists.",
                    "Recreation & Parks",
                    new DateTime(2026, 5, 15),
                    "Various Locations",
                    EventPriority.Low
                ),
                new Event(
                    "Water Conservation Workshop",
                    "Learn water-saving techniques for your home and garden.",
                    "Water & Utilities",
                    new DateTime(2026, 5, 20),
                    "Water Treatment Facility",
                    EventPriority.Medium
                ),
                new Event(
                    "Street Sweeping Schedule",
                    "Spring street sweeping begins. Please observe posted parking restrictions.",
                    "Public Notice",
                    new DateTime(2026, 5, 1),
                    "All Districts",
                    EventPriority.Medium
                ),

                // JUNE 2026
                new Event(
                    "Summer Concert Series Kickoff",
                    "First concert of the summer series! Featuring local jazz band.",
                    "Recreation & Parks",
                    new DateTime(2026, 6, 5),
                    "Riverside Amphitheater",
                    EventPriority.Low
                ),
                new Event(
                    "Juneteenth Celebration",
                    "Community celebration of Juneteenth with food, music, and cultural activities.",
                    "Recreation & Parks",
                    new DateTime(2026, 6, 19),
                    "Freedom Park",
                    EventPriority.Medium
                ),
                new Event(
                    "Summer Reading Program Launch",
                    "Children's summer reading program begins at all library branches.",
                    "Recreation & Parks",
                    new DateTime(2026, 6, 1),
                    "All Libraries",
                    EventPriority.Low
                ),
                new Event(
                    "Father's Day 5K Run",
                    "Annual Father's Day charity run. All ages welcome!",
                    "Recreation & Parks",
                    new DateTime(2026, 6, 21),
                    "City Park",
                    EventPriority.Low
                ),
                new Event(
                    "Construction Zone Safety Campaign",
                    "Heightened enforcement in construction zones. Reduce speed and stay alert.",
                    "Safety Alert",
                    new DateTime(2026, 6, 10),
                    "All Construction Zones",
                    EventPriority.High
                ),
                new Event(
                    "Pool Season Opens",
                    "Municipal swimming pools open for summer season!",
                    "Recreation & Parks",
                    new DateTime(2026, 6, 1),
                    "All City Pools",
                    EventPriority.Medium
                ),

                // JULY 2026
                new Event(
                    "Independence Day Fireworks",
                    "Annual 4th of July fireworks display. Gates open at 6 PM, show starts at dusk.",
                    "Recreation & Parks",
                    new DateTime(2026, 7, 4),
                    "Veterans Memorial Stadium",
                    EventPriority.High
                ),
                new Event(
                    "July 4th - City Offices Closed",
                    "City offices closed for Independence Day. Emergency services available.",
                    "Public Notice",
                    new DateTime(2026, 7, 3),
                    "All City Buildings",
                    EventPriority.High
                ),
                new Event(
                    "Fourth of July Road Closures",
                    "Major road closures for Independence Day celebration and fireworks.",
                    "Road Closure",
                    new DateTime(2026, 7, 4),
                    "Downtown & Stadium Area",
                    EventPriority.Urgent
                ),
                new Event(
                    "Summer Food Truck Festival",
                    "Over 30 food trucks, live music, and family activities!",
                    "Recreation & Parks",
                    new DateTime(2026, 7, 11),
                    "City Square",
                    EventPriority.Low
                ),
                new Event(
                    "Water Safety Week",
                    "Free swimming lessons and water safety demonstrations all week.",
                    "Safety Alert",
                    new DateTime(2026, 7, 13),
                    "City Pools",
                    EventPriority.Medium
                ),
                new Event(
                    "Midyear Budget Review",
                    "Public meeting to review budget performance. Community input welcome.",
                    "Community Meeting",
                    new DateTime(2026, 7, 20),
                    "City Hall",
                    EventPriority.Medium
                ),
                new Event(
                    "Summer Movies in the Park",
                    "Free outdoor movie night! Bring blankets and chairs. Family-friendly film.",
                    "Recreation & Parks",
                    new DateTime(2026, 7, 18),
                    "Central Park",
                    EventPriority.Low
                ),
                new Event(
                    "Heat Wave Safety Alert",
                    "Excessive heat warning. Cooling centers open. Check on elderly neighbors.",
                    "Safety Alert",
                    new DateTime(2026, 7, 25),
                    "Citywide",
                    EventPriority.Urgent
                ),
                new Event(
                    "Infrastructure Improvement Project",
                    "Major infrastructure improvements begin on Highland Avenue. Expect delays.",
                    "Road Closure",
                    new DateTime(2026, 7, 15),
                    "Highland Avenue",
                    EventPriority.High
                ),
                new Event(
                    "Community Survey Launch",
                    "Take our community needs survey! Your input shapes future projects.",
                    "Public Notice",
                    new DateTime(2026, 7, 1),
                    "Online",
                    EventPriority.Low
                ),

                // PAST EVENTS
                new Event(
                    "Library Book Sale",
                    "Annual library book sale concluded successfully. Thanks to all participants!",
                    "Community Event",
                    DateTime.Now.AddDays(-2),
                    "Public Library",
                    EventPriority.Low
                ),
                new Event(
                    "Autumn Harvest Festival",
                    "Successful harvest festival with over 2,000 attendees. See you next year!",
                    "Recreation & Parks",
                    DateTime.Now.AddDays(-10),
                    "Community Fairgrounds",
                    EventPriority.Low
                ),
            };

            foreach (var evt in sampleEvents)
            {
                AddEvent(evt);
            }
        }
    }

    public class SearchQuery
    {
        public string Category { get; set; }
        public DateTime? Date { get; set; }
        public string Keyword { get; set; }
        public DateTime SearchDate { get; set; }
    }

    public class EventPriorityComparer : IComparer<Event>
    {
        public int Compare(Event x, Event y)
        {
            if (x == null || y == null)
                return 0;

            int priorityComparison = y.Priority.CompareTo(x.Priority);
            if (priorityComparison != 0)
                return priorityComparison;

            int dateComparison = x.EventDate.CompareTo(y.EventDate);
            if (dateComparison != 0)
                return dateComparison;

            return x.EventId.CompareTo(y.EventId);
        }
    }
}