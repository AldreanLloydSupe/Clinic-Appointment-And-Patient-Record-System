namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    partial class providerVisitnote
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
        private TableLayoutPanel noteLayout;
        private FlowLayoutPanel selectorPanel;
        private Label appointmentLabel;
        private ComboBox appointmentComboBox;
        private Button reloadButton;
        private Panel patientPanel;
        private Label patientDetailsLabel;
        private Label patientNameLabel;
        private TableLayoutPanel bodyLayout;
        private Panel notesPanel;
        private TableLayoutPanel notesLayout;
        private Label complaintLabel;
        private TextBox complaintTextBox;
        private Label observationsLabel;
        private TextBox observationsTextBox;
        private Label planLabel;
        private TextBox planTextBox;
        private Panel ordersPanel;
        private TableLayoutPanel ordersLayout;
        private Label diagnosesLabel;
        private DataGridView diagnosesGrid;
        private DataGridViewTextBoxColumn diagnosisDescriptionColumn;
        private DataGridViewTextBoxColumn diagnosisCodeColumn;
        private Label prescriptionsLabel;
        private DataGridView prescriptionsGrid;
        private DataGridViewTextBoxColumn medicationColumn;
        private DataGridViewTextBoxColumn dosageColumn;
        private DataGridViewTextBoxColumn frequencyColumn;
        private DataGridViewTextBoxColumn durationColumn;
        private DataGridViewTextBoxColumn instructionsColumn;
        private FlowLayoutPanel actionBarPanel;
        private Button saveNoteButton;
        private Button completeVisitButton;
        private Label noteStatusLabel;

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
            DataGridViewCellStyle diagnosesHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle prescriptionsHeaderStyle = new DataGridViewCellStyle();
            headerPanel = new Panel();
            roleLabel = new Label();
            titleLabel = new Label();
            sidebarPanel = new Panel();
            logoutButton = new Button();
            noteButton = new Button();
            scheduleButton = new Button();
            queueButton = new Button();
            contentPanel = new Panel();
            noteLayout = new TableLayoutPanel();
            selectorPanel = new FlowLayoutPanel();
            appointmentLabel = new Label();
            appointmentComboBox = new ComboBox();
            reloadButton = new Button();
            patientPanel = new Panel();
            patientDetailsLabel = new Label();
            patientNameLabel = new Label();
            bodyLayout = new TableLayoutPanel();
            notesPanel = new Panel();
            notesLayout = new TableLayoutPanel();
            complaintLabel = new Label();
            complaintTextBox = new TextBox();
            observationsLabel = new Label();
            observationsTextBox = new TextBox();
            planLabel = new Label();
            planTextBox = new TextBox();
            ordersPanel = new Panel();
            ordersLayout = new TableLayoutPanel();
            diagnosesLabel = new Label();
            diagnosesGrid = new DataGridView();
            diagnosisDescriptionColumn = new DataGridViewTextBoxColumn();
            diagnosisCodeColumn = new DataGridViewTextBoxColumn();
            prescriptionsLabel = new Label();
            prescriptionsGrid = new DataGridView();
            medicationColumn = new DataGridViewTextBoxColumn();
            dosageColumn = new DataGridViewTextBoxColumn();
            frequencyColumn = new DataGridViewTextBoxColumn();
            durationColumn = new DataGridViewTextBoxColumn();
            instructionsColumn = new DataGridViewTextBoxColumn();
            actionBarPanel = new FlowLayoutPanel();
            saveNoteButton = new Button();
            completeVisitButton = new Button();
            noteStatusLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            noteLayout.SuspendLayout();
            selectorPanel.SuspendLayout();
            patientPanel.SuspendLayout();
            bodyLayout.SuspendLayout();
            notesPanel.SuspendLayout();
            notesLayout.SuspendLayout();
            ordersPanel.SuspendLayout();
            ordersLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)diagnosesGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)prescriptionsGrid).BeginInit();
            actionBarPanel.SuspendLayout();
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
            titleLabel.Text = "Visit Notes";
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
            noteButton.BackColor = Color.FromArgb(35, 83, 125);
            noteButton.Dock = DockStyle.Top;
            noteButton.FlatAppearance.BorderSize = 0;
            noteButton.FlatStyle = FlatStyle.Flat;
            noteButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
            scheduleButton.BackColor = Color.FromArgb(25, 63, 96);
            scheduleButton.Dock = DockStyle.Top;
            scheduleButton.FlatAppearance.BorderSize = 0;
            scheduleButton.FlatStyle = FlatStyle.Flat;
            scheduleButton.Font = new Font("Segoe UI", 10F);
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
            contentPanel.Controls.Add(noteLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(16, 10, 16, 10);
            contentPanel.Size = new Size(880, 596);
            contentPanel.TabIndex = 0;
            //
            // noteLayout
            //
            noteLayout.ColumnCount = 1;
            noteLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            noteLayout.Controls.Add(selectorPanel, 0, 0);
            noteLayout.Controls.Add(patientPanel, 0, 1);
            noteLayout.Controls.Add(bodyLayout, 0, 2);
            noteLayout.Controls.Add(actionBarPanel, 0, 3);
            noteLayout.Dock = DockStyle.Fill;
            noteLayout.Location = new Point(16, 10);
            noteLayout.Name = "noteLayout";
            noteLayout.RowCount = 4;
            noteLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            noteLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            noteLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            noteLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            noteLayout.Size = new Size(848, 576);
            noteLayout.TabIndex = 0;
            //
            // selectorPanel
            //
            selectorPanel.Controls.Add(appointmentLabel);
            selectorPanel.Controls.Add(appointmentComboBox);
            selectorPanel.Controls.Add(reloadButton);
            selectorPanel.Dock = DockStyle.Fill;
            selectorPanel.Location = new Point(0, 0);
            selectorPanel.Margin = new Padding(0);
            selectorPanel.Name = "selectorPanel";
            selectorPanel.Size = new Size(848, 44);
            selectorPanel.TabIndex = 0;
            selectorPanel.WrapContents = false;
            //
            // appointmentLabel
            //
            appointmentLabel.AutoSize = true;
            appointmentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            appointmentLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentLabel.Location = new Point(0, 10);
            appointmentLabel.Margin = new Padding(0, 10, 8, 0);
            appointmentLabel.Name = "appointmentLabel";
            appointmentLabel.Size = new Size(39, 20);
            appointmentLabel.TabIndex = 0;
            appointmentLabel.Text = "Visit:";
            //
            // appointmentComboBox
            //
            appointmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            appointmentComboBox.Location = new Point(47, 6);
            appointmentComboBox.Margin = new Padding(0, 6, 8, 0);
            appointmentComboBox.Name = "appointmentComboBox";
            appointmentComboBox.Size = new Size(520, 28);
            appointmentComboBox.TabIndex = 1;
            //
            // reloadButton
            //
            reloadButton.BackColor = Color.White;
            reloadButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            reloadButton.FlatStyle = FlatStyle.Flat;
            reloadButton.ForeColor = Color.FromArgb(0, 55, 105);
            reloadButton.Location = new Point(575, 4);
            reloadButton.Margin = new Padding(0, 4, 0, 0);
            reloadButton.Name = "reloadButton";
            reloadButton.Size = new Size(90, 32);
            reloadButton.TabIndex = 2;
            reloadButton.Text = "Refresh";
            reloadButton.UseVisualStyleBackColor = false;
            //
            // patientPanel
            //
            patientPanel.BackColor = Color.White;
            patientPanel.BorderStyle = BorderStyle.FixedSingle;
            patientPanel.Controls.Add(patientDetailsLabel);
            patientPanel.Controls.Add(patientNameLabel);
            patientPanel.Dock = DockStyle.Fill;
            patientPanel.Location = new Point(0, 44);
            patientPanel.Margin = new Padding(0, 0, 0, 10);
            patientPanel.Name = "patientPanel";
            patientPanel.Padding = new Padding(14, 4, 14, 4);
            patientPanel.Size = new Size(848, 64);
            patientPanel.TabIndex = 1;
            //
            // patientDetailsLabel
            //
            patientDetailsLabel.Dock = DockStyle.Fill;
            patientDetailsLabel.ForeColor = Color.FromArgb(96, 108, 122);
            patientDetailsLabel.Location = new Point(14, 30);
            patientDetailsLabel.Name = "patientDetailsLabel";
            patientDetailsLabel.Size = new Size(818, 28);
            patientDetailsLabel.TabIndex = 1;
            patientDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // patientNameLabel
            //
            patientNameLabel.Dock = DockStyle.Top;
            patientNameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            patientNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            patientNameLabel.Location = new Point(14, 4);
            patientNameLabel.Name = "patientNameLabel";
            patientNameLabel.Size = new Size(818, 26);
            patientNameLabel.TabIndex = 0;
            patientNameLabel.Text = "No visit selected";
            //
            // bodyLayout
            //
            bodyLayout.ColumnCount = 2;
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            bodyLayout.Controls.Add(notesPanel, 0, 0);
            bodyLayout.Controls.Add(ordersPanel, 1, 0);
            bodyLayout.Dock = DockStyle.Fill;
            bodyLayout.Location = new Point(0, 118);
            bodyLayout.Margin = new Padding(0);
            bodyLayout.Name = "bodyLayout";
            bodyLayout.RowCount = 1;
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyLayout.Size = new Size(848, 404);
            bodyLayout.TabIndex = 2;
            //
            // notesPanel
            //
            notesPanel.BackColor = Color.White;
            notesPanel.BorderStyle = BorderStyle.FixedSingle;
            notesPanel.Controls.Add(notesLayout);
            notesPanel.Dock = DockStyle.Fill;
            notesPanel.Location = new Point(0, 0);
            notesPanel.Margin = new Padding(0, 0, 10, 0);
            notesPanel.Name = "notesPanel";
            notesPanel.Padding = new Padding(12, 6, 12, 10);
            notesPanel.Size = new Size(430, 404);
            notesPanel.TabIndex = 0;
            //
            // notesLayout
            //
            notesLayout.ColumnCount = 1;
            notesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            notesLayout.Controls.Add(complaintLabel, 0, 0);
            notesLayout.Controls.Add(complaintTextBox, 0, 1);
            notesLayout.Controls.Add(observationsLabel, 0, 2);
            notesLayout.Controls.Add(observationsTextBox, 0, 3);
            notesLayout.Controls.Add(planLabel, 0, 4);
            notesLayout.Controls.Add(planTextBox, 0, 5);
            notesLayout.Dock = DockStyle.Fill;
            notesLayout.Location = new Point(12, 6);
            notesLayout.Margin = new Padding(0);
            notesLayout.Name = "notesLayout";
            notesLayout.RowCount = 6;
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            notesLayout.Size = new Size(404, 386);
            notesLayout.TabIndex = 0;
            //
            // complaintLabel
            //
            complaintLabel.Dock = DockStyle.Fill;
            complaintLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            complaintLabel.ForeColor = Color.FromArgb(0, 55, 105);
            complaintLabel.Location = new Point(0, 0);
            complaintLabel.Margin = new Padding(0);
            complaintLabel.Name = "complaintLabel";
            complaintLabel.Size = new Size(404, 26);
            complaintLabel.TabIndex = 0;
            complaintLabel.Text = "Chief complaint *";
            complaintLabel.TextAlign = ContentAlignment.BottomLeft;
            //
            // complaintTextBox
            //
            complaintTextBox.Dock = DockStyle.Fill;
            complaintTextBox.Location = new Point(0, 29);
            complaintTextBox.Margin = new Padding(0, 3, 0, 0);
            complaintTextBox.MaxLength = 300;
            complaintTextBox.Name = "complaintTextBox";
            complaintTextBox.Size = new Size(404, 27);
            complaintTextBox.TabIndex = 1;
            //
            // observationsLabel
            //
            observationsLabel.Dock = DockStyle.Fill;
            observationsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            observationsLabel.ForeColor = Color.FromArgb(0, 55, 105);
            observationsLabel.Location = new Point(0, 60);
            observationsLabel.Margin = new Padding(0);
            observationsLabel.Name = "observationsLabel";
            observationsLabel.Size = new Size(404, 26);
            observationsLabel.TabIndex = 2;
            observationsLabel.Text = "Observations / examination";
            observationsLabel.TextAlign = ContentAlignment.BottomLeft;
            //
            // observationsTextBox
            //
            observationsTextBox.AcceptsReturn = true;
            observationsTextBox.Dock = DockStyle.Fill;
            observationsTextBox.Location = new Point(0, 89);
            observationsTextBox.Margin = new Padding(0, 3, 0, 0);
            observationsTextBox.MaxLength = 2000;
            observationsTextBox.Multiline = true;
            observationsTextBox.Name = "observationsTextBox";
            observationsTextBox.ScrollBars = ScrollBars.Vertical;
            observationsTextBox.Size = new Size(404, 134);
            observationsTextBox.TabIndex = 3;
            //
            // planLabel
            //
            planLabel.Dock = DockStyle.Fill;
            planLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            planLabel.ForeColor = Color.FromArgb(0, 55, 105);
            planLabel.Location = new Point(0, 223);
            planLabel.Margin = new Padding(0);
            planLabel.Name = "planLabel";
            planLabel.Size = new Size(404, 26);
            planLabel.TabIndex = 4;
            planLabel.Text = "Treatment plan";
            planLabel.TextAlign = ContentAlignment.BottomLeft;
            //
            // planTextBox
            //
            planTextBox.AcceptsReturn = true;
            planTextBox.Dock = DockStyle.Fill;
            planTextBox.Location = new Point(0, 252);
            planTextBox.Margin = new Padding(0, 3, 0, 0);
            planTextBox.MaxLength = 2000;
            planTextBox.Multiline = true;
            planTextBox.Name = "planTextBox";
            planTextBox.ScrollBars = ScrollBars.Vertical;
            planTextBox.Size = new Size(404, 134);
            planTextBox.TabIndex = 5;
            //
            // ordersPanel
            //
            ordersPanel.BackColor = Color.White;
            ordersPanel.BorderStyle = BorderStyle.FixedSingle;
            ordersPanel.Controls.Add(ordersLayout);
            ordersPanel.Dock = DockStyle.Fill;
            ordersPanel.Location = new Point(440, 0);
            ordersPanel.Margin = new Padding(0);
            ordersPanel.Name = "ordersPanel";
            ordersPanel.Padding = new Padding(12, 6, 12, 10);
            ordersPanel.Size = new Size(408, 404);
            ordersPanel.TabIndex = 1;
            //
            // ordersLayout
            //
            ordersLayout.ColumnCount = 1;
            ordersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ordersLayout.Controls.Add(diagnosesLabel, 0, 0);
            ordersLayout.Controls.Add(diagnosesGrid, 0, 1);
            ordersLayout.Controls.Add(prescriptionsLabel, 0, 2);
            ordersLayout.Controls.Add(prescriptionsGrid, 0, 3);
            ordersLayout.Dock = DockStyle.Fill;
            ordersLayout.Location = new Point(12, 6);
            ordersLayout.Margin = new Padding(0);
            ordersLayout.Name = "ordersLayout";
            ordersLayout.RowCount = 4;
            ordersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            ordersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            ordersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            ordersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            ordersLayout.Size = new Size(382, 386);
            ordersLayout.TabIndex = 0;
            //
            // diagnosesLabel
            //
            diagnosesLabel.Dock = DockStyle.Fill;
            diagnosesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            diagnosesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            diagnosesLabel.Location = new Point(0, 0);
            diagnosesLabel.Margin = new Padding(0);
            diagnosesLabel.Name = "diagnosesLabel";
            diagnosesLabel.Size = new Size(382, 26);
            diagnosesLabel.TabIndex = 0;
            diagnosesLabel.Text = "Diagnoses (type in the last row to add)";
            diagnosesLabel.TextAlign = ContentAlignment.BottomLeft;
            //
            // diagnosesGrid
            //
            diagnosesGrid.AllowUserToResizeRows = false;
            diagnosesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            diagnosesGrid.BackgroundColor = Color.White;
            diagnosesHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            diagnosesHeaderStyle.BackColor = Color.FromArgb(218, 228, 238);
            diagnosesHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            diagnosesHeaderStyle.ForeColor = Color.FromArgb(0, 35, 70);
            diagnosesHeaderStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            diagnosesHeaderStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            diagnosesGrid.ColumnHeadersDefaultCellStyle = diagnosesHeaderStyle;
            diagnosesGrid.ColumnHeadersHeight = 32;
            diagnosesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            diagnosesGrid.Columns.AddRange(new DataGridViewColumn[] { diagnosisDescriptionColumn, diagnosisCodeColumn });
            diagnosesGrid.Dock = DockStyle.Fill;
            diagnosesGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            diagnosesGrid.EnableHeadersVisualStyles = false;
            diagnosesGrid.GridColor = Color.FromArgb(220, 226, 232);
            diagnosesGrid.Location = new Point(0, 29);
            diagnosesGrid.Margin = new Padding(0, 3, 0, 0);
            diagnosesGrid.Name = "diagnosesGrid";
            diagnosesGrid.RowHeadersWidth = 28;
            diagnosesGrid.Size = new Size(382, 127);
            diagnosesGrid.TabIndex = 1;
            //
            // diagnosisDescriptionColumn
            //
            diagnosisDescriptionColumn.FillWeight = 170F;
            diagnosisDescriptionColumn.HeaderText = "Diagnosis";
            diagnosisDescriptionColumn.MaxInputLength = 300;
            diagnosisDescriptionColumn.MinimumWidth = 6;
            diagnosisDescriptionColumn.Name = "diagnosisDescriptionColumn";
            //
            // diagnosisCodeColumn
            //
            diagnosisCodeColumn.FillWeight = 60F;
            diagnosisCodeColumn.HeaderText = "Code";
            diagnosisCodeColumn.MaxInputLength = 20;
            diagnosisCodeColumn.MinimumWidth = 6;
            diagnosisCodeColumn.Name = "diagnosisCodeColumn";
            //
            // prescriptionsLabel
            //
            prescriptionsLabel.Dock = DockStyle.Fill;
            prescriptionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            prescriptionsLabel.ForeColor = Color.FromArgb(0, 55, 105);
            prescriptionsLabel.Location = new Point(0, 156);
            prescriptionsLabel.Margin = new Padding(0);
            prescriptionsLabel.Name = "prescriptionsLabel";
            prescriptionsLabel.Size = new Size(382, 26);
            prescriptionsLabel.TabIndex = 2;
            prescriptionsLabel.Text = "Prescriptions";
            prescriptionsLabel.TextAlign = ContentAlignment.BottomLeft;
            //
            // prescriptionsGrid
            //
            prescriptionsGrid.AllowUserToResizeRows = false;
            prescriptionsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            prescriptionsGrid.BackgroundColor = Color.White;
            prescriptionsHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            prescriptionsHeaderStyle.BackColor = Color.FromArgb(218, 228, 238);
            prescriptionsHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            prescriptionsHeaderStyle.ForeColor = Color.FromArgb(0, 35, 70);
            prescriptionsHeaderStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            prescriptionsHeaderStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            prescriptionsGrid.ColumnHeadersDefaultCellStyle = prescriptionsHeaderStyle;
            prescriptionsGrid.ColumnHeadersHeight = 32;
            prescriptionsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            prescriptionsGrid.Columns.AddRange(new DataGridViewColumn[] { medicationColumn, dosageColumn, frequencyColumn, durationColumn, instructionsColumn });
            prescriptionsGrid.Dock = DockStyle.Fill;
            prescriptionsGrid.EditMode = DataGridViewEditMode.EditOnEnter;
            prescriptionsGrid.EnableHeadersVisualStyles = false;
            prescriptionsGrid.GridColor = Color.FromArgb(220, 226, 232);
            prescriptionsGrid.Location = new Point(0, 185);
            prescriptionsGrid.Margin = new Padding(0, 3, 0, 0);
            prescriptionsGrid.Name = "prescriptionsGrid";
            prescriptionsGrid.RowHeadersWidth = 28;
            prescriptionsGrid.Size = new Size(382, 201);
            prescriptionsGrid.TabIndex = 3;
            //
            // medicationColumn
            //
            medicationColumn.FillWeight = 130F;
            medicationColumn.HeaderText = "Medication";
            medicationColumn.MaxInputLength = 100;
            medicationColumn.MinimumWidth = 6;
            medicationColumn.Name = "medicationColumn";
            //
            // dosageColumn
            //
            dosageColumn.FillWeight = 70F;
            dosageColumn.HeaderText = "Dosage";
            dosageColumn.MaxInputLength = 50;
            dosageColumn.MinimumWidth = 6;
            dosageColumn.Name = "dosageColumn";
            //
            // frequencyColumn
            //
            frequencyColumn.FillWeight = 80F;
            frequencyColumn.HeaderText = "Frequency";
            frequencyColumn.MaxInputLength = 50;
            frequencyColumn.MinimumWidth = 6;
            frequencyColumn.Name = "frequencyColumn";
            //
            // durationColumn
            //
            durationColumn.FillWeight = 70F;
            durationColumn.HeaderText = "Duration";
            durationColumn.MaxInputLength = 50;
            durationColumn.MinimumWidth = 6;
            durationColumn.Name = "durationColumn";
            //
            // instructionsColumn
            //
            instructionsColumn.FillWeight = 110F;
            instructionsColumn.HeaderText = "Instructions";
            instructionsColumn.MaxInputLength = 300;
            instructionsColumn.MinimumWidth = 6;
            instructionsColumn.Name = "instructionsColumn";
            //
            // actionBarPanel
            //
            actionBarPanel.Controls.Add(saveNoteButton);
            actionBarPanel.Controls.Add(completeVisitButton);
            actionBarPanel.Controls.Add(noteStatusLabel);
            actionBarPanel.Dock = DockStyle.Fill;
            actionBarPanel.Location = new Point(0, 522);
            actionBarPanel.Margin = new Padding(0);
            actionBarPanel.Name = "actionBarPanel";
            actionBarPanel.Padding = new Padding(0, 10, 0, 0);
            actionBarPanel.Size = new Size(848, 54);
            actionBarPanel.TabIndex = 3;
            actionBarPanel.WrapContents = false;
            //
            // saveNoteButton
            //
            saveNoteButton.BackColor = Color.White;
            saveNoteButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            saveNoteButton.FlatStyle = FlatStyle.Flat;
            saveNoteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveNoteButton.ForeColor = Color.FromArgb(0, 55, 105);
            saveNoteButton.Location = new Point(0, 10);
            saveNoteButton.Margin = new Padding(0, 0, 8, 0);
            saveNoteButton.Name = "saveNoteButton";
            saveNoteButton.Size = new Size(130, 40);
            saveNoteButton.TabIndex = 0;
            saveNoteButton.Text = "Save draft";
            saveNoteButton.UseVisualStyleBackColor = false;
            //
            // completeVisitButton
            //
            completeVisitButton.BackColor = Color.FromArgb(48, 125, 62);
            completeVisitButton.FlatAppearance.BorderSize = 0;
            completeVisitButton.FlatStyle = FlatStyle.Flat;
            completeVisitButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            completeVisitButton.ForeColor = Color.White;
            completeVisitButton.Location = new Point(138, 10);
            completeVisitButton.Margin = new Padding(0, 0, 14, 0);
            completeVisitButton.Name = "completeVisitButton";
            completeVisitButton.Size = new Size(160, 40);
            completeVisitButton.TabIndex = 1;
            completeVisitButton.Text = "Complete visit";
            completeVisitButton.UseVisualStyleBackColor = false;
            //
            // noteStatusLabel
            //
            noteStatusLabel.ForeColor = Color.FromArgb(96, 108, 122);
            noteStatusLabel.Location = new Point(312, 10);
            noteStatusLabel.Margin = new Padding(0);
            noteStatusLabel.Name = "noteStatusLabel";
            noteStatusLabel.Size = new Size(520, 40);
            noteStatusLabel.TabIndex = 2;
            noteStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // providerVisitnote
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
            Name = "providerVisitnote";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Visit Notes";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            noteLayout.ResumeLayout(false);
            selectorPanel.ResumeLayout(false);
            selectorPanel.PerformLayout();
            patientPanel.ResumeLayout(false);
            bodyLayout.ResumeLayout(false);
            notesPanel.ResumeLayout(false);
            notesLayout.ResumeLayout(false);
            notesLayout.PerformLayout();
            ordersPanel.ResumeLayout(false);
            ordersLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)diagnosesGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)prescriptionsGrid).EndInit();
            actionBarPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
