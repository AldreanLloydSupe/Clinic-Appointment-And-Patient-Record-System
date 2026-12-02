namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class patiendRecords
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel navigationPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button visitsButton;
        private Button billingButton;
        private Button reportsButton;
        private Panel searchPanel;
        private Label searchLabel;
        private Label nameNumberLabel;
        private TextBox searchTextBox;
        private DataGridView patientsGrid;
        private Label historyLabel;
        private DataGridView historyGrid;
        private Panel profilePanel;
        private Label profileLabel;
        private Label patientNumberLabel;
        private Label fullNameLabel;
        private Label dateOfBirthLabel;
        private Label contactLabel;
        private Label emergencyContactLabel;
        private Label allergiesLabel;
        private Label notesLabel;
        private Label consentLabel;
        private Label activeLabel;
        private TextBox patientNumberTextBox;
        private TextBox fullNameTextBox;
        private DateTimePicker dateOfBirthPicker;
        private TextBox contactTextBox;
        private TextBox emergencyContactTextBox;
        private TextBox allergiesTextBox;
        private TextBox notesTextBox;
        private CheckBox consentCheckBox;
        private CheckBox activeCheckBox;
        private Button saveButton;
        private Button markInactiveButton;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            titleLabel = new Label();
            roleLabel = new Label();
            navigationPanel = new Panel();
            dashboardButton = new Button();
            patientsButton = new Button();
            appointmentsButton = new Button();
            visitsButton = new Button();
            billingButton = new Button();
            reportsButton = new Button();
            searchPanel = new Panel();
            searchLabel = new Label();
            nameNumberLabel = new Label();
            searchTextBox = new TextBox();
            patientsGrid = new DataGridView();
            historyLabel = new Label();
            historyGrid = new DataGridView();
            profilePanel = new Panel();
            profileLabel = new Label();
            patientNumberLabel = new Label();
            fullNameLabel = new Label();
            dateOfBirthLabel = new Label();
            contactLabel = new Label();
            emergencyContactLabel = new Label();
            allergiesLabel = new Label();
            notesLabel = new Label();
            consentLabel = new Label();
            activeLabel = new Label();
            patientNumberTextBox = new TextBox();
            fullNameTextBox = new TextBox();
            dateOfBirthPicker = new DateTimePicker();
            contactTextBox = new TextBox();
            emergencyContactTextBox = new TextBox();
            allergiesTextBox = new TextBox();
            notesTextBox = new TextBox();
            consentCheckBox = new CheckBox();
            activeCheckBox = new CheckBox();
            saveButton = new Button();
            markInactiveButton = new Button();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            headerPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            searchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)patientsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
            profilePanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(roleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(958, 35);
            headerPanel.TabIndex = 3;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(12, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(95, 15);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Patient Records";
            // 
            // roleLabel
            // 
            roleLabel.AutoSize = false;
            roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            roleLabel.ForeColor = Color.White;
            roleLabel.Location = new Point(600, 7);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(340, 20);
            roleLabel.TextAlign = ContentAlignment.MiddleRight;
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Role: Administrator";
            // 
            // navigationPanel
            // 
            navigationPanel.BackColor = Color.White;
            navigationPanel.Controls.Add(dashboardButton);
            navigationPanel.Controls.Add(patientsButton);
            navigationPanel.Controls.Add(appointmentsButton);
            navigationPanel.Controls.Add(visitsButton);
            navigationPanel.Controls.Add(billingButton);
            navigationPanel.Controls.Add(reportsButton);
            navigationPanel.Dock = DockStyle.Top;
            navigationPanel.Location = new Point(0, 35);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(958, 46);
            navigationPanel.TabIndex = 2;
            // 
            // dashboardButton
            // 
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.ForeColor = Color.FromArgb(0, 55, 105);
            dashboardButton.Location = new Point(12, 8);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(93, 30);
            dashboardButton.TabIndex = 0;
            dashboardButton.Text = "Dashboard";
            dashboardButton.UseVisualStyleBackColor = true;
            // 
            // patientsButton
            // 
            patientsButton.BackColor = Color.FromArgb(35, 83, 125);
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.ForeColor = Color.White;
            patientsButton.Location = new Point(111, 8);
            patientsButton.Name = "patientsButton";
            patientsButton.Size = new Size(75, 30);
            patientsButton.TabIndex = 1;
            patientsButton.Text = "Patients";
            patientsButton.UseVisualStyleBackColor = false;
            // 
            // appointmentsButton
            // 
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsButton.Location = new Point(192, 8);
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.Size = new Size(111, 30);
            appointmentsButton.TabIndex = 2;
            appointmentsButton.Text = "Appointments";
            appointmentsButton.UseVisualStyleBackColor = true;
            // 
            // visitsButton
            // 
            visitsButton.FlatStyle = FlatStyle.Flat;
            visitsButton.ForeColor = Color.FromArgb(0, 55, 105);
            visitsButton.Location = new Point(309, 8);
            visitsButton.Name = "visitsButton";
            visitsButton.Size = new Size(60, 30);
            visitsButton.TabIndex = 3;
            visitsButton.Text = "Visits";
            visitsButton.UseVisualStyleBackColor = true;
            // 
            // billingButton
            // 
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.ForeColor = Color.FromArgb(0, 55, 105);
            billingButton.Location = new Point(375, 8);
            billingButton.Name = "billingButton";
            billingButton.Size = new Size(64, 30);
            billingButton.TabIndex = 4;
            billingButton.Text = "Billing";
            billingButton.UseVisualStyleBackColor = true;
            // 
            // reportsButton
            // 
            reportsButton.FlatStyle = FlatStyle.Flat;
            reportsButton.ForeColor = Color.FromArgb(0, 55, 105);
            reportsButton.Location = new Point(445, 8);
            reportsButton.Name = "reportsButton";
            reportsButton.Size = new Size(75, 30);
            reportsButton.TabIndex = 5;
            reportsButton.Text = "Reports";
            reportsButton.UseVisualStyleBackColor = true;
            // 
            // searchPanel
            // 
            searchPanel.BorderStyle = BorderStyle.FixedSingle;
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(nameNumberLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(patientsGrid);
            searchPanel.Controls.Add(historyLabel);
            searchPanel.Controls.Add(historyGrid);
            searchPanel.Location = new Point(12, 91);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(461, 494);
            searchPanel.TabIndex = 1;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(0, 55, 105);
            searchLabel.Location = new Point(10, 12);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(45, 15);
            searchLabel.TabIndex = 0;
            searchLabel.Text = "Search";
            // 
            // nameNumberLabel
            // 
            nameNumberLabel.AutoSize = true;
            nameNumberLabel.ForeColor = Color.FromArgb(0, 55, 105);
            nameNumberLabel.Location = new Point(10, 43);
            nameNumberLabel.Name = "nameNumberLabel";
            nameNumberLabel.Size = new Size(69, 15);
            nameNumberLabel.TabIndex = 1;
            nameNumberLabel.Text = "Name / No.";
            // 
            // searchTextBox
            // 
            searchTextBox.Location = new Point(120, 35);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(329, 23);
            searchTextBox.TabIndex = 2;
            // 
            // patientsGrid
            // 
            patientsGrid.AllowUserToAddRows = false;
            patientsGrid.AllowUserToDeleteRows = false;
            patientsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            patientsGrid.BackgroundColor = Color.White;
            patientsGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            patientsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            patientsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6 });
            patientsGrid.EnableHeadersVisualStyles = false;
            patientsGrid.Location = new Point(10, 67);
            patientsGrid.Name = "patientsGrid";
            patientsGrid.ReadOnly = true;
            patientsGrid.RowHeadersVisible = false;
            patientsGrid.Size = new Size(439, 113);
            patientsGrid.TabIndex = 3;
            // 
            // historyLabel
            // 
            historyLabel.AutoSize = true;
            historyLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            historyLabel.ForeColor = Color.FromArgb(0, 55, 105);
            historyLabel.Location = new Point(10, 196);
            historyLabel.Name = "historyLabel";
            historyLabel.Size = new Size(171, 15);
            historyLabel.TabIndex = 4;
            historyLabel.Text = "Appointment and visit history";
            // 
            // historyGrid
            // 
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AllowUserToDeleteRows = false;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.BackgroundColor = Color.White;
            historyGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            historyGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            historyGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            historyGrid.EnableHeadersVisualStyles = false;
            historyGrid.Location = new Point(10, 218);
            historyGrid.Name = "historyGrid";
            historyGrid.ReadOnly = true;
            historyGrid.RowHeadersVisible = false;
            historyGrid.Size = new Size(439, 105);
            historyGrid.TabIndex = 5;
            // 
            // profilePanel
            // 
            profilePanel.BorderStyle = BorderStyle.FixedSingle;
            profilePanel.Controls.Add(profileLabel);
            profilePanel.Controls.Add(patientNumberLabel);
            profilePanel.Controls.Add(fullNameLabel);
            profilePanel.Controls.Add(dateOfBirthLabel);
            profilePanel.Controls.Add(contactLabel);
            profilePanel.Controls.Add(emergencyContactLabel);
            profilePanel.Controls.Add(allergiesLabel);
            profilePanel.Controls.Add(notesLabel);
            profilePanel.Controls.Add(consentLabel);
            profilePanel.Controls.Add(activeLabel);
            profilePanel.Controls.Add(patientNumberTextBox);
            profilePanel.Controls.Add(fullNameTextBox);
            profilePanel.Controls.Add(dateOfBirthPicker);
            profilePanel.Controls.Add(contactTextBox);
            profilePanel.Controls.Add(emergencyContactTextBox);
            profilePanel.Controls.Add(allergiesTextBox);
            profilePanel.Controls.Add(notesTextBox);
            profilePanel.Controls.Add(consentCheckBox);
            profilePanel.Controls.Add(activeCheckBox);
            profilePanel.Controls.Add(saveButton);
            profilePanel.Controls.Add(markInactiveButton);
            profilePanel.Location = new Point(485, 91);
            profilePanel.Name = "profilePanel";
            profilePanel.Size = new Size(461, 494);
            profilePanel.TabIndex = 0;
            // 
            // profileLabel
            // 
            profileLabel.AutoSize = true;
            profileLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            profileLabel.ForeColor = Color.FromArgb(0, 55, 105);
            profileLabel.Location = new Point(10, 12);
            profileLabel.Name = "profileLabel";
            profileLabel.Size = new Size(44, 15);
            profileLabel.TabIndex = 0;
            profileLabel.Text = "Profile";
            // 
            // patientNumberLabel
            // 
            patientNumberLabel.AutoSize = true;
            patientNumberLabel.ForeColor = Color.FromArgb(0, 55, 105);
            patientNumberLabel.Location = new Point(10, 43);
            patientNumberLabel.Name = "patientNumberLabel";
            patientNumberLabel.Size = new Size(66, 15);
            patientNumberLabel.TabIndex = 1;
            patientNumberLabel.Text = "Patient No.";
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            fullNameLabel.Location = new Point(10, 75);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(59, 15);
            fullNameLabel.TabIndex = 2;
            fullNameLabel.Text = "Full name";
            // 
            // dateOfBirthLabel
            // 
            dateOfBirthLabel.AutoSize = true;
            dateOfBirthLabel.ForeColor = Color.FromArgb(0, 55, 105);
            dateOfBirthLabel.Location = new Point(10, 107);
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.Size = new Size(73, 15);
            dateOfBirthLabel.TabIndex = 3;
            dateOfBirthLabel.Text = "Date of birth";
            // 
            // contactLabel
            // 
            contactLabel.AutoSize = true;
            contactLabel.ForeColor = Color.FromArgb(0, 55, 105);
            contactLabel.Location = new Point(10, 139);
            contactLabel.Name = "contactLabel";
            contactLabel.Size = new Size(49, 15);
            contactLabel.TabIndex = 4;
            contactLabel.Text = "Contact";
            // 
            // emergencyContactLabel
            // 
            emergencyContactLabel.AutoSize = true;
            emergencyContactLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emergencyContactLabel.Location = new Point(10, 171);
            emergencyContactLabel.Name = "emergencyContactLabel";
            emergencyContactLabel.Size = new Size(109, 15);
            emergencyContactLabel.TabIndex = 5;
            emergencyContactLabel.Text = "Emergency contact";
            // 
            // allergiesLabel
            // 
            allergiesLabel.AutoSize = true;
            allergiesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            allergiesLabel.Location = new Point(10, 213);
            allergiesLabel.Name = "allergiesLabel";
            allergiesLabel.Size = new Size(52, 15);
            allergiesLabel.TabIndex = 6;
            allergiesLabel.Text = "Allergies";
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            notesLabel.Location = new Point(10, 287);
            notesLabel.Name = "notesLabel";
            notesLabel.Size = new Size(85, 15);
            notesLabel.TabIndex = 7;
            notesLabel.Text = "History / notes";
            // 
            // consentLabel
            // 
            consentLabel.AutoSize = true;
            consentLabel.ForeColor = Color.FromArgb(0, 55, 105);
            consentLabel.Location = new Point(10, 361);
            consentLabel.Name = "consentLabel";
            consentLabel.Size = new Size(83, 15);
            consentLabel.TabIndex = 8;
            consentLabel.Text = "Consent given";
            // 
            // activeLabel
            // 
            activeLabel.AutoSize = true;
            activeLabel.ForeColor = Color.FromArgb(0, 55, 105);
            activeLabel.Location = new Point(10, 399);
            activeLabel.Name = "activeLabel";
            activeLabel.Size = new Size(40, 15);
            activeLabel.TabIndex = 9;
            activeLabel.Text = "Active";
            // 
            // patientNumberTextBox
            // 
            patientNumberTextBox.Location = new Point(120, 35);
            patientNumberTextBox.Name = "patientNumberTextBox";
            patientNumberTextBox.Size = new Size(329, 23);
            patientNumberTextBox.TabIndex = 10;
            // 
            // fullNameTextBox
            // 
            fullNameTextBox.Location = new Point(120, 67);
            fullNameTextBox.Name = "fullNameTextBox";
            fullNameTextBox.Size = new Size(329, 23);
            fullNameTextBox.TabIndex = 11;
            // 
            // dateOfBirthPicker
            // 
            dateOfBirthPicker.Checked = false;
            dateOfBirthPicker.Format = DateTimePickerFormat.Short;
            dateOfBirthPicker.Location = new Point(120, 99);
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.ShowCheckBox = true;
            dateOfBirthPicker.Size = new Size(329, 23);
            dateOfBirthPicker.TabIndex = 12;
            // 
            // contactTextBox
            // 
            contactTextBox.Location = new Point(120, 131);
            contactTextBox.Name = "contactTextBox";
            contactTextBox.Size = new Size(329, 23);
            contactTextBox.TabIndex = 13;
            // 
            // emergencyContactTextBox
            // 
            emergencyContactTextBox.Location = new Point(120, 163);
            emergencyContactTextBox.Name = "emergencyContactTextBox";
            emergencyContactTextBox.Size = new Size(329, 23);
            emergencyContactTextBox.TabIndex = 14;
            // 
            // allergiesTextBox
            // 
            allergiesTextBox.Location = new Point(120, 205);
            allergiesTextBox.Multiline = true;
            allergiesTextBox.Name = "allergiesTextBox";
            allergiesTextBox.Size = new Size(329, 58);
            allergiesTextBox.TabIndex = 15;
            // 
            // notesTextBox
            // 
            notesTextBox.Location = new Point(120, 279);
            notesTextBox.Multiline = true;
            notesTextBox.Name = "notesTextBox";
            notesTextBox.Size = new Size(329, 58);
            notesTextBox.TabIndex = 16;
            // 
            // consentCheckBox
            // 
            consentCheckBox.Location = new Point(124, 360);
            consentCheckBox.Name = "consentCheckBox";
            consentCheckBox.Size = new Size(104, 24);
            consentCheckBox.TabIndex = 17;
            // 
            // activeCheckBox
            // 
            activeCheckBox.Checked = true;
            activeCheckBox.CheckState = CheckState.Checked;
            activeCheckBox.Location = new Point(124, 398);
            activeCheckBox.Name = "activeCheckBox";
            activeCheckBox.Size = new Size(104, 24);
            activeCheckBox.TabIndex = 18;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(35, 83, 125);
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(10, 437);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(57, 30);
            saveButton.TabIndex = 19;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            // 
            // markInactiveButton
            // 
            markInactiveButton.BackColor = Color.White;
            markInactiveButton.FlatStyle = FlatStyle.Flat;
            markInactiveButton.ForeColor = Color.FromArgb(0, 55, 105);
            markInactiveButton.Location = new Point(77, 437);
            markInactiveButton.Name = "markInactiveButton";
            markInactiveButton.Size = new Size(106, 30);
            markInactiveButton.TabIndex = 20;
            markInactiveButton.Text = "Mark inactive";
            markInactiveButton.UseVisualStyleBackColor = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Date";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Provider";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Status";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Patient No.";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Name";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Status";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // patiendRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(958, 600);
            MinimumSize = new Size(958, 600);
            Controls.Add(profilePanel);
            Controls.Add(searchPanel);
            Controls.Add(navigationPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "patiendRecords";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient Records";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            navigationPanel.ResumeLayout(false);
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)patientsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
            profilePanel.ResumeLayout(false);
            profilePanel.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureLabel(Label label, string text, int x, int y, bool bold, Color color) { label.AutoSize = true; label.Font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular); label.ForeColor = color; label.Location = new Point(x, y); label.Text = text; }
        private static void ConfigureTextBox(TextBox textBox, int x, int y, int width, int height) { textBox.Location = new Point(x, y); textBox.Size = new Size(width, height); }
        private static void ConfigureNavButton(Button button, string text, int x, int width) { button.FlatStyle = FlatStyle.Flat; button.ForeColor = Color.FromArgb(0, 55, 105); button.Location = new Point(x, 8); button.Size = new Size(width, 30); button.Text = text; button.UseVisualStyleBackColor = true; }
        private static void ConfigureActionButton(Button button, string text, int x, int y, int width, bool primary) { button.BackColor = primary ? Color.FromArgb(35, 83, 125) : Color.White; button.FlatStyle = FlatStyle.Flat; button.ForeColor = primary ? Color.White : Color.FromArgb(0, 55, 105); button.Location = new Point(x, y); button.Size = new Size(width, 30); button.Text = text; button.UseVisualStyleBackColor = !primary; }
        private static void ConfigureGrid(DataGridView grid, Point location, Size size) { grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None; grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); grid.EnableHeadersVisualStyles = false; grid.Location = location; grid.ReadOnly = true; grid.RowHeadersVisible = false; grid.Size = size; }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}