namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    partial class providerVisitnote
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel navigationPanel;
        private Button queueButton;
        private Button scheduleButton;
        private Button noteButton;
        private Button logoutButton;
        private Panel notePanel;
        private Label noteTitleLabel;
        private Label noteMessageLabel;
        private Label statusLabel;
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
            components = new System.ComponentModel.Container(); headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel(); queueButton = new Button(); scheduleButton = new Button(); noteButton = new Button(); logoutButton = new Button(); notePanel = new Panel(); noteTitleLabel = new Label(); noteMessageLabel = new Label(); statusLabel = new Label();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); notePanel.SuspendLayout(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Provider Portal - Visit Note"; roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Provider - Dr. Provider 1";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(queueButton); navigationPanel.Controls.Add(scheduleButton); navigationPanel.Controls.Add(noteButton); navigationPanel.Controls.Add(logoutButton);
            queueButton.FlatStyle = FlatStyle.Flat; queueButton.ForeColor = Color.FromArgb(0, 55, 105); queueButton.Location = new Point(12, 8); queueButton.Size = new Size(109, 30); queueButton.Text = "Today's Queue"; scheduleButton.FlatStyle = FlatStyle.Flat; scheduleButton.ForeColor = Color.FromArgb(0, 55, 105); scheduleButton.Location = new Point(129, 8); scheduleButton.Size = new Size(100, 30); scheduleButton.Text = "My Schedule"; noteButton.BackColor = Color.FromArgb(35, 83, 125); noteButton.FlatStyle = FlatStyle.Flat; noteButton.ForeColor = Color.White; noteButton.Location = new Point(237, 8); noteButton.Size = new Size(81, 30); noteButton.Text = "Visit Note"; logoutButton.BackColor = Color.FromArgb(42, 77, 108); logoutButton.Dock = DockStyle.Right; logoutButton.FlatAppearance.BorderSize = 0; logoutButton.FlatStyle = FlatStyle.Flat; logoutButton.ForeColor = Color.White; logoutButton.Name = "logoutButton"; logoutButton.Size = new Size(90, 30); logoutButton.Text = "Log out"; logoutButton.UseVisualStyleBackColor = false; navigationPanel.Padding = new Padding(0, 8, 13, 8); noteButton.UseVisualStyleBackColor = false;
            notePanel.BackColor = Color.White; notePanel.BorderStyle = BorderStyle.FixedSingle; notePanel.Location = new Point(12, 94); notePanel.Size = new Size(934, 470); notePanel.Controls.Add(noteTitleLabel); notePanel.Controls.Add(noteMessageLabel); noteTitleLabel.AutoSize = true; noteTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); noteTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); noteTitleLabel.Location = new Point(10, 12); noteTitleLabel.Text = "Visit note"; noteMessageLabel.AutoSize = true; noteMessageLabel.ForeColor = Color.FromArgb(0, 55, 105); noteMessageLabel.Location = new Point(10, 39); noteMessageLabel.Text = "No visit selected. Choose a patient in Today's Queue and click Start visit or Open note."; statusLabel.AutoSize = true; statusLabel.ForeColor = Color.FromArgb(0, 55, 105); statusLabel.Location = new Point(12, 582); statusLabel.Text = "Ready.";
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(958, 600); MinimumSize = new Size(958, 600); Controls.Add(statusLabel); Controls.Add(notePanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "providerVisitnote"; StartPosition = FormStartPosition.CenterScreen; Text = "Provider Visit Note";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); notePanel.ResumeLayout(false); notePanel.PerformLayout(); ResumeLayout(false); PerformLayout();
        }

        #endregion
    }
}