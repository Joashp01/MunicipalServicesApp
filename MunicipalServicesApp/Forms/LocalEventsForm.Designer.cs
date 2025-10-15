namespace MunicipalServicesApp.Forms
{
    partial class LocalEventsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnBackTop = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.chkUseDate = new System.Windows.Forms.CheckBox();
            this.dtpEventDate = new System.Windows.Forms.DateTimePicker();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.pnlQuickFilters = new System.Windows.Forms.Panel();
            this.lblQuickFilters = new System.Windows.Forms.Label();
            this.btnShowUpcoming = new System.Windows.Forms.Button();
            this.btnShowHighPriority = new System.Windows.Forms.Button();
            this.btnShowToday = new System.Windows.Forms.Button();
            this.btnShowThisWeek = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lstEvents = new System.Windows.Forms.ListView();
            this.colTitle = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCategory = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colLocation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblResultCount = new System.Windows.Forms.Label();
            this.pnlEventDetails = new System.Windows.Forms.Panel();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblDetailDate = new System.Windows.Forms.Label();
            this.lblDetailTime = new System.Windows.Forms.Label();
            this.lblDetailCategory = new System.Windows.Forms.Label();
            this.lblDetailLocation = new System.Windows.Forms.Label();
            this.lblDetailPriority = new System.Windows.Forms.Label();
            this.lblDetailOrganizer = new System.Windows.Forms.Label();
            this.lblDescriptionTitle = new System.Windows.Forms.Label();
            this.txtDetailDescription = new System.Windows.Forms.TextBox();
            this.pnlRecommendations = new System.Windows.Forms.Panel();
            this.lblRecommendationsTitle = new System.Windows.Forms.Label();
            this.lblRecommendationsSubtitle = new System.Windows.Forms.Label();
            this.lstRecommendations = new System.Windows.Forms.ListBox();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.lblTotalEvents = new System.Windows.Forms.Label();
            this.lblUpcomingEvents = new System.Windows.Forms.Label();
            this.lblSearchHistory = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlQuickFilters.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlEventDetails.SuspendLayout();
            this.pnlRecommendations.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlHeader.Controls.Add(this.btnBackTop);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1867, 98);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnBackTop
            // 
            this.btnBackTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnBackTop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackTop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackTop.ForeColor = System.Drawing.Color.White;
            this.btnBackTop.Location = new System.Drawing.Point(1640, 25);
            this.btnBackTop.Margin = new System.Windows.Forms.Padding(4);
            this.btnBackTop.Name = "btnBackTop";
            this.btnBackTop.Size = new System.Drawing.Size(200, 49);
            this.btnBackTop.TabIndex = 3;
            this.btnBackTop.Text = "← Back to Menu";
            this.btnBackTop.UseVisualStyleBackColor = false;
            this.btnBackTop.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(27, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(493, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Local Events & Announcements";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            this.lblSubtitle.Location = new System.Drawing.Point(31, 64);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(410, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Stay informed about community events and updates";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlSearch.Controls.Add(this.lblSearchTitle);
            this.pnlSearch.Controls.Add(this.lblCategory);
            this.pnlSearch.Controls.Add(this.cmbCategory);
            this.pnlSearch.Controls.Add(this.chkUseDate);
            this.pnlSearch.Controls.Add(this.dtpEventDate);
            this.pnlSearch.Controls.Add(this.lblKeyword);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.btnClearFilters);
            this.pnlSearch.Location = new System.Drawing.Point(27, 123);
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(1200, 160);
            this.pnlSearch.TabIndex = 1;
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSearchTitle.Location = new System.Drawing.Point(20, 12);
            this.lblSearchTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(164, 28);
            this.lblSearchTitle.TabIndex = 0;
            this.lblSearchTitle.Text = "🔍 Search Filter";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategory.Location = new System.Drawing.Point(20, 55);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(72, 20);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(20, 80);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(265, 28);
            this.cmbCategory.TabIndex = 2;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // chkUseDate
            // 
            this.chkUseDate.AutoSize = true;
            this.chkUseDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkUseDate.Location = new System.Drawing.Point(313, 55);
            this.chkUseDate.Margin = new System.Windows.Forms.Padding(4);
            this.chkUseDate.Name = "chkUseDate";
            this.chkUseDate.Size = new System.Drawing.Size(123, 24);
            this.chkUseDate.TabIndex = 3;
            this.chkUseDate.Text = "Filter by Date:";
            this.chkUseDate.UseVisualStyleBackColor = true;
            this.chkUseDate.CheckedChanged += new System.EventHandler(this.chkUseDate_CheckedChanged);
            // 
            // dtpEventDate
            // 
            this.dtpEventDate.Enabled = false;
            this.dtpEventDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpEventDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEventDate.Location = new System.Drawing.Point(313, 80);
            this.dtpEventDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpEventDate.Name = "dtpEventDate";
            this.dtpEventDate.Size = new System.Drawing.Size(265, 27);
            this.dtpEventDate.TabIndex = 4;
            // 
            // lblKeyword
            // 
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKeyword.Location = new System.Drawing.Point(607, 55);
            this.lblKeyword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(118, 20);
            this.lblKeyword.TabIndex = 5;
            this.lblKeyword.Text = "Keyword Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(607, 80);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(332, 27);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(967, 74);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(107, 37);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearFilters.ForeColor = System.Drawing.Color.White;
            this.btnClearFilters.Location = new System.Drawing.Point(1080, 74);
            this.btnClearFilters.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(107, 37);
            this.btnClearFilters.TabIndex = 8;
            this.btnClearFilters.Text = "Clear";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.btnClearFilters_Click);
            // 
            // pnlQuickFilters
            // 
            this.pnlQuickFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlQuickFilters.Controls.Add(this.lblQuickFilters);
            this.pnlQuickFilters.Controls.Add(this.btnShowUpcoming);
            this.pnlQuickFilters.Controls.Add(this.btnShowHighPriority);
            this.pnlQuickFilters.Controls.Add(this.btnShowToday);
            this.pnlQuickFilters.Controls.Add(this.btnShowThisWeek);
            this.pnlQuickFilters.Location = new System.Drawing.Point(1253, 123);
            this.pnlQuickFilters.Margin = new System.Windows.Forms.Padding(4);
            this.pnlQuickFilters.Name = "pnlQuickFilters";
            this.pnlQuickFilters.Size = new System.Drawing.Size(587, 160);
            this.pnlQuickFilters.TabIndex = 2;
            // 
            // lblQuickFilters
            // 
            this.lblQuickFilters.AutoSize = true;
            this.lblQuickFilters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblQuickFilters.Location = new System.Drawing.Point(20, 12);
            this.lblQuickFilters.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuickFilters.Name = "lblQuickFilters";
            this.lblQuickFilters.Size = new System.Drawing.Size(152, 28);
            this.lblQuickFilters.TabIndex = 0;
            this.lblQuickFilters.Text = "⚡ Quick View";
            // 
            // btnShowUpcoming
            // 
            this.btnShowUpcoming.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnShowUpcoming.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowUpcoming.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnShowUpcoming.ForeColor = System.Drawing.Color.White;
            this.btnShowUpcoming.Location = new System.Drawing.Point(20, 55);
            this.btnShowUpcoming.Margin = new System.Windows.Forms.Padding(4);
            this.btnShowUpcoming.Name = "btnShowUpcoming";
            this.btnShowUpcoming.Size = new System.Drawing.Size(267, 43);
            this.btnShowUpcoming.TabIndex = 1;
            this.btnShowUpcoming.Text = "📅 Upcoming Events";
            this.btnShowUpcoming.UseVisualStyleBackColor = false;
            this.btnShowUpcoming.Click += new System.EventHandler(this.btnShowUpcoming_Click);
            // 
            // btnShowHighPriority
            // 
            this.btnShowHighPriority.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnShowHighPriority.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowHighPriority.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnShowHighPriority.ForeColor = System.Drawing.Color.White;
            this.btnShowHighPriority.Location = new System.Drawing.Point(300, 55);
            this.btnShowHighPriority.Margin = new System.Windows.Forms.Padding(4);
            this.btnShowHighPriority.Name = "btnShowHighPriority";
            this.btnShowHighPriority.Size = new System.Drawing.Size(267, 43);
            this.btnShowHighPriority.TabIndex = 2;
            this.btnShowHighPriority.Text = "⚠️ High Priority";
            this.btnShowHighPriority.UseVisualStyleBackColor = false;
            this.btnShowHighPriority.Click += new System.EventHandler(this.btnShowHighPriority_Click);
            // 
            // btnShowToday
            // 
            this.btnShowToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnShowToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowToday.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnShowToday.ForeColor = System.Drawing.Color.White;
            this.btnShowToday.Location = new System.Drawing.Point(20, 105);
            this.btnShowToday.Margin = new System.Windows.Forms.Padding(4);
            this.btnShowToday.Name = "btnShowToday";
            this.btnShowToday.Size = new System.Drawing.Size(267, 43);
            this.btnShowToday.TabIndex = 3;
            this.btnShowToday.Text = "📌 Today\'s Events";
            this.btnShowToday.UseVisualStyleBackColor = false;
            this.btnShowToday.Click += new System.EventHandler(this.btnShowToday_Click);
            // 
            // btnShowThisWeek
            // 
            this.btnShowThisWeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnShowThisWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowThisWeek.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnShowThisWeek.ForeColor = System.Drawing.Color.White;
            this.btnShowThisWeek.Location = new System.Drawing.Point(300, 105);
            this.btnShowThisWeek.Margin = new System.Windows.Forms.Padding(4);
            this.btnShowThisWeek.Name = "btnShowThisWeek";
            this.btnShowThisWeek.Size = new System.Drawing.Size(267, 43);
            this.btnShowThisWeek.TabIndex = 4;
            this.btnShowThisWeek.Text = "📆 This Week";
            this.btnShowThisWeek.UseVisualStyleBackColor = false;
            this.btnShowThisWeek.Click += new System.EventHandler(this.btnShowThisWeek_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.lstEvents);
            this.pnlMain.Controls.Add(this.lblResultCount);
            this.pnlMain.Location = new System.Drawing.Point(27, 308);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1199, 492);
            this.pnlMain.TabIndex = 3;
            // 
            // lstEvents
            // 
            this.lstEvents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTitle,
            this.colDate,
            this.colCategory,
            this.colLocation});
            this.lstEvents.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstEvents.FullRowSelect = true;
            this.lstEvents.GridLines = true;
            this.lstEvents.HideSelection = false;
            this.lstEvents.Location = new System.Drawing.Point(13, 49);
            this.lstEvents.Margin = new System.Windows.Forms.Padding(4);
            this.lstEvents.Name = "lstEvents";
            this.lstEvents.Size = new System.Drawing.Size(1165, 424);
            this.lstEvents.TabIndex = 1;
            this.lstEvents.UseCompatibleStateImageBehavior = false;
            this.lstEvents.View = System.Windows.Forms.View.Details;
            this.lstEvents.SelectedIndexChanged += new System.EventHandler(this.lstEvents_SelectedIndexChanged);
            // 
            // colTitle
            // 
            this.colTitle.Text = "Event Title";
            this.colTitle.Width = 300;
            // 
            // colDate
            // 
            this.colDate.Text = "Date";
            this.colDate.Width = 150;
            // 
            // colCategory
            // 
            this.colCategory.Text = "Category";
            this.colCategory.Width = 200;
            // 
            // colLocation
            // 
            this.colLocation.Text = "Location";
            this.colLocation.Width = 220;
            // 
            // lblResultCount
            // 
            this.lblResultCount.AutoSize = true;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResultCount.Location = new System.Drawing.Point(13, 12);
            this.lblResultCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Size = new System.Drawing.Size(163, 23);
            this.lblResultCount.TabIndex = 0;
            this.lblResultCount.Text = "Showing 0 event(s)";
            // 
            // pnlEventDetails
            // 
            this.pnlEventDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlEventDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEventDetails.Controls.Add(this.lblDetailTitle);
            this.pnlEventDetails.Controls.Add(this.lblDetailDate);
            this.pnlEventDetails.Controls.Add(this.lblDetailTime);
            this.pnlEventDetails.Controls.Add(this.lblDetailCategory);
            this.pnlEventDetails.Controls.Add(this.lblDetailLocation);
            this.pnlEventDetails.Controls.Add(this.lblDetailPriority);
            this.pnlEventDetails.Controls.Add(this.lblDetailOrganizer);
            this.pnlEventDetails.Controls.Add(this.lblDescriptionTitle);
            this.pnlEventDetails.Controls.Add(this.txtDetailDescription);
            this.pnlEventDetails.Location = new System.Drawing.Point(1253, 308);
            this.pnlEventDetails.Margin = new System.Windows.Forms.Padding(4);
            this.pnlEventDetails.Name = "pnlEventDetails";
            this.pnlEventDetails.Size = new System.Drawing.Size(586, 344);
            this.pnlEventDetails.TabIndex = 4;
            this.pnlEventDetails.Visible = false;
            // 
            // lblDetailTitle
            // 
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.Location = new System.Drawing.Point(13, 12);
            this.lblDetailTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(553, 37);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "Select an event to view details";
            // 
            // lblDetailDate
            // 
            this.lblDetailDate.AutoSize = true;
            this.lblDetailDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailDate.Location = new System.Drawing.Point(13, 55);
            this.lblDetailDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailDate.Name = "lblDetailDate";
            this.lblDetailDate.Size = new System.Drawing.Size(44, 20);
            this.lblDetailDate.TabIndex = 1;
            this.lblDetailDate.Text = "Date:";
            // 
            // lblDetailTime
            // 
            this.lblDetailTime.AutoSize = true;
            this.lblDetailTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailTime.Location = new System.Drawing.Point(13, 80);
            this.lblDetailTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailTime.Name = "lblDetailTime";
            this.lblDetailTime.Size = new System.Drawing.Size(45, 20);
            this.lblDetailTime.TabIndex = 2;
            this.lblDetailTime.Text = "Time:";
            // 
            // lblDetailCategory
            // 
            this.lblDetailCategory.Location = new System.Drawing.Point(0, 0);
            this.lblDetailCategory.Name = "lblDetailCategory";
            this.lblDetailCategory.Size = new System.Drawing.Size(100, 23);
            this.lblDetailCategory.TabIndex = 3;
            // 
            // lblDetailLocation
            // 
            this.lblDetailLocation.AutoSize = true;
            this.lblDetailLocation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailLocation.Location = new System.Drawing.Point(13, 129);
            this.lblDetailLocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailLocation.Name = "lblDetailLocation";
            this.lblDetailLocation.Size = new System.Drawing.Size(69, 20);
            this.lblDetailLocation.TabIndex = 4;
            this.lblDetailLocation.Text = "Location:";
            // 
            // lblDetailPriority
            // 
            this.lblDetailPriority.AutoSize = true;
            this.lblDetailPriority.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailPriority.Location = new System.Drawing.Point(13, 154);
            this.lblDetailPriority.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailPriority.Name = "lblDetailPriority";
            this.lblDetailPriority.Size = new System.Drawing.Size(59, 20);
            this.lblDetailPriority.TabIndex = 5;
            this.lblDetailPriority.Text = "Priority:";
            // 
            // lblDetailOrganizer
            // 
            this.lblDetailOrganizer.AutoSize = true;
            this.lblDetailOrganizer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailOrganizer.Location = new System.Drawing.Point(13, 178);
            this.lblDetailOrganizer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetailOrganizer.Name = "lblDetailOrganizer";
            this.lblDetailOrganizer.Size = new System.Drawing.Size(77, 20);
            this.lblDetailOrganizer.TabIndex = 6;
            this.lblDetailOrganizer.Text = "Organizer:";
            // 
            // lblDescriptionTitle
            // 
            this.lblDescriptionTitle.AutoSize = true;
            this.lblDescriptionTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescriptionTitle.Location = new System.Drawing.Point(13, 209);
            this.lblDescriptionTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescriptionTitle.Name = "lblDescriptionTitle";
            this.lblDescriptionTitle.Size = new System.Drawing.Size(93, 20);
            this.lblDescriptionTitle.TabIndex = 7;
            this.lblDescriptionTitle.Text = "Description:";
            // 
            // txtDetailDescription
            // 
            this.txtDetailDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetailDescription.Location = new System.Drawing.Point(13, 234);
            this.txtDetailDescription.Margin = new System.Windows.Forms.Padding(4);
            this.txtDetailDescription.Multiline = true;
            this.txtDetailDescription.Name = "txtDetailDescription";
            this.txtDetailDescription.ReadOnly = true;
            this.txtDetailDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetailDescription.Size = new System.Drawing.Size(552, 91);
            this.txtDetailDescription.TabIndex = 8;
            // 
            // pnlRecommendations
            // 
            this.pnlRecommendations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.pnlRecommendations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRecommendations.Controls.Add(this.lblRecommendationsTitle);
            this.pnlRecommendations.Controls.Add(this.lblRecommendationsSubtitle);
            this.pnlRecommendations.Controls.Add(this.lstRecommendations);
            this.pnlRecommendations.Location = new System.Drawing.Point(1253, 660);
            this.pnlRecommendations.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRecommendations.Name = "pnlRecommendations";
            this.pnlRecommendations.Size = new System.Drawing.Size(587, 246);
            this.pnlRecommendations.TabIndex = 5;
            // 
            // lblRecommendationsTitle
            // 
            this.lblRecommendationsTitle.AutoSize = true;
            this.lblRecommendationsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecommendationsTitle.Location = new System.Drawing.Point(13, 12);
            this.lblRecommendationsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecommendationsTitle.Name = "lblRecommendationsTitle";
            this.lblRecommendationsTitle.Size = new System.Drawing.Size(260, 28);
            this.lblRecommendationsTitle.TabIndex = 0;
            this.lblRecommendationsTitle.Text = "💡 Recommended for You";
            // 
            // lblRecommendationsSubtitle
            // 
            this.lblRecommendationsSubtitle.AutoSize = true;
            this.lblRecommendationsSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblRecommendationsSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblRecommendationsSubtitle.Location = new System.Drawing.Point(13, 43);
            this.lblRecommendationsSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecommendationsSubtitle.Name = "lblRecommendationsSubtitle";
            this.lblRecommendationsSubtitle.Size = new System.Drawing.Size(198, 19);
            this.lblRecommendationsSubtitle.TabIndex = 1;
            this.lblRecommendationsSubtitle.Text = "Based on your search patterns";
            // 
            // lstRecommendations
            // 
            this.lstRecommendations.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstRecommendations.FormattingEnabled = true;
            this.lstRecommendations.ItemHeight = 20;
            this.lstRecommendations.Location = new System.Drawing.Point(13, 68);
            this.lstRecommendations.Margin = new System.Windows.Forms.Padding(4);
            this.lstRecommendations.Name = "lstRecommendations";
            this.lstRecommendations.Size = new System.Drawing.Size(553, 164);
            this.lstRecommendations.TabIndex = 2;
            this.lstRecommendations.SelectedIndexChanged += new System.EventHandler(this.lstRecommendations_SelectedIndexChanged);
            // 
            // pnlStatistics
            // 
            this.pnlStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlStatistics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatistics.Controls.Add(this.lblTotalEvents);
            this.pnlStatistics.Controls.Add(this.lblUpcomingEvents);
            this.pnlStatistics.Controls.Add(this.lblSearchHistory);
            this.pnlStatistics.Location = new System.Drawing.Point(27, 812);
            this.pnlStatistics.Margin = new System.Windows.Forms.Padding(4);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.Size = new System.Drawing.Size(1199, 98);
            this.pnlStatistics.TabIndex = 6;
            // 
            // lblTotalEvents
            // 
            this.lblTotalEvents.AutoSize = true;
            this.lblTotalEvents.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTotalEvents.Location = new System.Drawing.Point(27, 25);
            this.lblTotalEvents.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalEvents.Name = "lblTotalEvents";
            this.lblTotalEvents.Size = new System.Drawing.Size(138, 25);
            this.lblTotalEvents.TabIndex = 0;
            this.lblTotalEvents.Text = "Total Events: 0";
            // 
            // lblUpcomingEvents
            // 
            this.lblUpcomingEvents.AutoSize = true;
            this.lblUpcomingEvents.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUpcomingEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblUpcomingEvents.Location = new System.Drawing.Point(427, 25);
            this.lblUpcomingEvents.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUpcomingEvents.Name = "lblUpcomingEvents";
            this.lblUpcomingEvents.Size = new System.Drawing.Size(126, 25);
            this.lblUpcomingEvents.TabIndex = 1;
            this.lblUpcomingEvents.Text = "Upcoming: 0";
            // 
            // lblSearchHistory
            // 
            this.lblSearchHistory.AutoSize = true;
            this.lblSearchHistory.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSearchHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.lblSearchHistory.Location = new System.Drawing.Point(827, 25);
            this.lblSearchHistory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchHistory.Name = "lblSearchHistory";
            this.lblSearchHistory.Size = new System.Drawing.Size(110, 25);
            this.lblSearchHistory.TabIndex = 2;
            this.lblSearchHistory.Text = "Searches: 0";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 935);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1867, 74);
            this.pnlFooter.TabIndex = 7;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(27, 18);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(200, 43);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Back to Menu";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // LocalEventsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1867, 1009);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlStatistics);
            this.Controls.Add(this.pnlRecommendations);
            this.Controls.Add(this.pnlEventDetails);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlQuickFilters);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "LocalEventsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Local Events & Announcements";
            this.Load += new System.EventHandler(this.LocalEventsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlQuickFilters.ResumeLayout(false);
            this.pnlQuickFilters.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlEventDetails.ResumeLayout(false);
            this.pnlEventDetails.PerformLayout();
            this.pnlRecommendations.ResumeLayout(false);
            this.pnlRecommendations.PerformLayout();
            this.pnlStatistics.ResumeLayout(false);
            this.pnlStatistics.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnBackTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.CheckBox chkUseDate;
        private System.Windows.Forms.DateTimePicker dtpEventDate;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Panel pnlQuickFilters;
        private System.Windows.Forms.Label lblQuickFilters;
        private System.Windows.Forms.Button btnShowUpcoming;
        private System.Windows.Forms.Button btnShowHighPriority;
        private System.Windows.Forms.Button btnShowToday;
        private System.Windows.Forms.Button btnShowThisWeek;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.ListView lstEvents;
        private System.Windows.Forms.ColumnHeader colTitle;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.ColumnHeader colCategory;
        private System.Windows.Forms.ColumnHeader colLocation;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Panel pnlEventDetails;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailDate;
        private System.Windows.Forms.Label lblDetailTime;
        private System.Windows.Forms.Label lblDetailCategory;
        private System.Windows.Forms.Label lblDetailLocation;
        private System.Windows.Forms.Label lblDetailPriority;
        private System.Windows.Forms.Label lblDetailOrganizer;
        private System.Windows.Forms.Label lblDescriptionTitle;
        private System.Windows.Forms.TextBox txtDetailDescription;
        private System.Windows.Forms.Panel pnlRecommendations;
        private System.Windows.Forms.Label lblRecommendationsTitle;
        private System.Windows.Forms.Label lblRecommendationsSubtitle;
        private System.Windows.Forms.ListBox lstRecommendations;
        private System.Windows.Forms.Panel pnlStatistics;
        private System.Windows.Forms.Label lblTotalEvents;
        private System.Windows.Forms.Label lblUpcomingEvents;
        private System.Windows.Forms.Label lblSearchHistory;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnBack;
    }
}
