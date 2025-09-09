using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp.Forms
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            CustomizeForm();
        }

        private void CustomizeForm()
        {
            this.Text = "Municipal Services Portal";

            // Enhanced tooltips for better user experience
            ToolTip toolTip = new ToolTip();
            toolTip.IsBalloon = true;
            toolTip.ToolTipTitle = "Help";

            toolTip.SetToolTip(btnReportIssues, "Click to report a new issue in your area\n(Potholes, streetlights, water issues, etc.)");
            toolTip.SetToolTip(btnLocalEvents, "Coming Soon - View local events and announcements\n(Community meetings, road closures, etc.)");
            toolTip.SetToolTip(btnServiceStatus, "Coming Soon - Check the status of your service requests\n(Track progress of your reports)");
            toolTip.SetToolTip(btnUserGuide, "Click for detailed instructions on how to use this application");
            toolTip.SetToolTip(btnExit, "Close the application safely");
            toolTip.SetToolTip(lblDateTime, "Current date and time - updates automatically");
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            // Initialize date/time display
            UpdateDateTime();

            // Start the timer for real-time clock
            timer.Start();

            // Welcome message for first-time users
            ShowWelcomeMessage();

            // Set up resize event handler for responsive layout
            this.Resize += MainMenuForm_Resize;

            // Initial layout adjustment
            AdjustLayoutForResize();
        }

        private void MainMenuForm_Resize(object sender, EventArgs e)
        {
            AdjustLayoutForResize();
        }

        private void AdjustLayoutForResize()
        {
            // Adjust date/time label position to stay in top-right
            if (lblDateTime != null && pnlHeader != null)
            {
                lblDateTime.Location = new Point(
                    pnlHeader.Width - lblDateTime.Width - 20,
                    lblDateTime.Location.Y
                );
            }

            // Adjust version label position to stay in bottom-right
            if (lblVersion != null && pnlFooter != null)
            {
                lblVersion.Location = new Point(
                    pnlFooter.Width - lblVersion.Width - 15,
                    lblVersion.Location.Y
                );
            }
        }

        private void ShowWelcomeMessage()
        {
            // Show a brief welcome message on first load
            string welcomeMsg = "Welcome to the Municipal Services Portal!\n\n" +
                              "• Report municipal issues quickly and easily\n" +
                              "• Track service requests (coming soon)\n" +
                              "• Stay updated with local events (coming soon)\n\n" +
                              "Click 'User Guide' for detailed help.";

            MessageBox.Show(welcomeMsg, "Welcome!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy\nHH:mm:ss");
        }

        private void btnUserGuide_Click(object sender, EventArgs e)
        {
            string guideMessage = @"Municipal Services Portal - User Guide

📋 GETTING STARTED:
• This application helps you access municipal services
• Currently, only the 'Report Issues' feature is active

🔧 REPORT ISSUES:
• Click the blue 'Report Issues' button
• Fill out the form with your issue details
• Include location, category, and description
• Submit to create a service request

📅 COMING SOON:
• Local Events & Announcements
• Service Request Status Tracking

💡 TIPS:
• Be specific when describing issues
• Include your contact information
• Take photos if possible (when feature available)
• Keep your reference number for tracking

❓ SUPPORT:
• Email: municipal.services@city.gov
• Phone: (555) 123-CITY
• Office Hours: Mon-Fri, 8:00 AM - 5:00 PM

Press OK to continue using the application.";

            MessageBox.Show(guideMessage, "User Guide - Municipal Services Portal",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReportIssues_Click_1(object sender, EventArgs e)
        {
            try
            {
                ReportIssuesForm reportForm = new ReportIssuesForm();
                this.Hide();
                DialogResult result = reportForm.ShowDialog();
                this.Show();

                // Refresh the main form when returning
                this.BringToFront();
                this.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Report Issues form:\n{ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Show();
            }
        }

        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is coming in a future update!\n\n" +
                          "The Local Events & Announcements section will include:\n" +
                          "• Community meetings and town halls\n" +
                          "• Road closures and construction updates\n" +
                          "• Municipal announcements\n" +
                          "• Public event calendars\n\n" +
                          "Stay tuned for updates!",
                          "Feature Coming Soon",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnServiceStatus_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is coming in a future update!\n\n" +
                          "The Service Request Status section will include:\n" +
                          "• Track your submitted reports\n" +
                          "• View progress updates\n" +
                          "• See estimated completion times\n" +
                          "• Receive notifications\n\n" +
                          "Stay tuned for updates!",
                          "Feature Coming Soon",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            ExitApplication();
        }

        private void ExitApplication()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the Municipal Services Portal?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2); // Default to "No"

            if (result == DialogResult.Yes)
            {
                // Stop the timer before closing
                timer.Stop();
                Application.Exit();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to exit the Municipal Services Portal?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    // Stop the timer before closing
                    timer.Stop();
                }
            }
            base.OnFormClosing(e);
        }

        // Additional helper method for future enhancements
        private void RefreshDateTime()
        {
            // This method can be called if you need to manually refresh the time
            UpdateDateTime();
        }

        // Method to handle potential errors gracefully
        private void HandleError(string operation, Exception ex)
        {
            string errorMessage = $"An error occurred during {operation}:\n\n{ex.Message}\n\n" +
                                 "If this problem persists, please contact support at:\n" +
                                 "municipal.services@city.gov";

            MessageBox.Show(errorMessage, "Application Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}