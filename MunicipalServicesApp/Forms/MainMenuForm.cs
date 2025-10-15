using System;
using System.Drawing;
using System.Windows.Forms;
using MunicipalServicesApp.Data;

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

            
            ToolTip toolTip = new ToolTip();
            toolTip.IsBalloon = true;
            toolTip.ToolTipTitle = "Help";

            toolTip.SetToolTip(btnReportIssues, "Click to report a new issue in your area\n(Potholes, streetlights, water issues, etc.)");
            toolTip.SetToolTip(btnLocalEvents, "View local events and announcements\n(Community meetings, road closures, etc.)");
            toolTip.SetToolTip(btnServiceStatus, "Coming Soon - Check the status of your service requests\n(Track progress of your reports)");
            toolTip.SetToolTip(btnUserGuide, "Click for detailed instructions on how to use this application");
            toolTip.SetToolTip(btnExit, "Close the application safely");
            toolTip.SetToolTip(lblDateTime, "Current date and time - updates automatically");
        }
        public void UpdateCommunityProgress()
        {
            // Get total reports from data manager
            int totalReports = IssueDataManager.Instance.GetIssueCount();

            
            int monthlyGoal = 500;

            
            communityProgressBar.Value = Math.Min(totalReports, monthlyGoal);

            
            double percentage = (totalReports / (double)monthlyGoal) * 100;

            
            lblCommunityStats.Text = $"{totalReports} / {monthlyGoal} reports ({percentage:F1}%)";

            
            if (totalReports >= monthlyGoal)
            {
                lblCommunityStats.ForeColor = Color.FromArgb(39, 174, 96); 
                lblCommunityStats.Text = $"{totalReports} / {monthlyGoal} - Monthly Goal Achieved! 🎉";
            }
            else if (totalReports >= monthlyGoal * 0.75)
            {
                lblCommunityStats.ForeColor = Color.FromArgb(52, 152, 219); 
                lblCommunityStats.Text += " - Almost there!";
            }
            else if (totalReports >= monthlyGoal * 0.5)
            {
                lblCommunityStats.ForeColor = Color.FromArgb(243, 156, 18); 
                lblCommunityStats.Text += " - Halfway to goal";
            }
            else
            {
                lblCommunityStats.ForeColor = Color.FromArgb(127, 140, 141); 
            }
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
           
            UpdateDateTime();

            
            timer.Start();

            
            ShowWelcomeMessage();

           
            this.Resize += MainMenuForm_Resize;

            
            AdjustLayoutForResize();

            UpdateCommunityProgress();
        }

        private void MainMenuForm_Resize(object sender, EventArgs e)
        {
            AdjustLayoutForResize();
        }

        private void AdjustLayoutForResize()
        {
           
            if (lblDateTime != null && pnlHeader != null)
            {
                lblDateTime.Location = new Point(
                    pnlHeader.Width - lblDateTime.Width - 20,
                    lblDateTime.Location.Y
                );
            }

            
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

                // UPDATE COMMUNITY PROGRESS AFTER RETURNING
                UpdateCommunityProgress();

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
            try
            {
                LocalEventsForm eventsForm = new LocalEventsForm();
                this.Hide();
                DialogResult result = eventsForm.ShowDialog();
                this.Show();
                this.BringToFront();
                this.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Local Events form:\n{ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Show();
            }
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
                MessageBoxDefaultButton.Button2); 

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

       
        private void RefreshDateTime()
        {
            
            UpdateDateTime();
        }

        
        private void HandleError(string operation, Exception ex)
        {
            string errorMessage = $"An error occurred during {operation}:\n\n{ex.Message}\n\n" +
                                 "If this problem persists, please contact support at:\n" +
                                 "municipal.services@city.gov";

            MessageBox.Show(errorMessage, "Application Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    //GeeksforGeeks (2022) C# ProgressBar Control. Available at: https://www.geeksforgeeks.org/c-sharp-progressbar-control/
    //(Accessed: 1 September 2025).

   // GeeksforGeeks(2023) C# | Windows Forms Basics. Available at: https://www.geeksforgeeks.org/c-sharp-windows-forms/
 //(Accessed: 1 September 2025).
}