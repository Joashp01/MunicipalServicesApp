using System;
using System.Collections.Generic;
using System.Linq;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Data
{
    /// <summary>
    /// Manages all issue data in the application
    /// Think of this as a filing cabinet for all reported issues
    /// </summary>
    public class IssueDataManager
    {
        // This list will store all our issues - like a database in memory
        private List<Issue> issues;

        // Static instance for singleton pattern (we only need one data manager)
        private static IssueDataManager instance;

        /// <summary>
        /// Private constructor - prevents creating multiple instances
        /// </summary>
        private IssueDataManager()
        {
            issues = new List<Issue>();
        }

        /// <summary>
        /// Gets the single instance of IssueDataManager
        /// </summary>
        public static IssueDataManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new IssueDataManager();
                }
                return instance;
            }
        }

        /// <summary>
        /// Adds a new issue to our collection
        /// </summary>
        /// <param name="issue">The issue to add</param>
        public void AddIssue(Issue issue)
        {
            if (issue != null)
            {
                issues.Add(issue);
            }
        }

        /// <summary>
        /// Gets all issues
        /// </summary>
        /// <returns>List of all issues</returns>
        public List<Issue> GetAllIssues()
        {
            return new List<Issue>(issues); // Return a copy to prevent external modification
        }

        /// <summary>
        /// Gets an issue by its ID
        /// </summary>
        /// <param name="issueId">The ID to search for</param>
        /// <returns>The issue if found, null otherwise</returns>
        public Issue GetIssueById(string issueId)
        {
            return issues.FirstOrDefault(i => i.IssueId == issueId);
        }

        /// <summary>
        /// Gets issues by category
        /// </summary>
        /// <param name="category">The category to filter by</param>
        /// <returns>List of issues in that category</returns>
        public List<Issue> GetIssuesByCategory(string category)
        {
            return issues.Where(i => i.Category == category).ToList();
        }

        /// <summary>
        /// Updates an existing issue
        /// </summary>
        /// <param name="updatedIssue">The issue with updated information</param>
        /// <returns>True if update was successful, false otherwise</returns>
        public bool UpdateIssue(Issue updatedIssue)
        {
            var existingIssue = GetIssueById(updatedIssue.IssueId);
            if (existingIssue != null)
            {
                // Update the properties
                existingIssue.Location = updatedIssue.Location;
                existingIssue.Category = updatedIssue.Category;
                existingIssue.Description = updatedIssue.Description;
                existingIssue.AttachedFiles = updatedIssue.AttachedFiles;
                existingIssue.Status = updatedIssue.Status;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Deletes an issue by ID
        /// </summary>
        /// <param name="issueId">The ID of the issue to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        public bool DeleteIssue(string issueId)
        {
            var issue = GetIssueById(issueId);
            if (issue != null)
            {
                return issues.Remove(issue);
            }
            return false;
        }

        /// <summary>
        /// Gets the total count of issues
        /// </summary>
        /// <returns>Number of issues</returns>
        public int GetIssueCount()
        {
            return issues.Count;
        }

        /// <summary>
        /// GeeksforGeeks (2022) CRUD Operations in C# with List Collection. Available at: https://www.geeksforgeeks.org/crud-operations-in-c-sharp/
        ///(Accessed: 1 September 2025).
        /// Gets available categories (you can expand this list)
        /// </summary>
        /// <returns>List of category names</returns>
        public static List<string> GetCategories()
        {
            return new List<string>
            {
                "Sanitation",
                "Roads",
                "Utilities",
                "Water",
                "Electricity",
                "Street Lights",
                "Sewage",
                "Parks and Recreation",
                "Other"
            };
        }
    }
}

