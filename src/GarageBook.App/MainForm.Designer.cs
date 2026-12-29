namespace GarageBook.App
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            pnlContent = new Panel();
            pnlNav = new Panel();
            lblBrand = new Label();
            lblTagline = new Label();
            btnDashboard = new Button();
            btnBoard = new Button();
            btnJobs = new Button();
            btnCustomers = new Button();
            btnVehicles = new Button();
            btnInvoices = new Button();
            btnReports = new Button();
            btnSettings = new Button();
            btnHelp = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            pnlNav.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(200, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(990, 680);
            pnlContent.TabIndex = 0;
            // 
            // pnlNav
            // 
            pnlNav.Controls.Add(lblBrand);
            pnlNav.Controls.Add(lblTagline);
            pnlNav.Controls.Add(btnDashboard);
            pnlNav.Controls.Add(btnBoard);
            pnlNav.Controls.Add(btnJobs);
            pnlNav.Controls.Add(btnCustomers);
            pnlNav.Controls.Add(btnVehicles);
            pnlNav.Controls.Add(btnInvoices);
            pnlNav.Controls.Add(btnReports);
            pnlNav.Controls.Add(btnSettings);
            pnlNav.Controls.Add(btnHelp);
            pnlNav.Dock = DockStyle.Left;
            pnlNav.BackColor = Color.FromArgb(31, 42, 51);
            pnlNav.Name = "pnlNav";
            pnlNav.Size = new Size(200, 680);
            pnlNav.TabIndex = 1;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI Semibold", 17F);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(17, 18);
            lblBrand.Name = "lblBrand";
            lblBrand.Text = "GarageBook";
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.ForeColor = Color.FromArgb(160, 173, 183);
            lblTagline.Location = new Point(20, 52);
            lblTagline.Name = "lblTagline";
            lblTagline.Text = "Repair shop manager";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(31, 42, 51);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.FromArgb(208, 216, 222);
            btnDashboard.Padding = new Padding(18, 0, 0, 0);
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Location = new Point(0, 86);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(200, 44);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.Click += NavButton_Click;
            // 
            // btnBoard
            // 
            btnBoard.BackColor = Color.FromArgb(31, 42, 51);
            btnBoard.Cursor = Cursors.Hand;
            btnBoard.FlatAppearance.BorderSize = 0;
            btnBoard.FlatStyle = FlatStyle.Flat;
            btnBoard.ForeColor = Color.FromArgb(208, 216, 222);
            btnBoard.Padding = new Padding(18, 0, 0, 0);
            btnBoard.TextAlign = ContentAlignment.MiddleLeft;
            btnBoard.UseVisualStyleBackColor = false;
            btnBoard.Location = new Point(0, 130);
            btnBoard.Name = "btnBoard";
            btnBoard.Size = new Size(200, 44);
            btnBoard.TabIndex = 3;
            btnBoard.Text = "Workshop board";
            btnBoard.Click += NavButton_Click;
            // 
            // btnJobs
            // 
            btnJobs.BackColor = Color.FromArgb(31, 42, 51);
            btnJobs.Cursor = Cursors.Hand;
            btnJobs.FlatAppearance.BorderSize = 0;
            btnJobs.FlatStyle = FlatStyle.Flat;
            btnJobs.ForeColor = Color.FromArgb(208, 216, 222);
            btnJobs.Padding = new Padding(18, 0, 0, 0);
            btnJobs.TextAlign = ContentAlignment.MiddleLeft;
            btnJobs.UseVisualStyleBackColor = false;
            btnJobs.Location = new Point(0, 174);
            btnJobs.Name = "btnJobs";
            btnJobs.Size = new Size(200, 44);
            btnJobs.TabIndex = 4;
            btnJobs.Text = "Repair jobs";
            btnJobs.Click += NavButton_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.FromArgb(31, 42, 51);
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.ForeColor = Color.FromArgb(208, 216, 222);
            btnCustomers.Padding = new Padding(18, 0, 0, 0);
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Location = new Point(0, 218);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(200, 44);
            btnCustomers.TabIndex = 5;
            btnCustomers.Text = "Customers";
            btnCustomers.Click += NavButton_Click;
            // 
            // btnVehicles
            // 
            btnVehicles.BackColor = Color.FromArgb(31, 42, 51);
            btnVehicles.Cursor = Cursors.Hand;
            btnVehicles.FlatAppearance.BorderSize = 0;
            btnVehicles.FlatStyle = FlatStyle.Flat;
            btnVehicles.ForeColor = Color.FromArgb(208, 216, 222);
            btnVehicles.Padding = new Padding(18, 0, 0, 0);
            btnVehicles.TextAlign = ContentAlignment.MiddleLeft;
            btnVehicles.UseVisualStyleBackColor = false;
            btnVehicles.Location = new Point(0, 262);
            btnVehicles.Name = "btnVehicles";
            btnVehicles.Size = new Size(200, 44);
            btnVehicles.TabIndex = 6;
            btnVehicles.Text = "Vehicles";
            btnVehicles.Click += NavButton_Click;
            // 
            // btnInvoices
            // 
            btnInvoices.BackColor = Color.FromArgb(31, 42, 51);
            btnInvoices.Cursor = Cursors.Hand;
            btnInvoices.FlatAppearance.BorderSize = 0;
            btnInvoices.FlatStyle = FlatStyle.Flat;
            btnInvoices.ForeColor = Color.FromArgb(208, 216, 222);
            btnInvoices.Padding = new Padding(18, 0, 0, 0);
            btnInvoices.TextAlign = ContentAlignment.MiddleLeft;
            btnInvoices.UseVisualStyleBackColor = false;
            btnInvoices.Location = new Point(0, 306);
            btnInvoices.Name = "btnInvoices";
            btnInvoices.Size = new Size(200, 44);
            btnInvoices.TabIndex = 7;
            btnInvoices.Text = "Invoices";
            btnInvoices.Click += NavButton_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(31, 42, 51);
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.ForeColor = Color.FromArgb(208, 216, 222);
            btnReports.Padding = new Padding(18, 0, 0, 0);
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Location = new Point(0, 350);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(200, 44);
            btnReports.TabIndex = 8;
            btnReports.Text = "Reports";
            btnReports.Click += NavButton_Click;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.FromArgb(31, 42, 51);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.ForeColor = Color.FromArgb(208, 216, 222);
            btnSettings.Padding = new Padding(18, 0, 0, 0);
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Location = new Point(0, 394);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(200, 44);
            btnSettings.TabIndex = 9;
            btnSettings.Text = "Settings and backup";
            btnSettings.Click += NavButton_Click;
            // 
            // btnHelp
            // 
            btnHelp.BackColor = Color.FromArgb(31, 42, 51);
            btnHelp.Cursor = Cursors.Hand;
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.ForeColor = Color.FromArgb(208, 216, 222);
            btnHelp.Padding = new Padding(18, 0, 0, 0);
            btnHelp.TextAlign = ContentAlignment.MiddleLeft;
            btnHelp.UseVisualStyleBackColor = false;
            btnHelp.Location = new Point(0, 438);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(200, 44);
            btnHelp.TabIndex = 10;
            btnHelp.Text = "Help and about";
            btnHelp.Click += NavButton_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.Add(lblStatus);
            statusStrip.SizingGrip = false;
            statusStrip.Location = new Point(0, 680);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1190, 22);
            statusStrip.TabIndex = 11;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Ready";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            ClientSize = new Size(1190, 702);
            Controls.Add(pnlContent);
            Controls.Add(pnlNav);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "MainForm";
            MinimumSize = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GarageBook";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            pnlNav.ResumeLayout(false);
            pnlNav.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlContent;
        private Panel pnlNav;
        private Label lblBrand;
        private Label lblTagline;
        private Button btnDashboard;
        private Button btnBoard;
        private Button btnJobs;
        private Button btnCustomers;
        private Button btnVehicles;
        private Button btnInvoices;
        private Button btnReports;
        private Button btnSettings;
        private Button btnHelp;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
    }
}
