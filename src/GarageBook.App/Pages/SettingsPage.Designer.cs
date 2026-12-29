namespace GarageBook.App.Pages
{
    partial class SettingsPage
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
            lblTitle = new Label();
            grpSettings = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblVat = new Label();
            numVat = new NumericUpDown();
            lblRate = new Label();
            numRate = new NumericUpDown();
            lblVatNote = new Label();
            btnSave = new Button();
            grpBackup = new GroupBox();
            btnExport = new Button();
            btnImport = new Button();
            btnSample = new Button();
            lblImportNote = new Label();
            lblPathText = new Label();
            txtPath = new TextBox();
            grpSettings.SuspendLayout();
            grpBackup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numVat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Settings and backup";
            // 
            // grpSettings
            // 
            grpSettings.Controls.Add(lblName);
            grpSettings.Controls.Add(txtName);
            grpSettings.Controls.Add(lblVat);
            grpSettings.Controls.Add(numVat);
            grpSettings.Controls.Add(lblRate);
            grpSettings.Controls.Add(numRate);
            grpSettings.Controls.Add(lblVatNote);
            grpSettings.Controls.Add(btnSave);
            grpSettings.Location = new Point(24, 64);
            grpSettings.Name = "grpSettings";
            grpSettings.Size = new Size(460, 250);
            grpSettings.TabIndex = 0;
            grpSettings.Text = "Workshop";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.ForeColor = Color.FromArgb(91, 104, 115);
            lblName.Location = new Point(16, 32);
            lblName.Name = "lblName";
            lblName.Text = "Workshop name (on invoices)";
            // 
            // txtName
            // 
            txtName.MaxLength = 100;
            txtName.Location = new Point(18, 54);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 25);
            txtName.TabIndex = 1;
            // 
            // lblVat
            // 
            lblVat.AutoSize = true;
            lblVat.ForeColor = Color.FromArgb(91, 104, 115);
            lblVat.Location = new Point(16, 90);
            lblVat.Name = "lblVat";
            lblVat.Text = "VAT (%)";
            // 
            // numVat
            // 
            numVat.DecimalPlaces = 2;
            numVat.Maximum = new decimal(100);
            numVat.Minimum = new decimal(0);
            numVat.ThousandsSeparator = true;
            numVat.Value = new decimal(0);
            numVat.Location = new Point(18, 112);
            numVat.Name = "numVat";
            numVat.Size = new Size(120, 25);
            numVat.TabIndex = 2;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.ForeColor = Color.FromArgb(91, 104, 115);
            lblRate.Location = new Point(160, 90);
            lblRate.Name = "lblRate";
            lblRate.Text = "Hourly rate (MKD)";
            // 
            // numRate
            // 
            numRate.DecimalPlaces = 2;
            numRate.Maximum = new decimal(100000);
            numRate.Minimum = new decimal(0);
            numRate.ThousandsSeparator = true;
            numRate.Value = new decimal(0);
            numRate.Location = new Point(162, 112);
            numRate.Name = "numRate";
            numRate.Size = new Size(156, 25);
            numRate.TabIndex = 3;
            // 
            // lblVatNote
            // 
            lblVatNote.AutoSize = true;
            lblVatNote.ForeColor = Color.FromArgb(91, 104, 115);
            lblVatNote.Location = new Point(16, 150);
            lblVatNote.Name = "lblVatNote";
            lblVatNote.Text = "A new VAT rate changes only new invoices.";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(14, 124, 134);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Location = new Point(18, 190);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(140, 32);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save settings";
            btnSave.Click += btnSave_Click;
            // 
            // grpBackup
            // 
            grpBackup.Controls.Add(btnExport);
            grpBackup.Controls.Add(btnImport);
            grpBackup.Controls.Add(btnSample);
            grpBackup.Controls.Add(lblImportNote);
            grpBackup.Location = new Point(506, 64);
            grpBackup.Name = "grpBackup";
            grpBackup.Size = new Size(460, 250);
            grpBackup.TabIndex = 5;
            grpBackup.Text = "Backup and data";
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.White;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Location = new Point(18, 36);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(190, 32);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export backup (JSON)";
            btnExport.Click += btnExport_Click;
            // 
            // btnImport
            // 
            btnImport.BackColor = Color.White;
            btnImport.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.UseVisualStyleBackColor = false;
            btnImport.Location = new Point(18, 80);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(190, 32);
            btnImport.TabIndex = 7;
            btnImport.Text = "Import backup (JSON)";
            btnImport.Click += btnImport_Click;
            // 
            // btnSample
            // 
            btnSample.BackColor = Color.White;
            btnSample.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnSample.FlatStyle = FlatStyle.Flat;
            btnSample.UseVisualStyleBackColor = false;
            btnSample.Location = new Point(18, 124);
            btnSample.Name = "btnSample";
            btnSample.Size = new Size(190, 32);
            btnSample.TabIndex = 8;
            btnSample.Text = "Load sample data";
            btnSample.Click += btnSample_Click;
            // 
            // lblImportNote
            // 
            lblImportNote.AutoSize = true;
            lblImportNote.ForeColor = Color.FromArgb(91, 104, 115);
            lblImportNote.Location = new Point(16, 172);
            lblImportNote.Name = "lblImportNote";
            lblImportNote.Text = "Import and sample data replace everything.\r\nExport a backup first.";
            // 
            // lblPathText
            // 
            lblPathText.AutoSize = true;
            lblPathText.ForeColor = Color.FromArgb(91, 104, 115);
            lblPathText.Location = new Point(22, 332);
            lblPathText.Name = "lblPathText";
            lblPathText.Text = "Data file";
            // 
            // txtPath
            // 
            txtPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPath.ReadOnly = true;
            txtPath.Location = new Point(24, 354);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(942, 25);
            txtPath.TabIndex = 9;
            // 
            // SettingsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(grpSettings);
            Controls.Add(grpBackup);
            Controls.Add(lblPathText);
            Controls.Add(txtPath);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "SettingsPage";
            Size = new Size(990, 680);
            grpSettings.ResumeLayout(false);
            grpSettings.PerformLayout();
            grpBackup.ResumeLayout(false);
            grpBackup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numVat).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpSettings;
        private Label lblName;
        private TextBox txtName;
        private Label lblVat;
        private NumericUpDown numVat;
        private Label lblRate;
        private NumericUpDown numRate;
        private Label lblVatNote;
        private Button btnSave;
        private GroupBox grpBackup;
        private Button btnExport;
        private Button btnImport;
        private Button btnSample;
        private Label lblImportNote;
        private Label lblPathText;
        private TextBox txtPath;
    }
}
