using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Data;

namespace MunicipalServicesApp.Forms
{
    public partial class ReportIssuesForm : Form
    {
        private readonly List<string> attachedFiles = new List<string>();
        private int reportCount = 0;

        // Add location button fields
        private Button btnUseMyLocation;
        private Button btnOpenMap;

        public ReportIssuesForm()
        {
            InitializeComponent();
            AddLocationButtons(); // Create location buttons
            LoadCategories();
            CustomizeForm();
            SetupProgressBar();
            SetupEventHandlers();
        }

        private void AddLocationButtons()
        {
            // Create Use My Location button
            btnUseMyLocation = new Button()
            {
                Name = "btnUseMyLocation",
                Text = "📍 My Location",
                Size = new Size(110, 27),
                Location = new Point(txtLocation.Location.X + txtLocation.Width - 185, txtLocation.Location.Y),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            btnUseMyLocation.FlatAppearance.BorderSize = 0;
            btnUseMyLocation.Click += btnUseMyLocation_Click;

            // Create Open Map button  
            btnOpenMap = new Button()
            {
                Name = "btnOpenMap",
                Text = "🗺️ Map",
                Size = new Size(70, 27),
                Location = new Point(btnUseMyLocation.Location.X + btnUseMyLocation.Width + 5, txtLocation.Location.Y),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            btnOpenMap.FlatAppearance.BorderSize = 0;
            btnOpenMap.Click += btnOpenMap_Click;

            // Add buttons to the form
            this.Controls.Add(btnUseMyLocation);
            this.Controls.Add(btnOpenMap);

            // Make location textbox smaller to fit buttons
            txtLocation.Width = txtLocation.Width - 190;
        }

        private void SetupProgressBar()
        {
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Visible = true;
            UpdateProgressBar();
        }

        private void SetupEventHandlers()
        {
            txtLocation.TextChanged += AnyFieldChanged;
            rtbDescription.TextChanged += AnyFieldChanged;
            cmbCategory.SelectedIndexChanged += AnyFieldChanged;
        }

        private void AnyFieldChanged(object sender, EventArgs e) => UpdateProgressBar();

        private void UpdateProgressBar()
        {
            int progress = 0;

            if (!string.IsNullOrWhiteSpace(txtLocation.Text))
                progress += 33;

            if (cmbCategory.SelectedIndex > 0)
                progress += 33;

            if (!string.IsNullOrWhiteSpace(rtbDescription.Text))
                progress += 34;

            if (progress < progressBar.Minimum) progress = progressBar.Minimum;
            if (progress > progressBar.Maximum) progress = progressBar.Maximum;

            progressBar.Value = progress;
        }

        private void LoadCategories()
        {
            var categories = IssueDataManager.GetCategories();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("-- Select Category --");
            foreach (var category in categories)
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void CustomizeForm()
        {
            var toolTip = new ToolTip();
            toolTip.IsBalloon = true;
            toolTip.SetToolTip(txtLocation, "Enter the specific location of the issue");
            toolTip.SetToolTip(btnUseMyLocation, "Automatically detect your current location");
            toolTip.SetToolTip(btnOpenMap, "Open map to select a location");
            toolTip.SetToolTip(cmbCategory, "Select the category that best describes the issue");
            toolTip.SetToolTip(rtbDescription, "Provide detailed information about the issue");
            toolTip.SetToolTip(btnAttachFile, "Attach photos or documents (PDF, JPG, PNG, etc.)");
            toolTip.SetToolTip(btnRemoveAttachment, "Remove selected attachment from the list");
            toolTip.SetToolTip(btnViewAttachment, "Open and view the selected attachment");
            toolTip.SetToolTip(btnClearForm, "Clear all form fields and start over");
            toolTip.SetToolTip(btnSubmit, "Submit your report to the municipality");

            reportCount = IssueDataManager.Instance.GetIssueCount();
            UpdateEncouragementMessage();
            UpdateAttachmentButtons();
        }

        #region Location Features

        private void btnUseMyLocation_Click(object sender, EventArgs e)
        {
            try
            {
                // Show loading message
                btnUseMyLocation.Text = "📍 Getting...";
                btnUseMyLocation.Enabled = false;
                Application.DoEvents();

                // Simulate getting user's location
                string detectedLocation = GetUserLocation();

                if (!string.IsNullOrEmpty(detectedLocation))
                {
                    txtLocation.Text = detectedLocation;
                    txtLocation.ForeColor = Color.Black;

                    MessageBox.Show($"Location detected: {detectedLocation}\n\nYou can edit this if it's not accurate.",
                                  "Location Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Unable to detect your location. Please enter it manually.",
                                  "Location Detection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error detecting location: {ex.Message}",
                              "Location Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUseMyLocation.Text = "📍 My Location";
                btnUseMyLocation.Enabled = true;
            }
        }

        private void btnOpenMap_Click(object sender, EventArgs e)
        {
            try
            {
                // Get current location text or use default
                string searchLocation = string.IsNullOrWhiteSpace(txtLocation.Text)
                    ? "Johannesburg, South Africa"
                    : txtLocation.Text;

                // Encode the location for URL
                string encodedLocation = Uri.EscapeDataString(searchLocation);

                // Create map URLs
                string googleMapsUrl = $"https://www.google.com/maps/search/{encodedLocation}";
                string openStreetMapUrl = $"https://www.openstreetmap.org/search?query={encodedLocation}";

                // Ask user which map service to use
                DialogResult result = MessageBox.Show(
                    $"Select a location on the map for: {searchLocation}\n\n" +
                    "Click 'Yes' for Google Maps\n" +
                    "Click 'No' for OpenStreetMap\n" +
                    "Click 'Cancel' to abort",
                    "Choose Map Service",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                string mapUrl = "";
                if (result == DialogResult.Yes)
                    mapUrl = googleMapsUrl;
                else if (result == DialogResult.No)
                    mapUrl = openStreetMapUrl;
                else
                    return; // User cancelled

                // Open the map in default browser
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = mapUrl,
                    UseShellExecute = true
                };
                Process.Start(psi);

                // Show instructions
                MessageBox.Show(
                    "Map Instructions:\n\n" +
                    "1. Find the exact location of the issue on the map\n" +
                    "2. Copy the address or coordinates\n" +
                    "3. Come back and paste it in the location field\n" +
                    "4. Or manually type the address you see\n\n" +
                    "Tip: Right-click on the map location to copy address!",
                    "Map Usage Instructions",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening map: {ex.Message}",
                              "Map Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetUserLocation()
        {
            try
            {
                // Simulate different locations based on time (for demo purposes)
                var random = new Random();
                string[] sampleLocations = {
                    "123 Main Street, Johannesburg, Gauteng",
                    "Corner of Nelson Mandela Square, Sandton",
                    "456 Commissioner Street, Johannesburg CBD",
                    "789 Jan Smuts Avenue, Rosebank, Johannesburg",
                    "321 Rivonia Road, Sandton, Gauteng",
                    "654 Oxford Road, Rosebank, Johannesburg"
                };

                // Simulate detection delay
                System.Threading.Thread.Sleep(1500);

                // Return a random location (in real app, this would be the actual detected location)
                return sampleLocations[random.Next(sampleLocations.Length)];
            }
            catch
            {
                return ""; // Location detection failed
            }
        }

        private bool IsValidLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return false;

            // Basic validation - location should have some meaningful content
            return location.Trim().Length >= 5;
        }

        #endregion

        #region File Attachment Functionality

        private void btnAttachFile_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select files to attach";
                openFileDialog.Filter =
                    "Image files (*.jpg, *.jpeg, *.png, *.gif)|*.jpg;*.jpeg;*.png;*.gif|" +
                    "Documents (*.pdf, *.doc, *.docx)|*.pdf;*.doc;*.docx|" +
                    "All files (*.*)|*.*";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    int filesAdded = 0;
                    foreach (string fileName in openFileDialog.FileNames)
                    {
                        var fileInfo = new FileInfo(fileName);
                        if (fileInfo.Length > 5 * 1024 * 1024)
                        {
                            MessageBox.Show(
                                $"File '{fileInfo.Name}' is too large. Maximum file size is 5MB.",
                                "File Too Large",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            continue;
                        }

                        if (!attachedFiles.Contains(fileName))
                        {
                            attachedFiles.Add(fileName);
                            lstAttachedFiles.Items.Add(Path.GetFileName(fileName));
                            filesAdded++;
                        }
                        else
                        {
                            MessageBox.Show(
                                $"File '{Path.GetFileName(fileName)}' is already attached.",
                                "Duplicate File",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }

                    if (filesAdded > 0)
                    {
                        UpdateAttachmentButtons();
                        UpdateAttachmentLabel();

                        // Auto-select the first item if nothing is selected
                        if (lstAttachedFiles.SelectedIndex == -1 && lstAttachedFiles.Items.Count > 0)
                        {
                            lstAttachedFiles.SelectedIndex = 0;
                        }

                        MessageBox.Show(
                            $"{filesAdded} file(s) attached successfully.",
                            "Files Attached",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnRemoveAttachment_Click(object sender, EventArgs e)
        {
            if (lstAttachedFiles.SelectedIndex >= 0 && lstAttachedFiles.SelectedIndex < attachedFiles.Count)
            {
                int selectedIndex = lstAttachedFiles.SelectedIndex;
                string selectedFileName = lstAttachedFiles.SelectedItem.ToString();

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to remove '{selectedFileName}'?",
                    "Confirm Removal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        attachedFiles.RemoveAt(selectedIndex);
                        lstAttachedFiles.Items.RemoveAt(selectedIndex);

                        UpdateAttachmentButtons();
                        UpdateAttachmentLabel();

                        MessageBox.Show($"'{selectedFileName}' has been removed successfully.",
                                      "File Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error removing file: {ex.Message}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a file to remove.", "No File Selected",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnViewAttachment_Click(object sender, EventArgs e)
        {
            if (lstAttachedFiles.SelectedIndex >= 0 && lstAttachedFiles.SelectedIndex < attachedFiles.Count)
            {
                try
                {
                    int selectedIndex = lstAttachedFiles.SelectedIndex;
                    string filePath = attachedFiles[selectedIndex];
                    string fileName = Path.GetFileName(filePath);

                    if (!File.Exists(filePath))
                    {
                        MessageBox.Show($"File '{fileName}' not found. It may have been moved or deleted.",
                                      "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        DialogResult removeResult = MessageBox.Show(
                            $"Would you like to remove '{fileName}' from the attachment list?",
                            "Remove Missing File",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (removeResult == DialogResult.Yes)
                        {
                            attachedFiles.RemoveAt(selectedIndex);
                            lstAttachedFiles.Items.RemoveAt(selectedIndex);
                            UpdateAttachmentButtons();
                            UpdateAttachmentLabel();
                        }
                        return;
                    }

                    ProcessStartInfo psi = new ProcessStartInfo()
                    {
                        FileName = filePath,
                        UseShellExecute = true,
                        Verb = "open"
                    };

                    Process.Start(psi);

                    MessageBox.Show($"Opening '{fileName}'...", "File Opening",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    MessageBox.Show($"No application is associated with this file type.\n\nError: {ex.Message}",
                                  "Cannot Open File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unable to open file: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a file to view.", "No File Selected",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lstAttachedFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAttachmentButtons();
        }

        private void lstAttachedFiles_DoubleClick(object sender, EventArgs e)
        {
            if (lstAttachedFiles.SelectedIndex >= 0)
            {
                btnViewAttachment_Click(sender, e);
            }
        }

        private void UpdateAttachmentButtons()
        {
            bool hasSelection = lstAttachedFiles.SelectedIndex >= 0 && lstAttachedFiles.Items.Count > 0;

            btnRemoveAttachment.Enabled = hasSelection;
            btnViewAttachment.Enabled = hasSelection;

            if (hasSelection)
            {
                btnRemoveAttachment.BackColor = Color.FromArgb(231, 76, 60);
                btnViewAttachment.BackColor = Color.FromArgb(39, 174, 96);
                btnRemoveAttachment.Cursor = Cursors.Hand;
                btnViewAttachment.Cursor = Cursors.Hand;
            }
            else
            {
                btnRemoveAttachment.BackColor = Color.FromArgb(149, 165, 166);
                btnViewAttachment.BackColor = Color.FromArgb(149, 165, 166);
                btnRemoveAttachment.Cursor = Cursors.Default;
                btnViewAttachment.Cursor = Cursors.Default;
            }

            btnRemoveAttachment.Invalidate();
            btnViewAttachment.Invalidate();
        }

        private void UpdateAttachmentLabel()
        {
            lblAttachments.Text = attachedFiles.Count == 0
                ? "Attachments (Optional)"
                : $"Attachments ({attachedFiles.Count} file(s))";
        }

        #endregion

        #region Form Actions

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all form data? This action cannot be undone.",
                "Confirm Clear Form",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ClearForm();
                MessageBox.Show("Form has been cleared successfully.", "Form Cleared",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var newIssue = new Issue
            {
                Location = txtLocation.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString(),
                Description = rtbDescription.Text.Trim(),
                AttachedFiles = new List<string>(attachedFiles)
            };

            IssueDataManager.Instance.AddIssue(newIssue);

            reportCount++;
            UpdateEncouragementMessage();

            ShowSuccessSummary(newIssue);

            ClearForm();
            UpdateProgressBar();
        }

        private bool ValidateForm()
        {
            string errorMessage = "";

            if (!IsValidLocation(txtLocation.Text))
                errorMessage += "• Location is required\n";

            if (cmbCategory.SelectedIndex <= 0)
                errorMessage += "• Please select a category\n";

            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
                errorMessage += "• Description is required\n";
            else if (rtbDescription.Text.Length < 10)
                errorMessage += "• Description must be at least 10 characters\n";

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(
                    "Please correct the following errors:\n\n" + errorMessage,
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtLocation.Clear();
            cmbCategory.SelectedIndex = 0;
            rtbDescription.Clear();
            lstAttachedFiles.Items.Clear();
            attachedFiles.Clear();
            UpdateAttachmentLabel();
            UpdateAttachmentButtons();
            UpdateProgressBar();
            txtLocation.Focus();
        }

        private void ShowSuccessSummary(Issue issue)
        {
            string reportId = issue.IssueId.Substring(0, 8);

            string attachmentsList = attachedFiles.Count > 0
                ? string.Join("\n", attachedFiles.Select(f => $"   • {Path.GetFileName(f)}"))
                : "   • None";

            string successMessage = $@"✅ REPORT SUBMITTED SUCCESSFULLY

Report ID: {reportId}
Submission Time: {DateTime.Now:dddd, MMMM dd, yyyy 'at' hh:mm:ss tt}

REPORT DETAILS:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

📍 Location: {issue.Location}
📂 Category: {issue.Category}
📅 Status: {issue.Status}

📝 Description:
{issue.Description}

📎 Attachments: {attachedFiles.Count} file(s)
{attachmentsList}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

NEXT STEPS:
• Your report has been assigned ID: {reportId}
• You will receive email updates at your registered address
• Expected response time: 2-5 business days
• For urgent matters, call: (555) 123-CITY

Thank you for helping improve our community!";

            Form summaryForm = new Form()
            {
                Text = "Report Submitted Successfully",
                Size = new Size(600, 500),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };

            RichTextBox messageBox = new RichTextBox()
            {
                Text = successMessage,
                Font = new Font("Segoe UI", 10F),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Size = new Size(560, 380),
                Location = new Point(20, 20),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            Button closeButton = new Button()
            {
                Text = "✅ Close",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(120, 40),
                Location = new Point(240, 420),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (s, e) => summaryForm.Close();

            summaryForm.Controls.Add(messageBox);
            summaryForm.Controls.Add(closeButton);

            summaryForm.ShowDialog(this);
        }

        private void UpdateEncouragementMessage()
        {
            if (reportCount == 0)
                lblEncouragement.Text = "Be the first to help improve our community!";
            else if (reportCount == 1)
                lblEncouragement.Text = "You've made 1 report - Great start!";
            else
                lblEncouragement.Text = $"You've made {reportCount} reports - You're making a difference!";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}