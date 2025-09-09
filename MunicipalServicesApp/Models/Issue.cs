using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Models
{
    /// <summary>
    /// Represents a reported issue in the municipal services system
    /// </summary>
    public class Issue
    {
        // Properties - these are like variables that belong to each Issue object

        /// <summary>
        /// Unique identifier for the issue
        /// </summary>
        public string IssueId { get; set; }

        /// <summary>
        /// Location where the issue was reported
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Category of the issue (e.g., Roads, Water, Electricity)
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Detailed description of the issue
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// List of file paths for attached media (images/documents)
        /// </summary>
        public List<string> AttachedFiles { get; set; }

        /// <summary>
        /// Date and time when the issue was reported
        /// </summary>
        public DateTime ReportedDate { get; set; }

        /// <summary>
        /// Current status of the issue (e.g., Pending, In Progress, Resolved)
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Constructor - this runs when we create a new Issue
        /// </summary>
        public Issue()
        {
            // Generate a unique ID for this issue
            IssueId = Guid.NewGuid().ToString();

            // Initialize the list of attached files as empty
            AttachedFiles = new List<string>();

            // Set the reported date to right now
            ReportedDate = DateTime.Now;

            // Set default status
            Status = "Pending";
        }

        /// <summary>
        /// Override ToString to provide a readable representation of the issue
        /// </summary>
        public override string ToString()
        {
            return $"Issue #{IssueId.Substring(0, 8)} - {Category} at {Location}";
        }
    }
}