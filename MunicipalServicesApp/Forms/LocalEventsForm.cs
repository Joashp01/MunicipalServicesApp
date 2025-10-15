using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MunicipalServicesApp.Data;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Forms
{
    public partial class LocalEventsForm : Form
    {
        private EventDataManager eventManager;
        private List<Event> currentEvents;
        private List<Event> recommendedEvents;

        public LocalEventsForm()
        {
            InitializeComponent();
            eventManager = EventDataManager.Instance;
            CustomizeForm();
            LoadInitialData();
        }

        private void CustomizeForm()
        {
            this.Text = "Local Events & Announcements";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Set up tooltips
            ToolTip toolTip = new ToolTip();
            toolTip.IsBalloon = true;
            toolTip.ToolTipTitle = "Help";

            toolTip.SetToolTip(cmbCategory, "Filter events by category");
            toolTip.SetToolTip(dtpEventDate, "Filter events by specific date");
            toolTip.SetToolTip(txtSearch, "Search events by keyword (title, description, location)");
            toolTip.SetToolTip(btnSearch, "Apply filters and search");
            toolTip.SetToolTip(btnClearFilters, "Clear all filters and show all events");
            toolTip.SetToolTip(btnBack, "Return to main menu");
            toolTip.SetToolTip(lstRecommendations, "Events recommended based on your search history");
        }

        private void LoadInitialData()
        {
            // Load categories into dropdown
            LoadCategories();

            // Load all events initially
            LoadAllEvents();

            // Load recommendations
            LoadRecommendations();

            // Update statistics
            UpdateStatistics();
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");

            // Get unique categories from HASHSET
            var categories = eventManager.GetAllCategories();
            foreach (var category in categories)
            {
                cmbCategory.Items.Add(category);
            }

            cmbCategory.SelectedIndex = 0;
        }

        private void LoadAllEvents()
        {
            currentEvents = eventManager.GetAllEvents();
            DisplayEvents(currentEvents);
        }

        private void DisplayEvents(List<Event> events)
        {
            lstEvents.Items.Clear();

            if (events == null || events.Count == 0)
            {
                ListViewItem noResults = new ListViewItem("No events found");
                noResults.SubItems.Add("");
                noResults.SubItems.Add("");
                noResults.SubItems.Add("");
                noResults.ForeColor = Color.Gray;
                lstEvents.Items.Add(noResults);
                return;
            }

            foreach (var evt in events)
            {
                ListViewItem item = new ListViewItem(evt.Title);
                item.SubItems.Add(evt.EventDate.ToString("MMM dd, yyyy"));
                item.SubItems.Add(evt.Category);
                item.SubItems.Add(evt.Location);
                item.Tag = evt; // Store the event object for later retrieval

                // Color code by priority
                switch (evt.Priority)
                {
                    case EventPriority.Urgent:
                        item.ForeColor = Color.DarkRed;
                        item.Font = new Font(lstEvents.Font, FontStyle.Bold);
                        break;
                    case EventPriority.High:
                        item.ForeColor = Color.OrangeRed;
                        break;
                    case EventPriority.Medium:
                        item.ForeColor = Color.Black;
                        break;
                    case EventPriority.Low:
                        item.ForeColor = Color.Gray;
                        break;
                }

                // Mark past events
                if (evt.EventDate < DateTime.Now)
                {
                    item.ForeColor = Color.LightGray;
                    item.Font = new Font(lstEvents.Font, FontStyle.Italic);
                }

                lstEvents.Items.Add(item);
            }

            // Update result count
            lblResultCount.Text = $"Showing {events.Count} event(s)";
        }

        private void LoadRecommendations()
        {
            lstRecommendations.Items.Clear();

            // Get recommended events based on search history
            recommendedEvents = eventManager.GetRecommendedEvents(5);

            if (recommendedEvents.Count == 0)
            {
                lstRecommendations.Items.Add("Search for events to get personalized recommendations!");
                return;
            }

            foreach (var evt in recommendedEvents)
            {
                string displayText = $"{evt.Title} - {evt.EventDate:MMM dd}";
                lstRecommendations.Items.Add(displayText);
            }
        }

        private void UpdateStatistics()
        {
            int totalEvents = eventManager.GetEventCount();
            int upcomingEvents = eventManager.GetUpcomingEvents(100).Count;
            int searchCount = eventManager.GetSearchHistoryCount();

            lblTotalEvents.Text = $"Total Events: {totalEvents}";
            lblUpcomingEvents.Text = $"Upcoming: {upcomingEvents}";
            lblSearchHistory.Text = $"Searches: {searchCount}";
        }

        // ===== SEARCH FUNCTIONALITY =====

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void PerformSearch()
        {
            string selectedCategory = cmbCategory.SelectedItem?.ToString();
            DateTime? selectedDate = chkUseDate.Checked ? (DateTime?)dtpEventDate.Value : null;
            string keyword = txtSearch.Text.Trim();

            // Perform search using the data manager
            List<Event> results = eventManager.Search(selectedCategory, selectedDate, keyword);

            // Display results
            DisplayEvents(results);
            currentEvents = results;

            // Reload recommendations (they update based on search history)
            LoadRecommendations();

            // Update statistics
            UpdateStatistics();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            // Reset all filters
            cmbCategory.SelectedIndex = 0;
            txtSearch.Clear();
            chkUseDate.Checked = false;
            dtpEventDate.Value = DateTime.Now;

            // Reload all events
            LoadAllEvents();
            LoadRecommendations();
            UpdateStatistics();
        }

        // ===== QUICK FILTER BUTTONS =====

        private void btnShowUpcoming_Click(object sender, EventArgs e)
        {
            var upcomingEvents = eventManager.GetUpcomingEvents(50);
            DisplayEvents(upcomingEvents);
            lblResultCount.Text = $"Showing {upcomingEvents.Count} upcoming event(s)";
        }

        private void btnShowHighPriority_Click(object sender, EventArgs e)
        {
            var highPriorityEvents = eventManager.GetHighPriorityEvents(20);
            DisplayEvents(highPriorityEvents);
            lblResultCount.Text = $"Showing {highPriorityEvents.Count} high priority event(s)";
        }

        private void btnShowToday_Click(object sender, EventArgs e)
        {
            var todayEvents = eventManager.SearchByDate(DateTime.Now);
            DisplayEvents(todayEvents);
            lblResultCount.Text = $"Showing {todayEvents.Count} event(s) today";
        }

        private void btnShowThisWeek_Click(object sender, EventArgs e)
        {
            DateTime startOfWeek = DateTime.Now.Date;
            DateTime endOfWeek = startOfWeek.AddDays(7);

            var weekEvents = eventManager.SearchByDateRange(startOfWeek, endOfWeek);
            DisplayEvents(weekEvents);
            lblResultCount.Text = $"Showing {weekEvents.Count} event(s) this week";
        }

        // ===== EVENT SELECTION =====

        private void lstEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEvents.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstEvents.SelectedItems[0];
                Event selectedEvent = selectedItem.Tag as Event;

                if (selectedEvent != null)
                {
                    DisplayEventDetails(selectedEvent);
                }
            }
            else
            {
                ClearEventDetails();
            }
        }

        private void DisplayEventDetails(Event evt)
        {
            // Update detail panel
            lblDetailTitle.Text = evt.Title;
            lblDetailDate.Text = $"Date: {evt.EventDate.ToString("dddd, MMMM dd, yyyy")}";
            lblDetailTime.Text = $"Time: {evt.EventDate.ToString("hh:mm tt")}";
            lblDetailCategory.Text = $"Category: {evt.Category}";
            lblDetailLocation.Text = $"Location: {evt.Location}";
            lblDetailPriority.Text = $"Priority: {evt.Priority}";
            txtDetailDescription.Text = evt.Description;

            // Show organizer if available
            if (!string.IsNullOrEmpty(evt.Organizer))
            {
                lblDetailOrganizer.Text = $"Organizer: {evt.Organizer}";
                lblDetailOrganizer.Visible = true;
            }
            else
            {
                lblDetailOrganizer.Visible = false;
            }

            // Color code priority
            switch (evt.Priority)
            {
                case EventPriority.Urgent:
                    lblDetailPriority.ForeColor = Color.DarkRed;
                    lblDetailPriority.Font = new Font(lblDetailPriority.Font, FontStyle.Bold);
                    break;
                case EventPriority.High:
                    lblDetailPriority.ForeColor = Color.OrangeRed;
                    break;
                case EventPriority.Medium:
                    lblDetailPriority.ForeColor = Color.Black;
                    break;
                case EventPriority.Low:
                    lblDetailPriority.ForeColor = Color.Gray;
                    break;
            }

            pnlEventDetails.Visible = true;
        }

        private void ClearEventDetails()
        {
            lblDetailTitle.Text = "Select an event to view details";
            lblDetailDate.Text = "";
            lblDetailTime.Text = "";
            lblDetailCategory.Text = "";
            lblDetailLocation.Text = "";
            lblDetailPriority.Text = "";
            lblDetailOrganizer.Text = "";
            txtDetailDescription.Text = "";
            pnlEventDetails.Visible = false;
        }

        // ===== RECOMMENDATION CLICK =====

        private void lstRecommendations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRecommendations.SelectedIndex >= 0 &&
                lstRecommendations.SelectedIndex < recommendedEvents.Count)
            {
                Event selectedEvent = recommendedEvents[lstRecommendations.SelectedIndex];

                // Find and select this event in the main list
                foreach (ListViewItem item in lstEvents.Items)
                {
                    if (item.Tag is Event evt && evt.EventId == selectedEvent.EventId)
                    {
                        item.Selected = true;
                        item.EnsureVisible();
                        break;
                    }
                }
            }
        }

        // ===== FORM EVENTS =====

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LocalEventsForm_Load(object sender, EventArgs e)
        {
            // Initial load is handled in LoadInitialData()
        }

        // Allow pressing Enter in search box to trigger search
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                PerformSearch();
                e.Handled = true;
            }
        }

        // Auto-search when category changes
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Auto-search when category changes
            // Uncomment if you want this behavior
            // PerformSearch();
        }

        // Toggle date picker enabled state
        private void chkUseDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpEventDate.Enabled = chkUseDate.Checked;
        }
    }
}