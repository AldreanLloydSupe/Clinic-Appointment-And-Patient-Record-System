namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    partial class providerSchedule
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel sidebarPanel;
        private Button queueButton;
        private Button scheduleButton;
        private Button noteButton;
        private Button logoutButton;
        private Panel contentPanel;
        private Panel scheduleCard;
        private DataGridView scheduleGrid;
        private DataGridViewTextBoxColumn timeColumn;
        private DataGridViewTextBoxColumn endColumn;
        private DataGridViewTextBoxColumn patientColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn reasonColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private FlowLayoutPanel actionsPanel;
        private Button openNoteButton;
        private Label statusLabel;
        private Label hoursLabel;
        private FlowLayoutPanel datePanel;
        private Button previousDayButton;
        private DateTimePicker scheduleDatePicker;
        private Button nextDayButton;
        private Button todayButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            headerPanel = new Panel();
            roleLabel = new Label();
            titleLabel = new Label();
            sidebarPanel = new Panel();
            logoutButton = new Button();
            noteButton = new Button();
            scheduleButton = new Button();
            queueButton = new Button();
            contentPanel = new Panel();
            scheduleCard = new Panel();
            scheduleGrid = new DataGridView();
            timeColumn = new DataGridViewTextBoxColumn();
            endColumn = new DataGridViewTextBoxColumn();
            patientColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            reasonColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            actionsPanel = new FlowLayoutPanel();
            openNoteButton = new Button();
            statusLabel = new Label();
            hoursLabel = new Label();
            datePanel = new FlowLayoutPanel();
            previousDayButton = new Button();
            scheduleDatePicker = new DateTimePicker();
            nextDayButton = new Button();
            todayButton = new Button();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            scheduleCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).BeginInit();
            actionsPanel.SuspendLayout();
            datePanel.SuspendLayout();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(roleLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(20, 0, 20, 0);
            headerPanel.Size = new Size(1100, 64);
            headerPanel.TabIndex = 2;
            //
            // roleLabel
            //
            roleLabel.Dock = DockStyle.Right;
            roleLabel.Font = new Font("Segoe UI", 10F);
            roleLabel.ForeColor = Color.White;
            roleLabel.Location = new Point(660, 0);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(420, 64);
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Provider";
            roleLabel.TextAlign = ContentAlignment.MiddleRight;
            //
            // titleLabel
            //
            titleLabel.Dock = DockStyle.Left;
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(400, 64);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "My Schedule";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // sidebarPanel
            //
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(noteButton);
            sidebarPanel.Controls.Add(scheduleButton);
            sidebarPanel.Controls.Add(queueButton);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 64);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Padding = new Padding(0, 12, 0, 12);
            sidebarPanel.Size = new Size(220, 596);
            sidebarPanel.TabIndex = 1;
            //
            // logoutButton
            //
            logoutButton.BackColor = Color.FromArgb(19, 50, 77);
            logoutButton.Dock = DockStyle.Bottom;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 10F);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(0, 536);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(220, 48);
            logoutButton.TabIndex = 3;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            //
            // noteButton
            //
            noteButton.BackColor = Color.FromArgb(25, 63, 96);
            noteButton.Dock = DockStyle.Top;
            noteButton.FlatAppearance.BorderSize = 0;
            noteButton.FlatStyle = FlatStyle.Flat;
            noteButton.Font = new Font("Segoe UI", 10F);
            noteButton.ForeColor = Color.White;
            noteButton.Location = new Point(0, 116);
            noteButton.Name = "noteButton";
            noteButton.Padding = new Padding(16, 0, 0, 0);
            noteButton.Size = new Size(220, 52);
            noteButton.TabIndex = 2;
            noteButton.Text = "Visit Notes";
            noteButton.TextAlign = ContentAlignment.MiddleLeft;
            noteButton.UseVisualStyleBackColor = false;
            //
            // scheduleButton
            //
            scheduleButton.BackColor = Color.FromArgb(35, 83, 125);
            scheduleButton.Dock = DockStyle.Top;
            scheduleButton.FlatAppearance.BorderSize = 0;
            scheduleButton.FlatStyle = FlatStyle.Flat;
            scheduleButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            scheduleButton.ForeColor = Color.White;
            scheduleButton.Location = new Point(0, 64);
            scheduleButton.Name = "scheduleButton";
            scheduleButton.Padding = new Padding(16, 0, 0, 0);
            scheduleButton.Size = new Size(220, 52);
            scheduleButton.TabIndex = 1;
            scheduleButton.Text = "My Schedule";
            scheduleButton.TextAlign = ContentAlignment.MiddleLeft;
            scheduleButton.UseVisualStyleBackColor = false;
            //
            // queueButton
            //
            queueButton.BackColor = Color.FromArgb(25, 63, 96);
            queueButton.Dock = DockStyle.Top;
            queueButton.FlatAppearance.BorderSize = 0;
            queueButton.FlatStyle = FlatStyle.Flat;
            queueButton.Font = new Font("Segoe UI", 10F);
            queueButton.ForeColor = Color.White;
            queueButton.Location = new Point(0, 12);
            queueButton.Name = "queueButton";
            queueButton.Padding = new Padding(16, 0, 0, 0);
            queueButton.Size = new Size(220, 52);
            queueButton.TabIndex = 0;
            queueButton.Text = "Today's Queue";
            queueButton.TextAlign = ContentAlignment.MiddleLeft;
            queueButton.UseVisualStyleBackColor = false;
            //
            // contentPanel
            //
            contentPanel.BackColor = Color.FromArgb(241, 243, 246);
            contentPanel.Controls.Add(scheduleCard);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(16);
            contentPanel.Size = new Size(880, 596);
            contentPanel.TabIndex = 0;
            //
            // scheduleCard
            //
            scheduleCard.BackColor = Color.White;
            scheduleCard.BorderStyle = BorderStyle.FixedSingle;
            scheduleCard.Controls.Add(scheduleGrid);
            scheduleCard.Controls.Add(actionsPanel);
            scheduleCard.Controls.Add(hoursLabel);
            scheduleCard.Controls.Add(datePanel);
            scheduleCard.Dock = DockStyle.Fill;
            scheduleCard.Location = new Point(16, 16);
            scheduleCard.Name = "scheduleCard";
            scheduleCard.Padding = new Padding(16, 10, 16, 10);
            scheduleCard.Size = new Size(848, 564);
            scheduleCard.TabIndex = 0;
            //
            // scheduleGrid
            //
            scheduleGrid.AllowUserToAddRows = false;
            scheduleGrid.AllowUserToDeleteRows = false;
            scheduleGrid.AllowUserToResizeRows = false;
            scheduleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            scheduleGrid.BackgroundColor = Color.White;
            scheduleGrid.BorderStyle = BorderStyle.None;
            scheduleGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            scheduleGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(218, 228, 238);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(0, 35, 70);
            headerStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            headerStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            scheduleGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            scheduleGrid.ColumnHeadersHeight = 34;
            scheduleGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            scheduleGrid.Columns.AddRange(new DataGridViewColumn[] { timeColumn, endColumn, patientColumn, typeColumn, reasonColumn, statusColumn });
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9F);
            cellStyle.ForeColor = Color.FromArgb(0, 55, 105);
            cellStyle.SelectionBackColor = Color.FromArgb(207, 224, 240);
            cellStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            scheduleGrid.DefaultCellStyle = cellStyle;
            scheduleGrid.Dock = DockStyle.Fill;
            scheduleGrid.EnableHeadersVisualStyles = false;
            scheduleGrid.GridColor = Color.FromArgb(220, 226, 232);
            scheduleGrid.Location = new Point(16, 110);
            scheduleGrid.MultiSelect = false;
            scheduleGrid.Name = "scheduleGrid";
            scheduleGrid.ReadOnly = true;
            scheduleGrid.RowHeadersVisible = false;
            scheduleGrid.RowHeadersWidth = 51;
            scheduleGrid.RowTemplate.Height = 30;
            scheduleGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            scheduleGrid.Size = new Size(814, 390);
            scheduleGrid.TabIndex = 2;
            //
            // timeColumn
            //
            timeColumn.FillWeight = 60F;
            timeColumn.HeaderText = "Start";
            timeColumn.MinimumWidth = 6;
            timeColumn.Name = "timeColumn";
            timeColumn.ReadOnly = true;
            //
            // endColumn
            //
            endColumn.FillWeight = 60F;
            endColumn.HeaderText = "End";
            endColumn.MinimumWidth = 6;
            endColumn.Name = "endColumn";
            endColumn.ReadOnly = true;
            //
            // patientColumn
            //
            patientColumn.FillWeight = 120F;
            patientColumn.HeaderText = "Patient";
            patientColumn.MinimumWidth = 6;
            patientColumn.Name = "patientColumn";
            patientColumn.ReadOnly = true;
            //
            // typeColumn
            //
            typeColumn.HeaderText = "Type";
            typeColumn.MinimumWidth = 6;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            //
            // reasonColumn
            //
            reasonColumn.FillWeight = 120F;
            reasonColumn.HeaderText = "Reason";
            reasonColumn.MinimumWidth = 6;
            reasonColumn.Name = "reasonColumn";
            reasonColumn.ReadOnly = true;
            //
            // statusColumn
            //
            statusColumn.FillWeight = 80F;
            statusColumn.HeaderText = "Status";
            statusColumn.MinimumWidth = 6;
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            //
            // actionsPanel
            //
            actionsPanel.Controls.Add(openNoteButton);
            actionsPanel.Controls.Add(statusLabel);
            actionsPanel.Dock = DockStyle.Bottom;
            actionsPanel.Location = new Point(16, 500);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Padding = new Padding(0, 8, 0, 0);
            actionsPanel.Size = new Size(814, 52);
            actionsPanel.TabIndex = 3;
            actionsPanel.WrapContents = false;
            //
            // openNoteButton
            //
            openNoteButton.BackColor = Color.FromArgb(35, 83, 125);
            openNoteButton.FlatAppearance.BorderSize = 0;
            openNoteButton.FlatStyle = FlatStyle.Flat;
            openNoteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            openNoteButton.ForeColor = Color.White;
            openNoteButton.Location = new Point(0, 8);
            openNoteButton.Margin = new Padding(0, 0, 12, 0);
            openNoteButton.Name = "openNoteButton";
            openNoteButton.Size = new Size(150, 38);
            openNoteButton.TabIndex = 0;
            openNoteButton.Text = "Open visit note";
            openNoteButton.UseVisualStyleBackColor = false;
            //
            // statusLabel
            //
            statusLabel.ForeColor = Color.FromArgb(96, 108, 122);
            statusLabel.Location = new Point(162, 8);
            statusLabel.Margin = new Padding(0);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(640, 38);
            statusLabel.TabIndex = 1;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // hoursLabel
            //
            hoursLabel.Dock = DockStyle.Top;
            hoursLabel.ForeColor = Color.FromArgb(0, 55, 105);
            hoursLabel.Location = new Point(16, 56);
            hoursLabel.Name = "hoursLabel";
            hoursLabel.Size = new Size(814, 54);
            hoursLabel.TabIndex = 1;
            hoursLabel.Text = "Working hours: -";
            hoursLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // datePanel
            //
            datePanel.Controls.Add(previousDayButton);
            datePanel.Controls.Add(scheduleDatePicker);
            datePanel.Controls.Add(nextDayButton);
            datePanel.Controls.Add(todayButton);
            datePanel.Dock = DockStyle.Top;
            datePanel.Location = new Point(16, 10);
            datePanel.Name = "datePanel";
            datePanel.Size = new Size(814, 46);
            datePanel.TabIndex = 0;
            datePanel.WrapContents = false;
            //
            // previousDayButton
            //
            previousDayButton.BackColor = Color.White;
            previousDayButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            previousDayButton.FlatStyle = FlatStyle.Flat;
            previousDayButton.ForeColor = Color.FromArgb(0, 55, 105);
            previousDayButton.Location = new Point(0, 4);
            previousDayButton.Margin = new Padding(0, 4, 8, 0);
            previousDayButton.Name = "previousDayButton";
            previousDayButton.Size = new Size(110, 34);
            previousDayButton.TabIndex = 0;
            previousDayButton.Text = "< Previous";
            previousDayButton.UseVisualStyleBackColor = false;
            //
            // scheduleDatePicker
            //
            scheduleDatePicker.CustomFormat = "dddd, MMMM d, yyyy";
            scheduleDatePicker.Format = DateTimePickerFormat.Custom;
            scheduleDatePicker.Location = new Point(118, 7);
            scheduleDatePicker.Margin = new Padding(0, 7, 8, 0);
            scheduleDatePicker.Name = "scheduleDatePicker";
            scheduleDatePicker.Size = new Size(280, 27);
            scheduleDatePicker.TabIndex = 1;
            //
            // nextDayButton
            //
            nextDayButton.BackColor = Color.White;
            nextDayButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            nextDayButton.FlatStyle = FlatStyle.Flat;
            nextDayButton.ForeColor = Color.FromArgb(0, 55, 105);
            nextDayButton.Location = new Point(406, 4);
            nextDayButton.Margin = new Padding(0, 4, 8, 0);
            nextDayButton.Name = "nextDayButton";
            nextDayButton.Size = new Size(110, 34);
            nextDayButton.TabIndex = 2;
            nextDayButton.Text = "Next >";
            nextDayButton.UseVisualStyleBackColor = false;
            //
            // todayButton
            //
            todayButton.BackColor = Color.White;
            todayButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            todayButton.FlatStyle = FlatStyle.Flat;
            todayButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            todayButton.ForeColor = Color.FromArgb(0, 55, 105);
            todayButton.Location = new Point(524, 4);
            todayButton.Margin = new Padding(0, 4, 0, 0);
            todayButton.Name = "todayButton";
            todayButton.Size = new Size(90, 34);
            todayButton.TabIndex = 3;
            todayButton.Text = "Today";
            todayButton.UseVisualStyleBackColor = false;
            //
            // providerSchedule
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(1100, 660);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(980, 620);
            Name = "providerSchedule";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | My Schedule";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            scheduleCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).EndInit();
            actionsPanel.ResumeLayout(false);
            datePanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
